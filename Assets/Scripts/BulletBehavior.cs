using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public float OnScreenDelay = 3f;
    void Start()
    {
        Destroy(gameObject, OnScreenDelay);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
