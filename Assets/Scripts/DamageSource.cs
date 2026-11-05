using UnityEngine;

public class DamageSource : MonoBehaviour
{
    public float radius = 3f;
    public float damagePerSecond = 5f;
    public bool Active { get; private set; } = true;
    public Vector2 Position => transform.position;

    void OnEnable()  => WorldHealthManager.Instance.Register(this);
    void OnDisable() { if (WorldHealthManager.Instance != null) WorldHealthManager.Instance.Unregister(this); }

    public void Extinguish()                 // called by the restoration tool
    {
        Active = false;
        gameObject.SetActive(false);         // or play an animation first
    }
}
