using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;

    private float lastSpawnTime = -Mathf.Infinity; // temps du dernier spawn
    public float spawnCooldown = 1.2f; // délai entre deux spawns

    void Update()
    {
        // Quand on appuie sur Espace et que le cooldown est écoulé
        if (Input.GetKeyDown(KeyCode.Space) && Time.time - lastSpawnTime > spawnCooldown)
        {
            Debug.Log("I enter");
            lastSpawnTime = Time.time; // reset le timer ici
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
        }
    }
}
