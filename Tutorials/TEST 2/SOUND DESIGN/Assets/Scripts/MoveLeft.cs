using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MoveLeft : MonoBehaviour
{
    public float speed;
    private PlayerController playerscripts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerscripts = GameObject.Find("Player").GetComponent<PlayerController>();

    }

    // Update is called once per frame
    void Update()
    {
        if (!playerscripts.GameOver)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);

        }
        
        
    }
}
