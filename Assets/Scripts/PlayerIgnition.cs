using System.Collections.Generic;
using UnityEngine;

public class PlayerIgnition : MonoBehaviour
{
    [SerializeField] float gracePeriod = 90f;        // no damage at first
    [SerializeField] float radius = 6f;
    [SerializeField] float startInterval = 6f;       // seconds between ignitions...
    [SerializeField] float minInterval = 1f;         // ...ramping down to this
    [SerializeField] float rampSeconds = 180f;
    [SerializeField] float ignitionDamage = 15f;

    [SerializeField] int maxTotalIgnitions = 15;
    int totalIgnitions;

    readonly List<DestructibleObject> buffer = new();
    float timeInArea, timer;

    void Update()
    {
        if (totalIgnitions >= maxTotalIgnitions) { enabled = false; return; }
        timeInArea += Time.deltaTime;
        if (timeInArea < gracePeriod) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        float t = Mathf.Clamp01((timeInArea - gracePeriod) / rampSeconds);
        timer = Mathf.Lerp(startInterval, minInterval, t);

        WorldHealthManager.Instance.QueryRadius(transform.position, radius, buffer);
        buffer.RemoveAll(o => o.Level > 0f || !o.CanSpread);
        if (buffer.Count == 0) return;

        buffer[Random.Range(0, buffer.Count)].AddDamage(ignitionDamage);
        totalIgnitions++;
    }
}
