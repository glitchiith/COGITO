using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(HealthScript))]
[RequireComponent(typeof(BuffManager))]
public class PlayerScript : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    public BasePlayerState currentState;
    public BasePlayerState normalState = new NormalState();
    //Player Control variables -----------------------
    // current velocity of the player
    public Vector3 velocity;
    public float turnSpeed = 6f;
    //public Vector3 forward = Vector3.forward;
    //Vector3 right;
    public CharacterController cc;
    //max spped of the player
    public float normalSpeed = 10f;
    public float currentSpeed;
    public float _speed;
    //public float maxSpeed;
    // input provided by the player
    bool isActive = true;
    public Vector2 moveInput;
    public float jumpHeight = 1f;
    //rotation varibales
    public Quaternion targetRotation;
    public float maxRotationSpeed;
    //Jump variables ------------------ 
    public float jumpSpeed;
    public bool jump = false;
    //recoil ? -> to be made
    public float recoilShift = 0.3f;
    public Animator playerAnim;
    //Buff --------------
    public BuffManager buffManager;
    public Buff testBuff;
    //Health
    HealthScript healthScript;
    //UI -----------
    //public PlayerUIScript playerUIScript;
    public UIController uIController;
    public float inputVal= 0;
    // Resources
    public ResourceManager resourceManager;
    void Start()
    {
        if(Time.timeScale < 0.5)
        {
            Time.timeScale = 1;
        }
        cc = GetComponent<CharacterController>();
        buffManager = GetComponent<BuffManager>();
        healthScript = GetComponent<HealthScript>();
        _speed = 0;
        currentSpeed = normalSpeed;
        jumpSpeed = Mathf.Sqrt(-2 * Physics.gravity.y * jumpHeight);
        UpdateUI();
        currentState = normalState;
    }
    void SetSpeed(float speed)
    {
        _speed = speed;
        playerAnim.SetFloat(SpeedHash, _speed / normalSpeed);
        //Debug.Log("Speed ratio: " + _speed / normalSpeed);
    }
    void Update()
    {
        //buff check if any expired----------
        bool ifAnyExpired = buffManager.UpdateTemporaryBuffs();
        if (ifAnyExpired)
        {
            updateStats();
        }
        //-----------------------------------
        currentState.UpdateState(this);

    }
    public void recoil()//to be updated
    {
        cc.Move(-recoilShift * transform.forward);
    }
    void updateStats()
    {
        currentSpeed = normalSpeed * buffManager.GetPercentMultiplier(StatType.Speed) + buffManager.GetFlatBonus(StatType.Speed);
        float finalHealth = HealthScript.normalHealth * buffManager.GetPercentMultiplier(StatType.Health) + buffManager.GetFlatBonus(StatType.Health);
        //print("Health set to" + finalHealth);
        healthScript.SetMaxHealth(finalHealth);
        UpdateUI();
    }
    public void UpdateUI()
    {
        Debug.Log("[PlayerScript] UpdateUI()");
        if (uIController != null)
        {
            uIController.UpdateTempBuff(buffManager.GetStoredTemporaryBuffs(),buffManager.GetTemporaryBuffs(), currentSpeed);
        }
    }
    public void SetInputActive(bool toStatus)
    {
        if (toStatus == isActive)
        {
            Debug.Log("Invalid final state" + toStatus);
        }
        else
        {
            isActive = toStatus;
        }
    }
    public void GameOver()
    {
        uIController.GameOver();
    }
    // All player inputs from input system
    void OnMove(InputValue input)
    {
        if (isActive)
        {
            moveInput = input.Get<Vector2>();
            SetSpeed(currentSpeed * moveInput.y);

        }
    }
    void OnPunch()
    {
        if (isActive)
        {
            //playerAnim.SetTrigger("Punch");
            //recoil();//only to check recoil
        }
    }
    void OnSlash()
    {
        if (isActive)
        {
            //playerAnim.SetTrigger("Slash");
        }
    }
    void OnDash()
    {
        if (isActive)
        {
            //playerAnim.SetTrigger("Dash");
        }
    }
    void OnJump()
    {
        if (cc.isGrounded && isActive)
        {
            jump = true;
        }
    }
    void OnBuff1()
    {
        if (isActive)
        {
            buffManager.ActivateStoredBuff(0);
            updateStats();
        }
    }
    void OnBuff2()
    {
        if (isActive)
        {
            buffManager.ActivateStoredBuff(1);
            updateStats();
        }
    }
    void OnBuff3()
    {
        if (isActive)
        {
            buffManager.ActivateStoredBuff(2);
            updateStats();
        }
    }
    void OnScroll(InputValue inputValue)
    {
        float val = inputValue.Get<float>();
        inputVal = val;
        uIController.ChangeHotBar(val);
        Debug.Log(val);
    }
    //--------------------------------------
}
