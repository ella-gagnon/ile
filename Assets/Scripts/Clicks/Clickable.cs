using UnityEngine;
using UnityEngine.EventSystems;

public class Clickable : MonoBehaviour, IPointerClickHandler
{
    public ClickAction action;

    public void OnPointerClick(PointerEventData e)
    {
        if (action != null)       // not `action?.`: it skips Unity's null check
            action.Execute(gameObject, gameObject);
    }
}
