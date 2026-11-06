using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]               // make sure Instance exists before objects register
public class WorldHealthManager : MonoBehaviour
{
    public static WorldHealthManager Instance { get; private set; }

    [Header("Tick")]
    [SerializeField] float tickInterval = 0.2f;

    [Header("Self-progression (x: level/100, y: damage per second)")]
    [SerializeField] AnimationCurve decayCurve = AnimationCurve.EaseInOut(0, 0.5f, 1, 8f);

    [Header("Spread")]
    [SerializeField] float spreadThreshold = 30f;   // level at which an object starts hurting neighbors
    [SerializeField] float spreadRadius = 2.5f;
    [SerializeField] float spreadDamagePerSecond = 6f;

    [Header("Spatial grid")]
    [SerializeField] float cellSize = 4f;

    // --- state ---
    readonly Dictionary<Vector2Int, List<DestructibleObject>> grid = new();
    readonly HashSet<DestructibleObject> active = new();          // damaged, not yet inert
    readonly List<DamageSource> sources = new();

    // reusable buffers (avoid GC allocations every tick)
    readonly Dictionary<DestructibleObject, float> pending = new();
    readonly List<DestructibleObject> toRemove = new();
    readonly List<DestructibleObject> queryBuffer = new();

    float accumulator;

    void Awake() => Instance = this;

    // ---------- registration ----------
    Vector2Int CellOf(Vector2 p) =>
        new(Mathf.FloorToInt(p.x / cellSize), Mathf.FloorToInt(p.y / cellSize));

    public void Register(DestructibleObject o)
    {
        var c = CellOf(o.transform.position);
        if (!grid.TryGetValue(c, out var list)) grid[c] = list = new List<DestructibleObject>();
        list.Add(o);
        if (o.Level > 0f && !o.IsInert) active.Add(o);   // e.g. loaded from a save
    }

    public void Unregister(DestructibleObject o)
    {
        if (grid.TryGetValue(CellOf(o.transform.position), out var list)) list.Remove(o);
        active.Remove(o);
    }

    public void Register(DamageSource s) => sources.Add(s);
    public void Unregister(DamageSource s) => sources.Remove(s);
    public void MarkActive(DestructibleObject o) => active.Add(o);

    // ---------- spatial query ----------
    public void QueryRadius(Vector2 center, float radius, List<DestructibleObject> results)
    {
        results.Clear();
        var min = CellOf(center - Vector2.one * radius);
        var max = CellOf(center + Vector2.one * radius);
        float r2 = radius * radius;

        for (int x = min.x; x <= max.x; x++)
        for (int y = min.y; y <= max.y; y++)
        {
            if (!grid.TryGetValue(new Vector2Int(x, y), out var list)) continue;
            foreach (var o in list)
                if (((Vector2)o.transform.position - center).sqrMagnitude <= r2)
                    results.Add(o);
        }
    }

    // ---------- simulation ----------
    void Update()
    {
        accumulator += Time.deltaTime;
        while (accumulator >= tickInterval)
        {
            accumulator -= tickInterval;
            Tick(tickInterval);
        }
    }

    void Tick(float dt)
    {
        // 1. Sources damage everything in range
        foreach (var s in sources)
        {
            if (!s.Active) continue;
            QueryRadius(s.Position, s.radius, queryBuffer);
            foreach (var o in queryBuffer) Queue(o, s.damagePerSecond * dt);
        }

        // 2. Damaged objects keep getting worse on their own, and spread
        foreach (var o in active)
        {
            if (o.Level <= 0f || o.IsInert) { toRemove.Add(o); continue; }

            Queue(o, decayCurve.Evaluate(o.Level / 100f) * dt);

            if (o.CanSpread && o.Level >= spreadThreshold)
            {
                float intensity = o.Level / 100f;
                QueryRadius(o.Position, spreadRadius, queryBuffer);
                foreach (var n in queryBuffer)
                {
                    if (n == o || n.IsInert) continue;
                    float dist = Vector2.Distance(o.Position, n.Position);
                    float falloff = 1f - dist / spreadRadius;
                    Queue(n, spreadDamagePerSecond * intensity * falloff * dt);
                }
            }
        }

        // 3. Apply everything at once (so iteration order doesn't matter)
        foreach (var kv in pending) kv.Key.AddDamage(kv.Value);
        pending.Clear();

        foreach (var o in toRemove) active.Remove(o);
        toRemove.Clear();
    }

    void Queue(DestructibleObject o, float amount)
    {
        pending.TryGetValue(o, out float current);
        pending[o] = current + amount;
    }
}
