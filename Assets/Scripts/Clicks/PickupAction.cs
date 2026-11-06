using UnityEngine;

[CreateAssetMenu(menuName = "Actions/Items/Pick Up")]
public class PickupAction : ClickAction
{
    public override void Execute(GameObject target, GameObject actor)
    {
        var pickup = target.GetComponent<Pickup>();   // works with interfaces
        if (pickup != null)
            HeldItemManager.Instance.setHeldObject(pickup);
    }
}