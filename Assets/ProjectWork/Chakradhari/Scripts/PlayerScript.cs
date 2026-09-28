
//using System.Numerics;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(HealthScript))]
[RequireComponent(typeof(BuffManager))]

[RequireComponent(typeof(HotbarManager))]
[RequireComponent(typeof(ResourceManager))]
[RequireComponent(typeof(ParticleSystem))]
public class PlayerScript : MonoBehaviour
{
    public static PlayerScript ps;
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    public CameraScript cameraScript;
    public Vector3 offset0;
    public BasePlayerState currentState;
    public BasePlayerState normalState = new NormalState();
    public BasePlayerState stallState = new StallState();
    public float stallTime = 1f;
    public BasePlayerState punchState = new PunchState();
    public BasePlayerState dogeState = new DogeState();
    public BasePlayerState deathState = new DeathState();

    //Player Control variables -----------------------
    // current velocity of the player
    public Vector3 velocity;
    public Vector3 forwardDir;
    public Vector3 rightDir;
    public float maxTurnSpeed = 60f;
    //public Vector3 forward = Vector3.forward;
    public CharacterController cc;
    //max spped of the player
    public float normalSpeed = 20f;
    public float currentSpeed;
    public float _speed;
    public LayerMask groundLayer;
    //public float maxSpeed;
    // input provided by the player
    //bool isActive = true;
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
    private PlayerStats playerStats;
    private float temporaryHealthPenaltyPercent;
    public HotbarManager hotbarManager;
    public Buff testBuff;
    //Health
    public HealthScript healthScript;
    //UI -----------
    //public PlayerUIScript playerUIScript;
    public UIController uIController;
    public float inputVal = 0;
    // Resources
    public ResourceManager resourceManager;
    // Punch Settings
    [Header("Punch Settings")]
    public float normalPunchDamage = 10f;
    public float punchDamage = 10f;
    //public float punchStallTime = 2f;
    public PlayerAttack normalPunch;
    public PlayerAttack[] otherAttacks;
    //public float maxPunchDelay = 1f;
    //Attack Settings
    [Header("Attack Settings")]
    public float forwardOffset = 2f;
    public float upwardOffset = 1f;
    public float size = 2f;
    ParticleSystem shockSystem;
    [SerializeField] private ThrowableController throwableController;

    [Header("Doge Settings")]
    public float dogeTime;
    public float dogeSpeed = 20;
    public bool canDoge = true;
    public float minDogeInterval = 2f;
    [Header("death Settings")]
    public float deathDelay = 2f;
    public static bool halted = false;
    private bool isDead;
    public bool IsDead => isDead;
    void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position + transform.forward * forwardOffset + transform.up * upwardOffset, size);
    }
    void Awake()
    {
        if (ps == null)
        {
            ps = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        offset0 = new Vector3(-15.47f, 21.75f, -15.47f);
        cameraScript.SetupOffsets(offset0);
        resourceManager = GetComponent<ResourceManager>();
        shockSystem = GetComponent<ParticleSystem>();
        forwardDir = transform.forward;
        rightDir = transform.right;
        cc = GetComponent<CharacterController>();
        buffManager = GetComponent<BuffManager>();
        playerStats = GetComponent<PlayerStats>();
        hotbarManager = GetComponent<HotbarManager>();
        if (uIController == null)
            uIController = UIController.getInstance();

        buffManager.OnActiveTemporaryBuffsChanged += updateStats;
        buffManager.OnPermanentBuffsChanged += updateStats;
        healthScript = GetComponent<HealthScript>();
        if (uIController != null)
            uIController.BindPlayer(this);
        _speed = 0;
        currentSpeed = normalSpeed;
        jumpSpeed = Mathf.Sqrt(-2 * Physics.gravity.y * jumpHeight);
        UpdateUI();
        currentState = normalState;
        healthScript.enabled = true;
        cameraScript.enabled = true;
    }
    public void AssignNewReferences(RespawnScript rs)
    {
        cameraScript = rs.cameraScript;
        cc.enabled = false;
        if (rs.uIController != null)
            uIController = rs.uIController;
        if (rs.HealthBar != null)
            healthScript.healthBar = rs.HealthBar;
        if (rs.HealthBarBackground != null)
            healthScript.healthBarBackground = rs.HealthBarBackground;
        if (uIController != null)
            uIController.BindPlayer(this);
        transform.position = rs.transform.position;
        cc.enabled = true;
        Debug.Log("Set positoin to " + rs.transform.position);
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (buffManager != null)
        {
            buffManager.OnActiveTemporaryBuffsChanged -= updateStats;
            buffManager.OnPermanentBuffsChanged -= updateStats;
        }
        if (ps == this)
            ps = null;

        if (buffManager != null)
        {
            buffManager.OnActiveTemporaryBuffsChanged -= updateStats;
        }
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
            SetSpeed(currentSpeed * moveInput.magnitude);
        }
        else if (ps == PlayerState.punch)
        {
            punchState.EnterState(this);
        }
        else if (ps == PlayerState.doge)
        {
            dogeState.EnterState(this);
        }
        else if (ps == PlayerState.death)
        {
            deathState.EnterState(this);
        }
    }
    public void StallNow(float stallTime)
    {
        this.stallTime = stallTime;
        currentState.ExitState(this);
        stallState.EnterState(this);
    }
    public void ElectricShock(float stallTime)
    {
        shockSystem.Play();
        Invoke(nameof(stopShock), stallTime);
        //Should apply a electric shock effect here 
        this.stallTime = stallTime;
        currentState.ExitState(this);
        stallState.EnterState(this);
    }
    void stopShock()
    {
        shockSystem.Stop();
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
        punchDamage = playerStats.GetCurrentStat(StatType.Strength);
        currentSpeed = playerStats.GetCurrentStat(StatType.Speed);
        if (currentState != null && currentState.state == PlayerState.NormalMoving)
            SetSpeed(currentSpeed * moveInput.magnitude);

        float currentHealthPenaltyPercent = 0f;
        foreach (ActiveBuff activeBuff in buffManager.GetTemporaryBuffs())
        {
            foreach (StatModifier modifier in activeBuff.Buff.Modifiers)
            {
                if (modifier.Stat == StatType.Health
                    && modifier.ModifierType == ModifierType.Percent
                    && modifier.Value < 0f)
                    currentHealthPenaltyPercent += modifier.Value;
            }
        }
        bool scaleHealth = !Mathf.Approximately(currentHealthPenaltyPercent, temporaryHealthPenaltyPercent);
        temporaryHealthPenaltyPercent = currentHealthPenaltyPercent;

        float finalHealth = playerStats.GetCurrentStat(StatType.Health);
        //print("Health set to" + finalHealth);
        healthScript.SetMaxHealth(finalHealth, scaleHealth);
        healthScript.UpdateDefence(playerStats.GetCurrentStat(StatType.Defense));
        UpdateUI();
    }
    public void addScrap(int value)
    {
        Debug.Log("A scrap should be added of value" + value);
        resourceManager.GainScrap(value);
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

    public void PlayFootstep()
    {
        AudioManager.instance.PlaySFXAtPosition(
            "Robot Walk",
            transform.position
        );
    }
    public void SetControlsEnabled(bool enabled)
    {
        if (!enabled)
        {
            moveInput = Vector2.zero;
            velocity = Vector3.zero;
            jump = false;
            SetSpeed(0f);
        }

        PlayerInput input = GetComponent<PlayerInput>();
        if (input != null)
            input.enabled = enabled;
    }
    public void GameOver()
    {
        if (isDead)
            return;

        isDead = true;
        SetControlsEnabled(false);
        if (uIController != null)
        {
            uIController.enabled = false;
            var raycaster = uIController.GetComponent<UnityEngine.UI.GraphicRaycaster>();
            if (raycaster != null)
                raycaster.enabled = false;
        }
        ScoreManager.Instance?.FinishRun(false, this);
        ChangeState(PlayerState.death);
        healthScript.enabled = false;
        cameraScript.enabled = false;
        Invoke(nameof(ShowGameOverUI), deathDelay);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "ScoreSubmit" || scene.name == "MainMenu1")
            Destroy(gameObject);
    }
    void ShowGameOverUI()
    {
        if (uIController == null)
            uIController = UIController.getInstance();
        if (uIController != null)
            uIController.GameOver();
        if (cameraScript != null)
            cameraScript.isGameOver = true;
    }
    // Static methods for enemies
    public static Vector3 GetPosition()
    {
        if (ps != null)
        {
            return ps.transform.position;
        }
        else
        {
            return Vector3.zero;
        }
    }
    public static void haltPlayer()
    {
        if (ps != null)
        {
            ps.SetControlsEnabled(false);
            ps.healthScript.enabled = false;
            ps.cameraScript.enabled = false;
        }
    }
    // All player inputs from input system
    void OnMove(InputValue input)
    {
        moveInput = input.Get<Vector2>();
        SetSpeed(currentSpeed * moveInput.magnitude);
    }
    void OnPunch()
    {
        if (currentState.state == PlayerState.NormalMoving)
        {
            ChangeState(PlayerState.punch);
        }
    }
    void OnSlash()
    {
        //playerAnim.SetTrigger("Slash");
    }
    void OnDash()
    {


        //playerAnim.SetTrigger("Dash");
    }
    void OnJump()
    {
        if (cc.isGrounded)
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
    void OnMouseMove(InputValue inputValue)
    {
        Vector2 dir = inputValue.Get<Vector2>();
        //Debug.Log(dir+ "("+ Screen.width +","+ Screen.height +")");
        Ray ray = Camera.main.ScreenPointToRay(dir);
        //Debug.Log("CameHere");
        if (Physics.Raycast(
            ray: ray,
            maxDistance: 200f,
            hitInfo: out RaycastHit hitdata,
            layerMask: groundLayer
        ))
        {
            //Debug.Log("Set dir");
            dir = new Vector2(hitdata.point.x, hitdata.point.z);
        }
        else
        {
            return;
        }
        Vector3 newForwardDir = new(dir.x - transform.position.x, 0, dir.y - transform.position.z);
        if (newForwardDir.magnitude > 3f)
        {
            forwardDir = newForwardDir.normalized;
            rightDir = Vector3.Cross(Vector3.up, forwardDir);
        }
    }
    void OnThrowInput(InputValue input)
    {
        Debug.Log(
            $"[Player] ThrowInput: pressed={input.isPressed}, state={currentState.state}"
        );

        if (currentState.state != PlayerState.NormalMoving)
        {
            Debug.Log("[Player] Cannot throw - not in NormalMoving state.");
            return;
        }

        if (input.isPressed)
        {
            Debug.Log("[Player] Start aiming");
            throwableController.StartAiming();
        }
        else
        {
            Debug.Log("[Player] Release throw");
            throwableController.ReleaseThrow();
        }
    }
    void OnDoge()
    {
        if (canDoge)
        {
            ChangeState(dogeState.state);
            canDoge = false;
            Invoke(nameof(ReEnableDoge), minDogeInterval);
        }
    }
    void ReEnableDoge()
    {
        canDoge = true;
    }
    //--------------------------------------

}

