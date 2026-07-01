//using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(HealthScript))]
[RequireComponent(typeof(BuffManager))]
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
    bool takeInput = false;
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
    public BuffManager buffManager;
    public Buff testBuff;
    //Health
    HealthScript healthScript;
    //UI -----------
    public PlayerUIScript playerUIScript;
    void Start()
    {
        cc = GetComponent<CharacterController>();
        playerAnim = GetComponent<Animator>();
        buffManager = GetComponent<BuffManager>();
        healthScript = GetComponent<HealthScript>();

        _speed = normalSpeed;
        forward = forward.normalized;
        right = Vector3.Cross(Vector3.up, forward);
        jumpSpeed = Mathf.Sqrt(-2 * Physics.gravity.y * jumpHeight);
        targetRotation = Vector3.forward;
        //buffManager.AddBuff(testBuff);
        UpdateUI();
    }
    
    // All player inputs from input system
    void OnMove(InputValue input)
    {
        if (takeInput)
        {
            moveInput = input.Get<Vector2>();
            if (moveInput != Vector2.zero)
            {
                targetRotation = right * moveInput.x + moveInput.y * forward;
            }
        }
    }
    void OnPunch()
    {
        if (takeInput)
        {
            playerAnim.SetTrigger("Punch");
            recoil();//only to check recoil
        }
    }
    void OnSlash()
    {
        if (takeInput)
        {
            playerAnim.SetTrigger("Slash");
        }
    }
    void OnDash()
    {
        if (takeInput)
        {
            playerAnim.SetTrigger("Dash");
        }
    }
    void OnJump()
    {
        if (cc.isGrounded && takeInput)
        {
            jump = true;
        }
    }
    void OnBuff1()
    {
        if (takeInput)
        {
            buffManager.ActivateStoredBuff(0);
            updateStats();
        }
    }
    void OnBuff2()
    {
        if (takeInput)
        {
            buffManager.ActivateStoredBuff(1);
            updateStats();
        }
    }
    void OnBuff3()
    {
        if (takeInput)
        {
            buffManager.ActivateStoredBuff(2);
            updateStats();
        }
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
        _speed = normalSpeed * buffManager.GetPercentMultiplier(StatType.Speed) + buffManager.GetFlatBonus(StatType.Speed);
        float finalHealth = HealthScript.normalHealth * buffManager.GetPercentMultiplier(StatType.Health) + buffManager.GetFlatBonus(StatType.Health);
        //print("Health set to" + finalHealth);
        healthScript.SetMaxHealth(finalHealth);
        playerUIScript.updateUI(buffManager.GetStoredTemporaryBuffs(), _speed);
    }
    public void UpdateUI()
    {
        playerUIScript.updateUI(buffManager.GetStoredTemporaryBuffs(), _speed);
    }
    public void SetInputActive(bool toStatus)
    {
        if (toStatus == takeInput)
        {
            Debug.Log("Invalid final state" + toStatus);
        }
        else
        {
            takeInput = toStatus;
        }

    }
}
