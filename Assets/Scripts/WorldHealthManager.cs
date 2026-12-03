using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]   // Instance must exist before objects register
public class WorldHealthManager : MonoBehaviour
{
    public static WorldHealthManager Instance { get; private set; }

    [Header("Tick")]
    [SerializeField] float tickInterval = 0.2f;

    [Header("Self-progression")]
    [SerializeField] AnimationCurve decayCurve = AnimationCurve.EaseInOut(0, 0.5f, 1, 8f);

    [Header("Spread")]
    [SerializeField] float spreadThreshold = 30f;   // level at which a spreader starts hurting neighbors
    [SerializeField] float spreadRadius = 2.5f;
    [SerializeField] float spreadDamagePerSecond = 6f;

    readonly List<DestructibleObject> all = new();
    readonly HashSet<DestructibleObject> active = new();            // damaged, not yet burnt out
    readonly Dictionary<DestructibleObject, float> pending = new(); // damage queued this tick

    float accumulator;

    public IReadOnlyList<DestructibleObject> All => all;

    void Awake() => Instance = this;

    // ---------- registration ----------
    public void Register(DestructibleObject o)
    {
        all.Add(o);
        if (o.Level > 0f && !o.IsInert) active.Add(o);   // e.g. loaded from a save
    }

    public void Unregister(DestructibleObject o)
    {
        all.Remove(o);
        active.Remove(o);
    }

    public void MarkActive(DestructibleObject o) => active.Add(o);

    // Everything within radius of center (a plain scan: fine at this scale)
    public void QueryRadius(Vector2 center, float radius, List<DestructibleObject> results)
    {
        results.Clear();
        float r2 = radius * radius;
        foreach (var o in all)
            if ((o.Position - center).sqrMagnitude <= r2)
                results.Add(o);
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
        float r2 = spreadRadius * spreadRadius;

        foreach (var o in active)
        {
            // Damaged objects keep getting worse on their own
            Queue(o, decayCurve.Evaluate(o.Level / 100f) * dt);

            // Burning spreaders hurt nearby objects that can be spread to
            if (!o.CanSpread || o.Level < spreadThreshold) continue;

            float intensity = o.Level / 100f;
            foreach (var n in all)
            {
                if (n == o || !n.CanBeSpreadTo || n.IsInert) continue;

                float d2 = (n.Position - o.Position).sqrMagnitude;
                if (d2 > r2) continue;

                float falloff = 1f - Mathf.Sqrt(d2) / spreadRadius;
                Queue(n, spreadDamagePerSecond * intensity * falloff * dt);
            }
        }

        // Apply everything at once (so iteration order doesn't matter)
        foreach (var kv in pending) kv.Key.AddDamage(kv.Value);
        pending.Clear();

        active.RemoveWhere(o => o.IsInert || o.Level <= 0f);
    }

    void Queue(DestructibleObject o, float amount)
    {
        pending.TryGetValue(o, out float current);
        pending[o] = current + amount;
    }
}
