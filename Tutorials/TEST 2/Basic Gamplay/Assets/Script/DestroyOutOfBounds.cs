using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{

    public float MaxZ = 30;
    public float MinZ = -10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.z > MaxZ)
        {
            Destroy(gameObject);
        }else if(transform.position.z < MinZ)
        {
            Debug.Log("GAME OVER !!!");
            Destroy(gameObject);

        }
        
    }
}
