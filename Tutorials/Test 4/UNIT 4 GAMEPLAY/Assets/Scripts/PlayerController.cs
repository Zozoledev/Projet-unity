using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rigibody;
    public float speed;
    private GameObject focalpoint;
    public bool haspowerup = false;
    public float powerupStrength = 15.0f;
    public GameObject powerupIndicator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigibody = GetComponent<Rigidbody>();
        focalpoint = GameObject.Find("FocalPoint");


    }

    // Update is called once per frame
    void Update()
    {
        if(powerupIndicator.activeInHierarchy) powerupIndicator.transform.Rotate(0, 90 * Time.deltaTime, 0);
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);
        float forwardInput = Input.GetAxis("Vertical");
        rigibody.AddForce(focalpoint.transform.forward * speed * forwardInput);
        
        if (transform.position.y < -5)
        {
            transform.position = new Vector3(0, 0.5f, 0);
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Powerup"))
        {
            haspowerup = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerupCountDownRoutine());
            powerupIndicator.gameObject.SetActive(true);


        }

    }

    IEnumerator PowerupCountDownRoutine()
    {
        yield return new WaitForSeconds(7);
        haspowerup = false;

        powerupIndicator.gameObject.SetActive(false);
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && haspowerup)
        {
            Rigidbody enemyRigibody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 AwayFromPlayer = (collision.gameObject.transform.position - transform.position);

            enemyRigibody.AddForce(AwayFromPlayer * powerupStrength, ForceMode.Impulse);

        }
    }
}
