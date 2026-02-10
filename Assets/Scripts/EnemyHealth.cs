using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHp = 100f;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color baseColor = Color.white;
    [SerializeField] private Color debuffTint = new Color(1f, 0.3f, 0.3f);
    [SerializeField] private Vector3 stackTextOffset = new Vector3(0f, 2.2f, 0f);

    public float CurrentHp { get; private set; }
    public int VulnerabilityStacks { get; private set; }
    public float TimeSinceSpawn { get; private set; }
    public bool IsDead => CurrentHp <= 0f;

    private float decayInterval = 1.5f;
    private float decayTimer;
    private TextMesh stackText;

    public event Action<EnemyHealth> OnDeath;

    public void Init(float hp, int stackCap, float stackDecay)
    {
        maxHp = hp;
        CurrentHp = maxHp;
        VulnerabilityStacks = 0;
        decayInterval = Mathf.Max(0.1f, stackDecay);
        decayTimer = decayInterval;
        TimeSinceSpawn = 0f;

        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        if (stackText == null)
        {
            var textObj = new GameObject("StackText");
            textObj.transform.SetParent(transform);
            textObj.transform.localPosition = stackTextOffset;
            stackText = textObj.AddComponent<TextMesh>();
            stackText.anchor = TextAnchor.MiddleCenter;
            stackText.alignment = TextAlignment.Center;
            stackText.characterSize = 0.1f;
            stackText.fontSize = 64;
            stackText.color = Color.yellow;
        }

        UpdateVisuals();
    }

    private void Update()
    {
        if (IsDead) return;

        TimeSinceSpawn += Time.deltaTime;

        if (VulnerabilityStacks > 0)
        {
            decayTimer -= Time.deltaTime;
            if (decayTimer <= 0f)
            {
                VulnerabilityStacks = Mathf.Max(0, VulnerabilityStacks - 1);
                decayTimer = decayInterval;
                UpdateVisuals();
            }
        }

        if (stackText != null && Camera.main != null)
        {
            stackText.transform.rotation = Quaternion.LookRotation(stackText.transform.position - Camera.main.transform.position);
        }
    }

    public DamageResult ApplyDamage(float amount, int stacksToAdd, int stackCap, bool isPayoffHit, float payoffBonusPerStack, bool consumeStacks)
    {
        if (IsDead)
        {
            return new DamageResult(0f, 0, false, false);
        }

        if (stacksToAdd > 0)
        {
            VulnerabilityStacks = Mathf.Clamp(VulnerabilityStacks + stacksToAdd, 0, stackCap);
            decayTimer = decayInterval;
        }

        float bonusDamage = 0f;
        int stacksConsumed = 0;
        if (isPayoffHit && VulnerabilityStacks > 0)
        {
            bonusDamage = VulnerabilityStacks * payoffBonusPerStack;
            if (consumeStacks)
            {
                stacksConsumed = VulnerabilityStacks;
                VulnerabilityStacks = 0;
            }
        }

        float finalDamage = amount + bonusDamage;
        CurrentHp = Mathf.Max(0f, CurrentHp - finalDamage);

        bool killed = IsDead;
        UpdateVisuals();

        if (killed)
        {
            OnDeath?.Invoke(this);
            Destroy(gameObject);
        }

        return new DamageResult(finalDamage, stacksConsumed, bonusDamage > 0f, killed);
    }

    public int PeekStacks() => VulnerabilityStacks;

    private void UpdateVisuals()
    {
        if (targetRenderer != null)
        {
            float t = Mathf.InverseLerp(0, 10, VulnerabilityStacks);
            targetRenderer.material.color = Color.Lerp(baseColor, debuffTint, t);
        }

        if (stackText != null)
        {
            stackText.text = VulnerabilityStacks > 0 ? $"Vuln {VulnerabilityStacks}" : string.Empty;
        }
    }
}

public readonly struct DamageResult
{
    public readonly float TotalDamage;
    public readonly int StacksConsumed;
    public readonly bool TriggeredPayoff;
    public readonly bool Killed;

    public DamageResult(float totalDamage, int stacksConsumed, bool triggeredPayoff, bool killed)
    {
        TotalDamage = totalDamage;
        StacksConsumed = stacksConsumed;
        TriggeredPayoff = triggeredPayoff;
        Killed = killed;
    }
}
