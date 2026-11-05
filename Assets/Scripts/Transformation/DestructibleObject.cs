using UnityEngine;

public class DestructibleObject : MonoBehaviour
{
    [Range(0, 100)] [SerializeField] float level;

    // Sprites: healthy, dry, burning, charred
    // thresholds: the level where each next stage begins, e.g. {25, 50, 75}
    [SerializeField] Sprite[] stageSprites;
    [SerializeField] float[] stageThresholds = { 25f, 50f, 75f };

    SpriteRenderer sr;
    int stage = -1;

    public float Level => level;
    public bool IsInert => level >= 100f;   // fully destroyed: stops spreading
    public Vector2 Position { get; private set; }

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        Position = transform.position;       // objects are assumed static
    }

    void OnEnable()
    {
        WorldHealthManager.Instance.Register(this);
        RefreshVisual();
    }

    void OnDisable()
    {
        if (WorldHealthManager.Instance != null)
            WorldHealthManager.Instance.Unregister(this);
    }

    public void AddDamage(float amount)
    {
        if (IsInert || amount <= 0f) return;
        level = Mathf.Min(100f, level + amount);
        WorldHealthManager.Instance.MarkActive(this);
        RefreshVisual();
    }

    public void Heal(float amount)
    {
        if (IsInert) return;                 // charred objects need Regrow()
        level = Mathf.Max(0f, level - amount);
        RefreshVisual();
    }

    public void Regrow()                     // e.g. sapling tool
    {
        level = 0f;
        RefreshVisual();
    }

    void RefreshVisual()
    {
        int newStage = 0;
        for (int i = 0; i < stageThresholds.Length; i++)
            if (level >= stageThresholds[i]) newStage = i + 1;

        if (newStage == stage) return;       // only touch the renderer on change
        stage = newStage;
        if (sr != null && stage < stageSprites.Length)
            sr.sprite = stageSprites[stage];
    }
}
