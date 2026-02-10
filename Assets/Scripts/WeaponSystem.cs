using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

public class WeaponSystem : MonoBehaviour
{
    [Header("Configs (Expose in Inspector)")]
    [SerializeField] private WeaponConfigSO buffGunConfig;
    [SerializeField] private WeaponConfigSO payoffGunConfig;

    [Header("References")]
    [SerializeField] private Camera fpsCamera;
    [SerializeField] private MetricsTracker metrics;
    [SerializeField] private HUDController hud;

    [Header("Raycast")]
    [SerializeField] private float range = 120f;
    [SerializeField] private LayerMask hitMask = ~0;

    [Header("Enemy Settings")]
    [SerializeField] private float enemyMaxHp = 200f;

    private readonly float[] nextFireTime = new float[2];
    private int currentIndex;
    private readonly List<EnemyHealth> trackedEnemies = new();
    private bool testCompleted;

    public void Setup(Camera cameraRef, MetricsTracker metricsRef, HUDController hudRef, WeaponConfigSO buffOverride = null, WeaponConfigSO payoffOverride = null)
    {
        fpsCamera = cameraRef;
        metrics = metricsRef;
        hud = hudRef;
        if (buffOverride != null) buffGunConfig = buffOverride;
        if (payoffOverride != null) payoffGunConfig = payoffOverride;
        EnsureConfigs();
    }

    private void Start()
    {
        EnsureConfigs();
        currentIndex = 1;
        SwitchTo(0, false);
        RefreshEnemyList();
        if (hud != null) hud.SetWeaponName(CurrentConfig().weaponName);
    }

    private void Update()
    {
        HandleSwitchInput();
        HandleFireInput();
        if (Input.GetKeyDown(KeyCode.R)) RestartScene();
    }

    public void RegisterEnemy(EnemyHealth enemy)
    {
        if (enemy == null || trackedEnemies.Contains(enemy)) return;
        trackedEnemies.Add(enemy);
        enemy.Init(enemyMaxHp, buffGunConfig.stackCap, buffGunConfig.stackDecayInterval);
        enemy.OnDeath += HandleEnemyDeath;
    }

    private void RefreshEnemyList()
    {
        trackedEnemies.Clear();
        foreach (var enemy in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None)) RegisterEnemy(enemy);
    }

    private void HandleEnemyDeath(EnemyHealth enemy)
    {
        trackedEnemies.Remove(enemy);
        if (!testCompleted && trackedEnemies.Count == 0)
        {
            testCompleted = true;
            string summary = metrics.BuildSummary();
            string logPath = metrics.SaveJsonToPersistentDataPath();
            hud.ShowEndScreen(summary, logPath);
        }
    }

    private void HandleSwitchInput()
    {
        bool switched = false;
        if (Input.GetKeyDown(KeyCode.Alpha1)) switched = SwitchTo(0, true);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) switched = SwitchTo(1, true);
        else
        {
            float wheel = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(wheel) > 0.01f) switched = SwitchTo((currentIndex + 1) % 2, true);
        }

        if (switched) hud.SetWeaponName(CurrentConfig().weaponName);
    }

    private bool SwitchTo(int index, bool countMetrics)
    {
        if (index == currentIndex) return false;
        currentIndex = index;
        if (countMetrics) metrics.RecordSwitch();
        return true;
    }

    private void HandleFireInput()
    {
        if (testCompleted || fpsCamera == null || metrics == null || hud == null) return;
        if (!Input.GetMouseButton(0)) return;

        WeaponConfigSO cfg = CurrentConfig();
        if (Time.time < nextFireTime[currentIndex]) return;
        nextFireTime[currentIndex] = Time.time + (1f / Mathf.Max(0.01f, cfg.fireRate));

        bool isBuff = currentIndex == 0;
        metrics.RecordShot(isBuff);

        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask)) return;

        EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
        if (enemy == null) return;

        var result = enemy.ApplyDamage(
            cfg.baseDamage,
            cfg.debuffPerHit,
            cfg.stackCap,
            !isBuff,
            cfg.payoffBonusPerStack,
            cfg.consumeStacksOnPayoff
        );

        hud.ShowHitMarker(result.TriggeredPayoff ? Color.red : cfg.hitMarkerColor);
        if (result.TriggeredPayoff) hud.PlayPayoffFeedback();
        if (result.Killed) metrics.RecordKill(isBuff, enemy);
    }

    private WeaponConfigSO CurrentConfig() => currentIndex == 0 ? buffGunConfig : payoffGunConfig;

    private void EnsureConfigs()
    {
        if (buffGunConfig == null)
        {
            buffGunConfig = ScriptableObject.CreateInstance<WeaponConfigSO>();
            buffGunConfig.weaponName = "Buff Gun (1)";
            buffGunConfig.baseDamage = 4f;
            buffGunConfig.fireRate = 10f;
            buffGunConfig.debuffPerHit = 1;
            buffGunConfig.stackCap = 10;
            buffGunConfig.stackDecayInterval = 1.5f;
            buffGunConfig.payoffBonusPerStack = 0f;
            buffGunConfig.consumeStacksOnPayoff = false;
            buffGunConfig.hitMarkerColor = Color.white;
        }

        if (payoffGunConfig == null)
        {
            payoffGunConfig = ScriptableObject.CreateInstance<WeaponConfigSO>();
            payoffGunConfig.weaponName = "Payoff Gun (2)";
            payoffGunConfig.baseDamage = 35f;
            payoffGunConfig.fireRate = 1.2f;
            payoffGunConfig.debuffPerHit = 0;
            payoffGunConfig.stackCap = 10;
            payoffGunConfig.stackDecayInterval = 1.5f;
            payoffGunConfig.payoffBonusPerStack = 10f;
            payoffGunConfig.consumeStacksOnPayoff = true;
            payoffGunConfig.hitMarkerColor = Color.yellow;
        }
    }

    private static void RestartScene()
    {
        var scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
        if (scene.buildIndex < 0 && !string.IsNullOrEmpty(scene.path))
        {
            EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif
        if (scene.buildIndex >= 0)
        {
            SceneManager.LoadScene(scene.buildIndex);
        }
        else if (!string.IsNullOrEmpty(scene.name))
        {
            SceneManager.LoadScene(scene.name);
        }
    }
}
