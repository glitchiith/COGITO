using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerScript : MonoBehaviour
{
    CharacterController cc;
    public float speed = 10f;
    Animator playerAnim;
    Vector2 moveInput;
    public LayerMask groundLayer;
    public float jumpHeight = 1f;
    float jumpSpeed;
    public Transform legs;
    public Vector3 velocity;
    bool jump = false;
    public float recoilShift = 0.3f;
    void Start()
    {
        cc = GetComponent<CharacterController>();
        playerAnim = GetComponent<Animator>();
        jumpSpeed = Mathf.Sqrt(-2 * Physics.gravity.y * jumpHeight);
    }
    void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
        if (moveInput != Vector2.zero)
        {
            transform.rotation = Quaternion.LookRotation(new Vector3(moveInput.x, 0, moveInput.y), Vector3.up);
        }
    }
    void OnPunch()
    {
        playerAnim.SetTrigger("Punch");
        recoil();//only to check recoil
    }
    void OnSlash()
    {
        playerAnim.SetTrigger("Slash");
    }
    void OnDash()
    {
        playerAnim.SetTrigger("Dash");
    }
    void OnJump()
    {
        if (cc.isGrounded)
        {
            jump = true;
        }
    }
    // Update is called once per frame
    void Update()
    {
        velocity = speed * (Vector3.forward * moveInput.y + Vector3.right * moveInput.x) + velocity.y * transform.up;
        if (!cc.isGrounded)
        {
            velocity -= 9.8f*Time.deltaTime*transform.up;
        }
        else
        {
            velocity.y = -0.1f;
        }
        if (jump)
        {
            velocity.y += jumpSpeed;
            jump = false;
        }
        cc.Move( Time.deltaTime* velocity);
    }
    public void recoil()
    {
        cc.Move(-recoilShift*transform.forward);
    }

}
