using UnityEngine;

public class HeldItemManager
{
    public static HeldItemManager Instance { get; private set; }

    private Pickup heldObject = null;

    void Awake() => Instance = this;
    
    public void setHeldObject(Pickup obj)
    {
        heldObject = obj;
    }

    public Pickup getHeldObject()
    {
        return heldObject;
    }
}
