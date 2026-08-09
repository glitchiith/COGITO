using UnityEngine;
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(CharacterController))]
public class Boss1Script : MonoBehaviour
{
    public float speed;
    public float accelerationDueToGravity = -9.8f;
    //public NavMeshAgent agent;
    public Transform player;
    public float maxDistanceBeforeStart;
    public float stoppingDistance = 20f;
    public Vector3 velocity;
    Vector3 lookDirection;
    public CharacterController cc;
    public float maxSpeed = 20f;
    public float maxIdleTime = 3f;
    public float rotateSpeed = 10f;
    public float maxChaseTime = 10f;

    //States of player
    public BaseBoss1State currentState;
    public BaseBoss1State idleState = new Boss1Idle();
    public BaseBoss1State chasingState = new Boss1Chasing();
    public BaseBoss1State laserState = new Boss1Laser();
    public BaseBoss1State rollingState = new Boss1Rolling();
    public BaseBoss1State slamState = new Boss1Slam();
    // LaserState
    [Header("Laser Settings")]
    public float maxLaserAttackDelay = 5f;
    public float laserLifetime = 2f;
    public GameObject laserGunJoint;
    public float laserRotateSpeed = 10f;
    public float laserDamage = 10;
    public LineRenderer lr;
    public LayerMask noLaserEffect;
    // Rolling state
    [Header("Rolling State")]
    public float rollSpeed = 50f;
    public Animator bodyAnim;
    public float rollTime;
    public int rollReflectLayer;
    [Header("Slam State")]
    public float minSlamUpwardVelocity = 100;
    public float maxSlamUpwardVelocity = 200;
    //public float delayToAppearSlam = 2f;
    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        cc = GetComponent<CharacterController>();
        lr.enabled = false;
        currentState = chasingState;
        currentState.EnterState(this);
        speed = maxSpeed;
    }
    public void SetDestination(Vector3 position)
    {
        float y = velocity.y;
        velocity = speed * Vector3.ProjectOnPlane(position - transform.position, Vector3.up).normalized;
        velocity.y = y;
    }
    public void SetVelocity(Vector3 newVelocity)
    {
        float y = velocity.y;
        velocity = newVelocity.normalized * speed;
        velocity.y = y;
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
        Debug.Log("[Boss1Script]Changin State");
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
                float rand = Random.value;
                if (rand < 0.3f)
                {
                    Debug.Log("[Boss1Script]Choosing slam");
                    slamState.EnterState(this);
                }
                else if(rand  < 0.7f)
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
            else if (currentState.state == Boss1State.Slam)
            {
                if (Random.value > 0.5f)
                {
                    Debug.Log("Choosing Laser");
                    laserState.EnterState(this);
                }
                else
                {
                    
                    rollingState.EnterState(this);
                }
            }
            else
            {
                chasingState.EnterState(this);
            }
        }
    }
    public bool ShootLaser()
    {
        if (Physics.Raycast(
                origin: laserGunJoint.transform.position + 2 * laserGunJoint.transform.forward,
                direction: laserGunJoint.transform.forward,
                hitInfo: out RaycastHit ray,
                maxDistance: 1000f,
                layerMask: ~noLaserEffect
               )
               )
        {
            lr.enabled = true;
            lr.SetPosition(0, laserGunJoint.transform.position);
            lr.SetPosition(1, ray.point);

            if (ray.collider.TryGetComponent(out HealthScript hs))
            {
                hs.TakeDamage(laserDamage);
            }
            //Invoke(nameof(StopLaser), laserLifetime);
            return true;
        }
        return false;
    }
    public void StopLaser()
    {
        //Debug.Log("Looking forward");
        ChangeState(chasingState);
    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (currentState is IBoss1Trigger bt)
        {
            bt.OnBossCollide(hit, this);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (currentState is IBoss1Trigger bt)
        {
            bt.OnBossTriggerEnter(other, this);
        }
    }
}
