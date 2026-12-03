using UnityEngine;

public class SmokeManager : MonoBehaviour
{
    public static SmokeManager Instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       Instance = this; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void End() {
        Instance = null;
    }
}
