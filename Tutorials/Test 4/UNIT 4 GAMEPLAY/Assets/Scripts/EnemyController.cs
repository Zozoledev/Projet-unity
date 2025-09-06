using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed;
    private Rigidbody enemyrb;
    private GameObject player;
    void Start()
    {
        

        enemyrb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookdirection = (player.transform.position - transform.position).normalized;
        enemyrb.AddForce(lookdirection * speed);
        if (transform.position.y < -3)
        {
            Destroy(gameObject);
        }

    }
}
