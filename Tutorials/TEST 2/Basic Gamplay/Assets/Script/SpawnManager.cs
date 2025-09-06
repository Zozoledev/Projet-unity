using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject[] animalPrefabs;
    public int MaxX = 20;
    public int MaxZ = 20;

    private float startDelay = 2.0f;
    private float RepeatDelay = 1.5f;
    
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, RepeatDelay);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.S))
        {
            SpawnRandomAnimal();
            
           
        }


        
    }
    
    void SpawnRandomAnimal()
    {
        int AnimalIndex = Random.Range(0, animalPrefabs.Length);
        Instantiate(animalPrefabs[AnimalIndex], new Vector3(Random.Range(-MaxX, MaxX), 0, MaxZ), animalPrefabs[AnimalIndex].transform.rotation);

    }
}
