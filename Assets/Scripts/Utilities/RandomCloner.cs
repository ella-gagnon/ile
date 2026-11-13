using UnityEngine;
using System.Collections.Generic;

public class RandomCloner : MonoBehaviour
{
    public List<GameObject> options = new List<GameObject>();
    public GameObject AreaObject;
    public Transform Parent;

    // World-space outline of the spawn area, built once in Start
    private Vector2[] areaPoints;
    private Vector2 areaMin, areaMax;

    private List<Vector2> placed = new List<Vector2>();

    public bool RunOnStart = false;
    public int Count = 0;
    public int MaxAttempts = 100;
    public float Spacing = 1f;
    public float Padding = 0.5f;   // keep-out distance from the edges, in world units
    private float MaxRotation = 0f;
    private float MinScale = 0.8f;
    private float MaxScale = 1.1f;

    void Start()
    {
        if (!BuildArea()) return;

        if (RunOnStart && Count > 0)
        {
            Debug.Log("Creating " + Count + " objects:");
            for (int i = 0; i < Count; i++)
            {
                if (!Teleport())
                {
                    Debug.LogWarning("Couldn't find a free spot for object " + i + "; stopping.");
                    return;
                }
                if (!Clone()) return;
                Debug.Log("Placed object " + i);
            }
        }
    }

    // Reads the EdgeCollider2D or BoxCollider2D under AreaObject and converts it
    // to a world-space polygon. Edge colliders take priority if both exist.
    bool BuildArea()
    {
        if (AreaObject == null)
        {
            Debug.LogError("RandomCloner: AreaObject is not assigned.", this);
            return false;
        }

        EdgeCollider2D edge = AreaObject.GetComponentInChildren<EdgeCollider2D>(true);
        BoxCollider2D box = AreaObject.GetComponentInChildren<BoxCollider2D>(true);

        if (edge != null)
        {
            Vector2[] local = edge.points;
            areaPoints = new Vector2[local.Length];
            for (int i = 0; i < local.Length; i++)
                areaPoints[i] = edge.transform.TransformPoint(local[i] + edge.offset);
        }
        else if (box != null)
        {
            Vector2 h = box.size * 0.5f;
            Vector2 o = box.offset;
            Transform t = box.transform;
            areaPoints = new Vector2[]
            {
                t.TransformPoint(o + new Vector2(-h.x, -h.y)),
                t.TransformPoint(o + new Vector2( h.x, -h.y)),
                t.TransformPoint(o + new Vector2( h.x,  h.y)),
                t.TransformPoint(o + new Vector2(-h.x,  h.y)),
            };
        }
        else
        {
            Debug.LogError("RandomCloner: no EdgeCollider2D or BoxCollider2D found under AreaObject.", this);
            return false;
        }

        if (areaPoints.Length < 3)
        {
            Debug.LogError("RandomCloner: the area needs at least 3 points.", this);
            return false;
        }

        // Bounding box of the polygon, used for picking random candidate points
        areaMin = areaMax = areaPoints[0];
        foreach (Vector2 p in areaPoints)
        {
            areaMin = Vector2.Min(areaMin, p);
            areaMax = Vector2.Max(areaMax, p);
        }
        return true;
    }

    // Moves this object to a random point inside the area.
    bool Teleport()
    {
        if (areaPoints == null) return false;
        for (int i = 0; i < MaxAttempts; i++)
        {
            Vector2 p = new Vector2(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y)
            );

            if (IsInsideArea(p) && IsFree(p) && FarFromEdges(p))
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

    // Standard point-in-polygon (ray casting) against the world-space outline
    bool IsInsideArea(Vector2 point)
    {
        int n = areaPoints.Length;
        bool inside = false;

        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            Vector2 a = areaPoints[i];
            Vector2 c = areaPoints[j];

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
        int n = areaPoints.Length;
        float minSqr = Padding * Padding;

        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            if (SqrDistToSegment(p, areaPoints[i], areaPoints[j]) < minSqr) return false;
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
