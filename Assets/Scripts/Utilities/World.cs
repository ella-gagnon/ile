using UnityEngine;

public class World : MonoBehaviour
{
    public string playerTag;
    public int worldNumber = 0;

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.gameObject.tag == playerTag) 
        {
            Debug.Log("Player has entered " + worldNumber);
            PlayerManager.Instance.World = worldNumber;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag == playerTag)
        {
            Debug.Log("Player has left " + worldNumber);
            PlayerManager.Instance.World = 0;
        }
    }
}
