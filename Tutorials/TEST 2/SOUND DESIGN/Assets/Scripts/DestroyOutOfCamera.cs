using UnityEngine;

public class DestroyOutOfCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float LeftMax = -1.0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < LeftMax)
        {
            Destroy(gameObject);
        }

        
    }
}
