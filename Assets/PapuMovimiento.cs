using UnityEngine;
using PurrNet;
using UnityEditor.UI;

public class PapuMovimiento : NetworkBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 200f;
    private float xRotation = 0f;
    [SerializeField, Range(0, 180)] private float fov = 90f;

    private Transform camara;
    void Start()
    {
        if (isOwner)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            GameObject objeto = new GameObject("papuObjeto");
            objeto.transform.SetParent(this.transform);
            Vector3 posCam = new Vector3(0f,1.5f,0f);
            objeto.transform.SetPositionAndRotation(this.transform.position + posCam, this.transform.rotation);

            Camera myCam = objeto.AddComponent<Camera>();
            
            myCam.fieldOfView = fov;
            myCam.nearClipPlane = 0.3f;
            myCam.farClipPlane = 1000f;
            myCam.transform.localScale = Vector3.one;
            camara = objeto.transform;
        }

    }

    void Update()
    {
         
        if (!isOwner)
            return;
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        camara.localRotation =Quaternion.Euler(xRotation, 0f, 0f);
        this.transform.Rotate(Vector3.up * mouseX);

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movement = new Vector3(horizontal, 0, vertical);

        movement.Normalize();

        if (Input.GetKey(KeyCode.LeftShift))
        {
            movement *= 2f;
        }
        
        transform.Translate(movement * speed * Time.deltaTime);
    }
}