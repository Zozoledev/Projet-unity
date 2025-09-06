using UnityEngine;

public class SpawnManger : MonoBehaviour
{

    public GameObject obstaclePrefab;
    private Vector3 SpawnPos = new Vector3 (25, 0, 0);
    private PlayerController playerscripts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnObstacle", 2.0f, 2.0f);
        playerscripts = GameObject.Find("Player").GetComponent<PlayerController>();


    }

    // Update is called once per frame
    void Update()
    {
            
        
    }

    void SpawnObstacle()
    {
        if (!playerscripts.GameOver)
        {
            Instantiate(obstaclePrefab, SpawnPos, obstaclePrefab.transform.rotation);

        }
        
    }
}
