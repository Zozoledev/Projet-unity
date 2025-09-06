using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float HorizontalInput;
    public float Speed;
    public float Xrange;

    public GameObject ProjectilPrefab;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -Xrange)
        {
            transform.position = new Vector3(-Xrange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > Xrange)
        {
            transform.position = new Vector3(Xrange, transform.position.y, transform.position.z);
        }
        HorizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * Time.deltaTime * Speed * HorizontalInput);

        if(Input.GetKeyDown(KeyCode.Space)) {

            Instantiate(ProjectilPrefab, transform.position, ProjectilPrefab.transform.rotation);

            

        }
    }

}


