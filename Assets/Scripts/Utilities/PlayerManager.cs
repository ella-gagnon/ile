using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; set; }
    
    public int World = 0;

    void Awake() => Instance = this;
}
