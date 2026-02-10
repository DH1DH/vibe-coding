using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHp = 100f;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color baseColor = Color.white;
    [SerializeField] private Color debuffTint = new Color(1f, 0.3f, 0.3f);
    [SerializeField] private Vector3 stackTextOffset = new Vector3(0f, 2.2f, 0f);
    [SerializeField] private bool showHealthBar = true;
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0f, 2.6f, 0f);
    [SerializeField] private Vector2 healthBarSize = new Vector2(1.4f, 0.18f);
    [SerializeField] private Color healthBarBackColor = new Color(0f, 0f, 0f, 0.6f);
    [SerializeField] private Color healthBarLowColor = new Color(1f, 0.2f, 0.2f);
    [SerializeField] private Color healthBarHighColor = new Color(0.2f, 1f, 0.2f);

    public float CurrentHp { get; private set; }
    public int VulnerabilityStacks { get; private set; }
    public float TimeSinceSpawn { get; private set; }
    public bool IsDead => CurrentHp <= 0f;

    private float decayInterval = 1.5f;
    private float decayTimer;
    private TextMesh stackText;
    private Transform healthBarRoot;
    private Transform healthBarFill;
    private Renderer healthBarFillRenderer;

    public event Action<EnemyHealth> OnDeath;

    public void SetColors(Color baseColor, Color debuffTint)
    {
        this.baseColor = baseColor;
        this.debuffTint = debuffTint;

        if (targetRenderer != null)
        {
            UpdateVisuals();
        }
    }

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

        if (showHealthBar && healthBarRoot == null)
        {
            CreateHealthBar();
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

        if (healthBarRoot != null && Camera.main != null)
        {
            healthBarRoot.rotation = Quaternion.LookRotation(healthBarRoot.position - Camera.main.transform.position);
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

        UpdateHealthBar();
    }

    private void CreateHealthBar()
    {
        var root = new GameObject("HealthBar");
        root.transform.SetParent(transform);
        root.transform.localPosition = healthBarOffset;
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;
        healthBarRoot = root.transform;

        GameObject back = GameObject.CreatePrimitive(PrimitiveType.Quad);
        back.name = "HealthBarBack";
        back.transform.SetParent(healthBarRoot);
        back.transform.localPosition = Vector3.zero;
        back.transform.localRotation = Quaternion.identity;
        back.transform.localScale = new Vector3(healthBarSize.x, healthBarSize.y, 1f);
        var backRenderer = back.GetComponent<Renderer>();
        backRenderer.material.color = healthBarBackColor;
        Destroy(back.GetComponent<Collider>());

        GameObject fill = GameObject.CreatePrimitive(PrimitiveType.Quad);
        fill.name = "HealthBarFill";
        fill.transform.SetParent(healthBarRoot);
        fill.transform.localRotation = Quaternion.identity;
        fill.transform.localScale = new Vector3(healthBarSize.x, healthBarSize.y, 1f);
        healthBarFill = fill.transform;
        healthBarFillRenderer = fill.GetComponent<Renderer>();
        healthBarFillRenderer.material.color = healthBarHighColor;
        Destroy(fill.GetComponent<Collider>());

        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill == null || maxHp <= 0f) return;
        float ratio = Mathf.Clamp01(CurrentHp / maxHp);
        float width = healthBarSize.x * ratio;
        healthBarFill.localScale = new Vector3(width, healthBarSize.y, 1f);
        healthBarFill.localPosition = new Vector3(-healthBarSize.x * 0.5f + width * 0.5f, 0f, -0.001f);
        if (healthBarFillRenderer != null)
        {
            healthBarFillRenderer.material.color = Color.Lerp(healthBarLowColor, healthBarHighColor, ratio);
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
