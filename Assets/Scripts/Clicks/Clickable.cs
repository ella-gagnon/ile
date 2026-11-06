using UnityEngine;
using UnityEngine.EventSystems;

public class Clickable : MonoBehaviour, IPointerClickHandler
{
    public ClickAction action;

    public void OnPointerClick(PointerEventData e)
    {
        Debug.Log("Checking held...");
        var held = HeldItemManager.Instance.getHeldObject();
        if (held != null)
        {
            held.OnClick(this);   // the held item decides what the click does
            Debug.Log("Calling OnClick");
            return;
        }

        if (action != null)       // not `action?.`: it skips Unity's null check
            action.Execute(gameObject, gameObject);
    }
}