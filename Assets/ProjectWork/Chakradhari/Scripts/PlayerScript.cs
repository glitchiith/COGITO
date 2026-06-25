using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerScript : MonoBehaviour
{
    //Player Control variables -----------------------
    // current velocity of the player
    public Vector3 velocity;
    CharacterController cc;
    //max spped of the player
    public float speed = 10f;
    // input provided by the player
    Vector2 moveInput;
    public float jumpHeight = 1f;
    //rotation varibales
    Vector3 targetRotation;
    Vector3 currentRotation;
    public float maxRotationSpeed;
    //Jump variables ------------------ 
    float jumpSpeed;
    bool jump = false;
    //recoil ? -> to be made
    public float recoilShift = 0.3f;
    Animator playerAnim;
    void Start()
    {
        //just for testing
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //----
        cc = GetComponent<CharacterController>();
        playerAnim = GetComponent<Animator>();
        jumpSpeed = Mathf.Sqrt(-2 * Physics.gravity.y * jumpHeight);
    }
    // All player inputs from input system
    void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
        if (moveInput != Vector2.zero)
        {
            targetRotation = new Vector3(moveInput.x, 0, moveInput.y);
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
    //--------------------------------------
    void Update()
    {
        currentRotation = Vector3.MoveTowards(currentRotation, targetRotation, maxRotationSpeed*Time.deltaTime); 
        transform.rotation = Quaternion.LookRotation(currentRotation, Vector3.up);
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
    public void recoil()//to be updated
    {
        cc.Move(-recoilShift*transform.forward);
    }

}
