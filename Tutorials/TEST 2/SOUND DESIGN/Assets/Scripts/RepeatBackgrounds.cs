using UnityEngine;

public class RepeatBackgrounds : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 StartPos;
    private float RepeatWidth;
   
    void Start()
    {
        StartPos = transform.position;
        RepeatWidth = GetComponent<BoxCollider>().size.x / 2;
        
            
    }

    // Update is called once per frame
    void Update()
    {
        if((transform.position.x < StartPos.x - RepeatWidth))
        {
            transform.position = StartPos;
        }
    }
}
