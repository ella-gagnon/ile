using UnityEngine;

public class HeldItemManager : MonoBehaviour
{
    public static HeldItemManager Instance { get; private set; }

    private Pickup heldObject = null;

    void Awake() => Instance = this;

    public void setHeldObject(Pickup obj)
    {
        if (heldObject != null) heldObject.OnPutDown();
        heldObject = obj;
        if (heldObject != null) heldObject.OnPickup();
    }

    public Pickup getHeldObject() => heldObject;

    public void Drop() => setHeldObject(null);

    void Update()
    {
        // right-click to put the item down (legacy Input; see note below)
        if (heldObject != null && Input.GetMouseButtonDown(1)) Drop();
    }
}