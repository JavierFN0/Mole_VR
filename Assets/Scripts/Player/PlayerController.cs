using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private GameObject cameraview;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //sens = cameraview.GetComponent<CameraControl>().GetSensitivity();
    }

    // Update is called once per frame

    private void FixedUpdate()
    {
        PhysicsMovement();
    }

    void OldMovement()
    {
        
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(moveX, 0f, moveZ).normalized * (speed * Time.deltaTime);
        transform.Translate(movement);
    }
    
    void PhysicsMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 movement = ((transform.right * moveX) + (transform.forward * moveZ))* speed;
        rb.linearVelocity = movement;
    }
}
