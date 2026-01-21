using UnityEngine;

public class movment : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     public float speed = 3f;

    void Start()
    {
        
    }
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}



// Update is called once per frame









   


