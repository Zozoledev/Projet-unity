using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject prefab;
    public GameObject powerup;
    private float spawnRange = 9;
    public int EnemyCount;
    private int waveManagement = 1;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemyWave(waveManagement);
        SpawnPowerUp();
        
        
    }

    void SpawnPowerUp()
    {
        Instantiate(powerup, SpawnPrefabs(), powerup.transform.rotation);
    }

    void SpawnEnemyWave(int NumberSpawn)
    {
        for (int i = 0; i < NumberSpawn; i++)
        {
            Instantiate(prefab, SpawnPrefabs(), prefab.transform.rotation);
        }
    }
    // Update is called once per frame
    void Update()
    {
        EnemyCount = FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length;
        if(EnemyCount == 0)
        {
            waveManagement++;
            SpawnEnemyWave(waveManagement);
            SpawnPowerUp();
        }
        
    }

    private Vector3 SpawnPrefabs()
    {
        float spawnX = Random.Range(-spawnRange, spawnRange);
        float spawnZ = Random.Range(-spawnRange, spawnRange);
        Vector3 RandomPos = new Vector3(spawnX, 0.7f, spawnZ);
        return RandomPos;
    }


}
