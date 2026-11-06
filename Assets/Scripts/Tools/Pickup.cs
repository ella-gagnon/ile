using UnityEngine;

public interface Pickup
{
    public void OnClick(Clickable obj);
    public void OnPickup();
    public void OnPutDown();
}
