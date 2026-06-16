using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    Rigidbody rb;
    public float speed = 10f;
    Vector2 moveInput;
    public LayerMask groundLayer;
    public float jumpSpeed = 10f;
    public Transform legs;
    Vector3 velocity;
    bool jump = false;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
        rb.linearVelocity = speed * (transform.forward * moveInput.y + transform.right * moveInput.x).normalized;
    }
    void OnJump()
    {
        if (Physics.CheckSphere(legs.position, 0.5f, groundLayer))
        {
            jump = true;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        velocity = rb.linearVelocity;
        //velocity = speed * (transform.forward * moveInput.y + transform.right * moveInput.x);
        if (jump)
        {
            velocity.y += jumpSpeed;
            jump = false;
        }
        rb.linearVelocity = velocity;
    }
}
