using UnityEngine;
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(CharacterController))]
public class Boss1Script : MonoBehaviour
{
    //public NavMeshAgent agent;
    public Transform player;
    public float maxDistanceBeforeStart;
    public float stoppingDistance = 20f;
    public Vector3 velocity;
    CharacterController cc;
    public float maxSpeed = 20f;

    //States of player
    public BaseBoss1State currentState;
    public BaseBoss1State idleState = new Boss1Idle();
    public BaseBoss1State chasingState = new Boss1Chasing();
    public BaseBoss1State laserState = new Boss1Laser();
    public BaseBoss1State rollingState = new Boss1Rolling();
    // LaserState
    [Header("Laser Settings")]
    public float laserAttackDelay = 5f;
    public float laserLifetime = 2f;
    public GameObject laserGunJoint;
    public float laserRotateSpeed = 10f;
    public float laserDamage = 10;
    LineRenderer lr;
    public LayerMask noLaserEffect;
    // Rolling state
    [Header("Rolling State")]
    public float rollSpeed = 50f;
    public Animator bodyAnim;
    public float rollTime;
    void Awake()
    {
        lr = GetComponent<LineRenderer>();
        cc = GetComponent<CharacterController>();
        lr.enabled = false;
        currentState = idleState;
    }
    public void SetDestination(Vector3 position)
    {
        velocity = maxSpeed * Vector3.ProjectOnPlane(position - transform.position, Vector3.up).normalized;
    }
    public void SetVelocity(Vector3 newVelocity)
    {
        velocity = newVelocity.normalized*maxSpeed;
    }
    void Update()
    {
        currentState.UpdateState(this);
        MoveBoss();
    }
    public float DistanceFromPlayer()
    {
        return Vector3.ProjectOnPlane(player.position- transform.position, Vector3.up).magnitude;
    }
    public void MoveBoss()
    {
        //Debug.Log("Moving Boss");
        cc.Move(Time.deltaTime * velocity);
        if (velocity.magnitude > 0.01)
        {
            //Debug.Log("seeing PLayer");
            transform.rotation = Quaternion.LookRotation(velocity, Vector3.up);
        }
    }
    public void ChangeState(BaseBoss1State nextState)
    {
        currentState.ExitState(this);
        nextState.EnterState(this);
    }
    public bool ShootLaser()
    {
        if (Physics.Raycast(laserGunJoint.transform.position + 2 * laserGunJoint.transform.forward, laserGunJoint.transform.forward, out RaycastHit ray))
        {
            lr.enabled = true;
            //Debug.Log("Lr should be enabled");
            lr.SetPosition(0, laserGunJoint.transform.position);
            lr.SetPosition(1, ray.point);
            if (ray.collider.TryGetComponent(out HealthScript hs))
            {
                hs.TakeDamage(laserDamage);
            }
            Invoke(nameof(StopLaser), laserLifetime);
            return true;
        }
        return false;
    }
    public void StopLaser()
    {
        lr.enabled = false;
        laserGunJoint.transform.rotation.SetLookRotation(transform.forward, transform.up);
        //Debug.Log("Looking forward");
        ChangeState(rollingState);
    }
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (currentState is IBoss1Trigger bt)
        {
            bt.OnBossCollide(hit, this);
        }
    }
}
