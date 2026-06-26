using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerScript : MonoBehaviour
{
    //Player Control variables -----------------------
    // current velocity of the player
    Vector3 velocity;
    public Vector3 forward = Vector3.forward;
    Vector3 right;
    CharacterController cc;
    //max spped of the player
    public float normalSpeed = 10f;
    float _speed = 0f;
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
    //Buff --------------
    BuffManager buffManager;
    public Buff testBuff;
    void Start()
    {
        cc = GetComponent<CharacterController>();
        playerAnim = GetComponent<Animator>();
        buffManager = GetComponent<BuffManager>();

        _speed = normalSpeed;
        forward = forward.normalized;
        right = Vector3.Cross(Vector3.up, forward);
        jumpSpeed = Mathf.Sqrt(-2 * Physics.gravity.y * jumpHeight);
        targetRotation = Vector3.forward;
        buffManager.AddBuff(testBuff);
    }
    // All player inputs from input system
    void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
        if (moveInput != Vector2.zero)
        {
            targetRotation = right * moveInput.x + moveInput.y * forward;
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
    void OnBuff1()
    {
        print("Should Activate " + buffManager.GetStoredBuff(0).BuffId);
        buffManager.ActivateStoredBuff(0);
        updateStats();
    }
    void OnBuff2()
    {
        print("Should Activate " + buffManager.GetStoredBuff(1).BuffId);
        buffManager.ActivateStoredBuff(1);
        updateStats();
    }
    void OnBuff3()
    {
        print("Should Activate " + buffManager.GetStoredBuff(2).BuffId);
        buffManager.ActivateStoredBuff(2);
        updateStats();
    }
    //--------------------------------------
    void Update()
    {
        //buff check if any expired----------
        bool ifAnyExpired = buffManager.UpdateTemporaryBuffs();
        if (ifAnyExpired)
        {
            updateStats();
        }
        //-----------------------------------
        currentRotation = Vector3.MoveTowards(currentRotation, targetRotation, maxRotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(currentRotation, Vector3.up);
        velocity = _speed * (forward * moveInput.y + right * moveInput.x) + velocity.y * transform.up;
        if (!cc.isGrounded)
        {
            velocity -= 9.8f * Time.deltaTime * transform.up;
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
        cc.Move(Time.deltaTime * velocity);
    }
    public void recoil()//to be updated
    {
        cc.Move(-recoilShift * transform.forward);
    }
    void updateStats()
    {
        print("Before speed " + _speed);
        _speed = normalSpeed*buffManager.GetPercentMultiplier(StatType.Speed);   
        print("after speed " + _speed);
    }
    void resetSpeed()
    {
        _speed = normalSpeed;
    }
}
