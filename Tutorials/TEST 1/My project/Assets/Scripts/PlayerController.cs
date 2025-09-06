using JetBrains.Annotations;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        
    }

    // Update is called once per frame
    public float speed = 20;
    public float turnSpeed;
    public float HorizontalInput;
    public float ForwardInput;
    void Update()
    {
        HorizontalInput = Input.GetAxis("Horizontal");
        ForwardInput = Input.GetAxis("Vertical");

        //Move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * speed * ForwardInput);
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * HorizontalInput);



    }
}
