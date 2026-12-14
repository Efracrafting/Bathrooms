using UnityEngine;
using PurrNet;

public class PapuMovimiento : NetworkBehaviour
{
    public float speed = 5f;

 
    void Start()
    {
 
    }

    void Update()
    {
         
        if (!isOwner)
            return;
        
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0, vertical);

        transform.Translate(movement * speed * Time.deltaTime);
    }
}