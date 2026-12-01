using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    GameObject player;
    private float speed = 3;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(player.transform);
        PhysicsMove();
        //transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
    
    void PhysicsMove()
    {
        Vector3 movement = transform.forward * speed;
        rb.linearVelocity = movement;
    }
}
