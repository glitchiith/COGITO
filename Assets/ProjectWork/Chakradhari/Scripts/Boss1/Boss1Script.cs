using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(CharacterController))]
public class Boss1Script : MonoBehaviour, IEnemyHealth
{
    public int deathPoints = 50;
    public float speed;
    public float accelerationDueToGravity = -9.8f;
    //public NavMeshAgent agent;
    public Transform player;
    public float maxDistanceBeforeStart;
    public float distanceToStop = 5f;
    public float stoppingDistance = 20f;
    public Vector3 velocity;
    Vector3 lookDirection;
    public CharacterController cc;
    public float maxSpeed = 20f;
    public float maxIdleTime = 3f;
    public float rotateSpeed = 10f;

    //States of player
    public BaseBoss1State currentState;
    public BaseBoss1State idleState = new Boss1Idle();
    public BaseBoss1State chasingState = new Boss1Chasing();
    public BaseBoss1State laserState = new Boss1Laser();
    public BaseBoss1State rollingState = new Boss1Rolling();
    public BaseBoss1State slamState = new Boss1Slam();
    public BaseBoss1State deathState = new Boss1Death();
    public GameObject BossUI;
    //Chasing State
    [Header("Chasing State")]
    private NavMeshPath path;
    public float dirUpdateDelay = 0.5f;
    public float maxChaseTime = 10f;
    public float minChaseTime = 2f;
    // LaserState
    [Header("Laser Settings")]
    public float maxLaserAttackDelay = 1f;
    public float minLaserDistance = 4f;
    public Transform laserStartLocation;
    public Vector3 laserEndLocation;
    public float laserLifetime = 2f;
    public GameObject laserGunJoint;
    public float laserRotateSpeed = 10f;
    public float laserDamageSpeed = 10;
    public LineRenderer lr;
    public LayerMask noLaserEffect;
    public LaserParticleScript laserParticleScript;
    // Rolling state
    [Header("Rolling State")]
    public GameObject rotateRig;
    public GameObject rotatePivote;
    public float rollSpeed = 50f;
    public float rollSpinFactor = 1f;
    public Animator bodyAnim;
    public float rollTime;
    public int rollReflectLayer;
    public ParticleSystem boss1RollParticles;
    public Collider bodyCollider;
    //public float toRollTimer = 0.14f;
    [Header("Slam State")]
    public float minSlamUpwardVelocity = 100;
    public float maxSlamUpwardVelocity = 200;
    public float slamForce = 1000f;
    public float slamRadius = 20f;
    public float upwardsModifier = 2f;
    public float slamEndAnimationTImer = 0.14f;
    public float slamDamageModifier = 1f;
    public int slamPenalty = 5;
    [Header("Death State")]
    public float deathTime = 3f;

    //public float delayToAppearSlam = 2f;
    void Awake()
    {
        laserEndLocation = laserGunJoint.transform.position;
        lr = GetComponent<LineRenderer>();
        cc = GetComponent<CharacterController>();
        lr.enabled = false;
        currentState = chasingState;
        speed = maxSpeed;
        path = new NavMeshPath();
        currentState.EnterState(this);
    }
    // void Start()
    // {

    // }
    public void ShowBossUI(bool value)
    {
        BossUI.SetActive(value);
    }
    public void SetDestination(Vector3 position)
    {
        float y = velocity.y;
        velocity = speed * Vector3.ProjectOnPlane(position - transform.position, Vector3.up).normalized;
        velocity.y = y;
    }
    public void SetPlayerAsDestination()
    {
        bool found = NavMesh.CalculatePath(transform.position, player.position, NavMesh.AllAreas, path);
        if (found)
        {
            float y = velocity.y;
            velocity = speed * Vector3.ProjectOnPlane(path.corners[1] - transform.position, Vector3.up).normalized;
            velocity.y = y;
            Debug.Log("[Boss1Script] Found path to player " + path.corners.Length);
        }
        else
        {
            SetDestination(player.position);
        }
    }
    public void SetVelocity(Vector3 newVelocity)
    {
        float y = velocity.y;
        velocity = newVelocity.normalized * speed;
        velocity.y = y;
        //Debug.Log("Set speed to " + speed);
    }
    public void SetPosition(Vector3 pos)
    {
        cc.Move(pos + (transform.position.y - pos.y) * Vector3.up - transform.position);
    }
    public void AddUpwardImpulse(float vy)
    {
        velocity.y = vy;
    }
    void Update()
    {
        currentState.UpdateState(this);
        MoveBoss();
        //Debug.Log("Speed:" + speed);
    }
    public float DistanceFromPlayer()
    {
        return Vector3.ProjectOnPlane(player.position - transform.position, Vector3.up).magnitude;
    }
    public void MoveBoss()
    {
        lookDirection = velocity - velocity.y * transform.up;
        if (lookDirection.magnitude > 0.02f)
        {
            //Debug.Log("seeing PLayer");
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection, Vector3.up), rotateSpeed * Time.deltaTime);
            //transform.RotateAround(transform.position, Vector3.up,Mathf.Atan2(velocity.x, velocity.z)*Time.deltaTime*rotateSpeed);
        }
        //Debug.Log("Moving Boss");
        if (velocity.y < 0 && cc.isGrounded)
        {
            velocity.y = -0.01f;
        }
        else
        {
            velocity.y += accelerationDueToGravity * Time.deltaTime;
        }
        cc.Move(Time.deltaTime * velocity);

    }
    public void ChangeState(BaseBoss1State nextState = null)
    {
        float distance = Vector3.Distance(player.position, transform.position);
        Debug.Log("[Boss1Script]Changing State");
        if (nextState != null)
        {
            currentState.ExitState(this);
            nextState.EnterState(this);
        }
        else
        {
            currentState.ExitState(this);
            if (currentState.state == Boss1State.Chase)
            {
                if (distance < distanceToStop)
                {
                    laserState.EnterState(this);
                    return;
                }
                float rand = Random.value;
                if (rand < 0f)
                {
                    Debug.Log("[Boss1Script]Choosing slam");
                    slamState.EnterState(this);
                }
                else if (rand < 1.1f)
                {
                    Debug.Log("[Boss1Script]Choosing Laser");
                    laserState.EnterState(this);
                }
                else
                {
                    Debug.Log("[Boss1Script]Choosing Roll");
                    rollingState.EnterState(this);
                }
            }
            else
            {
                chasingState.EnterState(this);
            }
        }
    }
    // public void StopLaser()
    // {
    //     //Debug.Log("Looking forward");
    //     ChangeState(chasingState);
    // }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (currentState is IBoss1Trigger bt)
        {
            bt.OnBossCollide(hit, this);
        }
    }
    // void OnTriggerEnter(Collider other)
    // {
    //     if (currentState is IBoss1Trigger bt)
    //     {
    //         bt.OnBossTriggerEnter(other, this);
    //     }
    // }
    public void Die()
    {
        ScoreManager.Instance.AddScore(deathPoints);
        ChangeState(deathState);
        Debug.Log("Killing the boss1");
        Invoke(nameof(removeGameObject), deathTime);
        LevelLoader.instance.LoadLevel(2);
    }
    void removeGameObject()
    {
        Destroy(gameObject);
    }

}
