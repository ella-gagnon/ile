using UnityEngine;
using System.Collections.Generic;

public class RandomCloner : MonoBehaviour
{
    public List<GameObject> options = new List<GameObject>();
    public GameObject AreaObject;
    public Transform Parent;
    private EdgeCollider2D Area;

    private List<Vector2> placed = new List<Vector2>();

    public bool RunOnStart = false;
    public int Count = 0;
    public int MaxAttempts = 100;
    public float Spacing = 1f;
    public float Padding = 0.5f;   // keep-out distance from the edges, in world units
    private float MaxRotation = 4f;
    private float MinScale = 0.8f;
    private float MaxScale = 1.1f;

    void Start()
    {
        Area = AreaObject.GetComponentsInChildren<EdgeCollider2D>(true)[0];
        if (RunOnStart && Count > 0)
        {
            Debug.Log("Creating " + Count + " objects:");
            for (int i = 0; i < Count; i++)
            {
                Teleport();
                if (!Clone()) return;
                Debug.Log("Placed object " + i);
            }
        }
    }

    // Moves this object to a random point inside the area.
    bool Teleport()
    {
        if (Area == null) return false;
        Bounds b = Area.bounds;
        for (int i = 0; i < MaxAttempts; i++)
        {
            Vector2 p = new Vector2(
                Random.Range(b.min.x, b.max.x),
                Random.Range(b.min.y, b.max.y)
                );

            if (IsInsideEdges(p) && IsFree(p) && FarFromEdges(p))
            {
                transform.position = new Vector3(p.x, p.y, transform.position.z);
                return true;
            }
        }
        return false;
    }

    // Spawns a random option at this object's current position.
    bool Clone()
    {
        if (options.Count == 0)
        {
            Debug.LogWarning("RandomCloner has no options to clone.");
            return false;
        }
        GameObject prefab = options[Random.Range(0, options.Count)];

        Quaternion rot = Quaternion.Euler(0f, 0f, Random.Range(-MaxRotation, MaxRotation));
        GameObject clone = Instantiate(prefab, transform.position, rot, Parent);

        
        float s = Random.Range(MinScale, MaxScale);
        clone.transform.localScale = prefab.transform.localScale * s;

        placed.Add(transform.position);

        return true;
    }

    bool IsFree(Vector2 p)
    {
        foreach (Vector2 other in placed)
            if ((other - p).sqrMagnitude < Spacing * Spacing) return false;
        return true;
    }

    bool IsInsideEdges(Vector2 point)
    {
        Vector2[] local = Area.points;
        int n = local.Length;
        bool inside = false;

        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            Vector2 a = Area.transform.TransformPoint(local[i] + Area.offset);
            Vector2 c = Area.transform.TransformPoint(local[j] + Area.offset);

            if ((a.y > point.y) != (c.y > point.y) &&
                point.x < (c.x - a.x) * (point.y - a.y) / (c.y - a.y) + a.x)
            {
                inside = !inside;
            }
        }
        return inside;
    }

    // True if p is at least Padding away from every edge segment.
    bool FarFromEdges(Vector2 p)
    {
        Vector2[] local = Area.points;
        int n = local.Length;
        float minSqr = Padding * Padding;

        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            Vector2 a = Area.transform.TransformPoint(local[i] + Area.offset);
            Vector2 b = Area.transform.TransformPoint(local[j] + Area.offset);
            if (SqrDistToSegment(p, a, b) < minSqr) return false;
        }
        return true;
    }

    float SqrDistToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float lenSqr = ab.sqrMagnitude;
        if (lenSqr < 1e-8f) return (p - a).sqrMagnitude;   // degenerate segment

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSqr);
        return (p - (a + ab * t)).sqrMagnitude;
    }
}
