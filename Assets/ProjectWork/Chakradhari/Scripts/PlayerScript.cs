using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(HealthScript))]
[RequireComponent(typeof(BuffManager))]
public class PlayerScript : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    public CameraScript cameraScript;
    public BasePlayerState currentState;
    public BasePlayerState normalState = new NormalState();
    public BasePlayerState stallState = new StallState();
    public float stallTime = 1f;
    public BasePlayerState punchState = new PunchState();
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
    public HotbarManager hotbarManager;
    public Buff testBuff;
    //Health
    HealthScript healthScript;
    //UI -----------
    //public PlayerUIScript playerUIScript;
    public UIController uIController;
    public float inputVal = 0;
    // Resources
    public ResourceManager resourceManager;
    // Punch Settings
    [Header("Punch Settings")]
    public float punchDamage = 10f;
    public float punchStallTime = 2f;
    //public float maxPunchDelay = 1f;
    //Attack Settings
    [Header("Attack Settings")]
    public float forwardOffset = 2f;
    public float upwardOffset= 1f;
    public float size = 2f;
    void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position + transform.forward * forwardOffset + transform.up * upwardOffset, size);
    }

    void Start()
    {
        cc = GetComponent<CharacterController>();
        buffManager = GetComponent<BuffManager>();
        hotbarManager = GetComponent<HotbarManager>();

        buffManager.OnActiveTemporaryBuffsChanged += updateStats;
        healthScript = GetComponent<HealthScript>();
        _speed = 0;
        currentSpeed = normalSpeed;
        jumpSpeed = Mathf.Sqrt(-2 * Physics.gravity.y * jumpHeight);
        UpdateUI();
        currentState = normalState;
        //attackCenter = boxCollider.center;
        //boxHalfSize = boxCollider.bounds.extents;
    }

    private void OnDestroy()
    {
        if (buffManager != null)
        {
            buffManager.OnActiveTemporaryBuffsChanged -= updateStats;
        }
    }
    public void applyRecoil(Vector3 vec, float force)
    {

    }
    public void ChangeState(PlayerState ps)
    {
        currentState.ExitState(this);
        if (ps == PlayerState.stall)
        {
            stallState.EnterState(this);
        }
        else if (ps == PlayerState.NormalMoving)
        {
            normalState.EnterState(this);
        }
        else if (ps == PlayerState.punch)
        {
            punchState.EnterState(this);
        }
    }
    public void StallNow(float stallTime)
    {
        this.stallTime = stallTime;
        currentState.ExitState(this);
        stallState.EnterState(this);
    }
    public void SetSpeed(float speed)
    {
        _speed = speed;
        playerAnim.SetFloat(id: SpeedHash, value: _speed / normalSpeed);
        //Debug.Log("Speed ratio: " + _speed / normalSpeed);
    }
    void Update()
    {
        buffManager.UpdateTemporaryBuffs();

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

        // if (uIController != null)
        // {
        //     uIController.UpdateTempBuff(
        //         buffManager.GetStoredTemporaryBuffs(),
        //         buffManager.GetTemporaryBuffs(),
        //         currentSpeed
        //     );
        // }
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
    // void OnTriggerStay(Collider other)
    // {
    //     if (currentState is IPlayerAttack pa)
    //     {
    //         pa.TriggerStay(other, this);
    //     }
    // }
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
            playerAnim.SetTrigger("Punch");
            ChangeState(PlayerState.punch);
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
    void OnCameraViewChange(InputValue inputValue)
    {
        float val = inputValue.Get<float>();
        if (val > 0)
        {
            cameraScript.FlipView(1);
        }
        else if (val < 0)
        {
            cameraScript.FlipView(-1);
        }
    }
    //--------------------------------------
    
}
