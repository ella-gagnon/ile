using UnityEngine;

public class WaterBucket : MonoBehaviour, Pickup
{
    [SerializeField] float healAmount = 30f;
    [SerializeField] Texture2D cursorTexture;
    [SerializeField] Vector2 cursorHotspot = Vector2.zero;

    SpriteRenderer sr;
    Collider2D col;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    // Called by Clickable when the player clicks something while holding this
    public void OnClick(Clickable obj)
    {
        var tree = obj.GetComponent<DestructibleObject>();
        if (tree != null) tree.Heal(healAmount);
        Debug.Log("OnClick Called for Bucket...");
    }

    public void OnPickup()
    {
        Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.Auto);
        sr.enabled = false;     // hide the world bucket, but keep the object alive
        col.enabled = false;
    }

    public void OnPutDown()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        sr.enabled = true;      // reappears where it was
        col.enabled = true;
    }
}   