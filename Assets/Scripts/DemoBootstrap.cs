using UnityEngine;
using UnityEngine.SceneManagement;

public class DemoBootstrap : MonoBehaviour
{
    private static bool sSceneHooked;
    [Header("Arena")]
    [SerializeField] private Vector3 arenaSize = new Vector3(30f, 1f, 30f);
    [SerializeField] private float wallHeight = 3f;

    [Header("Enemy")]
    [SerializeField] private int enemyCount = 5;

    [Header("Colors")]
    [SerializeField] private Color floorColor = new Color(0.2f, 0.2f, 0.2f);
    [SerializeField] private Color wallColor = new Color(0.55f, 0.55f, 0.55f);
    [SerializeField] private Color coverColor = new Color(0.35f, 0.25f, 0.15f);
    [SerializeField] private Color enemyBaseColor = new Color(0.2f, 0.6f, 1f);
    [SerializeField] private Color enemyDebuffTint = new Color(1f, 0.3f, 0.3f);

    [Header("Optional ScriptableObjects (assign in Inspector if desired)")]
    [SerializeField] private WeaponConfigSO buffGunConfig;
    [SerializeField] private WeaponConfigSO payoffGunConfig;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneHook()
    {
        if (sSceneHooked) return;
        sSceneHooked = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoSpawn()
    {
        EnsureBootstrap(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureBootstrap(scene);
    }

    private static void EnsureBootstrap(Scene scene)
    {
        if (scene.name != "Demo_Arena") return;
        if (Object.FindFirstObjectByType<DemoBootstrap>() != null) return;

        GameObject root = new GameObject("DemoBootstrap");
        root.AddComponent<DemoBootstrap>();
    }

    private void Start()
    {
        BuildArena();
        BuildGameplayRig();
    }

    private void BuildArena()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.localScale = arenaSize;
        floor.transform.position = new Vector3(0f, -0.5f, 0f);
        SetColor(floor, floorColor);

        CreateWall(new Vector3(0, wallHeight * 0.5f - 0.5f, arenaSize.z * 0.5f), new Vector3(arenaSize.x, wallHeight, 1f), wallColor);
        CreateWall(new Vector3(0, wallHeight * 0.5f - 0.5f, -arenaSize.z * 0.5f), new Vector3(arenaSize.x, wallHeight, 1f), wallColor);
        CreateWall(new Vector3(arenaSize.x * 0.5f, wallHeight * 0.5f - 0.5f, 0), new Vector3(1f, wallHeight, arenaSize.z), wallColor);
        CreateWall(new Vector3(-arenaSize.x * 0.5f, wallHeight * 0.5f - 0.5f, 0), new Vector3(1f, wallHeight, arenaSize.z), wallColor);

        for (int i = 0; i < 4; i++)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = $"Cover_{i + 1}";
            block.transform.position = new Vector3(-8f + i * 5f, 0.5f, i % 2 == 0 ? 3f : -4f);
            block.transform.localScale = new Vector3(1.4f, 1f, 1.4f);
            SetColor(block, coverColor);
        }
    }

    private static void CreateWall(Vector3 pos, Vector3 scale, Color color)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        SetColor(wall, color);
    }

    private void BuildGameplayRig()
    {
        GameObject manager = new GameObject("GameSystems");
        var metrics = manager.AddComponent<MetricsTracker>();
        var hud = manager.AddComponent<HUDController>();

        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 1.1f, -10f);
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.3f;

        GameObject camObj = new GameObject("PlayerCamera");
        camObj.transform.SetParent(player.transform);
        camObj.transform.localPosition = new Vector3(0f, 0.75f, 0f);
        Camera cam = camObj.AddComponent<Camera>();
        cam.tag = "MainCamera";

        var fps = player.AddComponent<SimpleFPSController>();
        fps.Setup(camObj.transform);

        var ws = player.AddComponent<WeaponSystem>();
        ws.Setup(cam, metrics, hud, buffGunConfig, payoffGunConfig);

        SpawnEnemies(ws);
    }

    private void SpawnEnemies(WeaponSystem weaponSystem)
    {
        for (int i = 0; i < enemyCount; i++)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = $"Enemy_{i + 1}";
            enemy.transform.position = new Vector3(-8f + i * 4f, 1f, 5f + (i % 2 == 0 ? 2f : -1.5f));

            var health = enemy.AddComponent<EnemyHealth>();
            health.SetColors(enemyBaseColor, enemyDebuffTint);
            weaponSystem.RegisterEnemy(health);
        }
    }

    private static void SetColor(GameObject target, Color color)
    {
        var renderer = target.GetComponentInChildren<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = color;
        }
    }
}
