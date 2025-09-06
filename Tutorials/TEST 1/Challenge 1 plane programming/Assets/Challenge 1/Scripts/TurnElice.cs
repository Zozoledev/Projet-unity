using UnityEngine;

public class TurnElice : MonoBehaviour
{

    public float Turnspeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.Rotate(Vector3.forward, Turnspeed * Time.deltaTime);
    }

}

