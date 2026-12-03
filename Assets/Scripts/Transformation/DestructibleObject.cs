using UnityEngine;

public class DestructibleObject : MonoBehaviour
{
    static int destroyedObjects = 0;
    static int totalObjects = 0;

    [Range(0, 100)] [SerializeField] float level;

    // Sprites: healthy, dry, burning, charred
    // thresholds: the level where each next stage begins, e.g. {25, 50, 75}
    [SerializeField] Sprite[] stageSprites;
    [SerializeField] float[] stageThresholds = { 25f, 50f, 75f };
    [SerializeField] Gradient tintOverLevel; 

    SpriteRenderer sr;
    int stage = -1;

    public float Level => level;
    public bool IsInert => level >= 100f;   // fully destroyed: stops spreading
    public bool IsRestored { get; private set; }
    public Vector2 Position { get; private set; }

    public float World = 0;

    [Header("Behavior")]
    [SerializeField] bool canSpread = true;      // damages neighbors once past the spread threshold
    [SerializeField] bool canBeSpreadTo = true;

    public bool CanSpread => canSpread;
    public bool CanBeSpreadTo => canBeSpreadTo;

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
        if (IsInert || IsRestored || amount <= 0f) return;
        if (level <= 0 && amount > 0) destroyedObjects++;
        level = Mathf.Min(100f, level + amount);
        WorldHealthManager.Instance.MarkActive(this);
        RefreshVisual();
    }

    void RefreshVisual()
    {
        if (sr == null) return;

        // Tint: updates on every level change
        sr.color = tintOverLevel.Evaluate(level / 100f);

        // Sprite swap: only touch the sprite when the stage changes
        int newStage = 0;
        for (int i = 0; i < stageThresholds.Length; i++)
            if (level >= stageThresholds[i]) newStage = i + 1;

        if (newStage == stage) return;
        stage = newStage;
        if (stage < stageSprites.Length)
            sr.sprite = stageSprites[stage];
    }

    [ContextMenu("Ignite")]
    void Ignite() => AddDamage(20f);
}
