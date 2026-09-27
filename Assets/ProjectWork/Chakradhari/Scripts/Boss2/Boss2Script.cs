using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(ParticleSystem))]
public class Boss2Script : MonoBehaviour, IEnemyHealth
{
    float speed;
    public float accelerationDueToGravity = -9.8f;
    public Transform player;
    public float maxDistanceBeforeStart;
    public float stoppingDistance = 20f;
    public Vector3 velocity;
    Vector3 lookDirection;
    public CharacterController cc;
    public float maxSpeed = 20f;
    public float maxIdleTime = 3f;
    public float rotateSpeed = 10f;

    //States of player
    public BaseBoss2State currentState;
    public BaseBoss2State chasingState = new Boss2Chasing();
    public BaseBoss2State idleState = new Boss2Idle();
    public BaseBoss2State spinState = new Boss2Spin();
    public BaseBoss2State dashState = new Boss2Dash();
    public BaseBoss2State teleportState = new Boss2Teleport();
    public BaseBoss2State stillState = new Boss2Still();
    public BaseBoss2State deathState = new Boss2Death();
    public BaseBoss2State damagedState = new Boss2Damaged();
    public Animator anim;
    public GameObject BossUI;
    private NavMeshPath path;
    [Header("Chasing State")]
    public float dirUpdateDelay;
    //Chasing State
    public float maxChaseTime = 10f;
    public float minChaseTime = 2f;
    [Header("Spin state")]
    public float spinSpeed = 20f;
    public float maxSpinTime = 5f;
    public float spinUpdateTime = 1f;
    public float falterPower = 0.5f;
    public float minFalterInterval = 1f;
    public float falterIntervalDelta = 1f;
    [Header("Dash State")]
    //public float dashSpeed = 20f;
    public float dashSpeed = 20f;
    public float dashTimer = 2f;
    public AnimationCurve dashSpeedCurve;
    public ParticleSystem leftHandParticles;
    public ParticleSystem rightHandParticles;
    [Header("Teleport State")]
    public BlinkNodeScript[] blinkNodes;
    public LineRenderer lr;
    public float blinkTime = 0f;
    public List<int> order;
    public float moveTime = 3f;
    int currentNode = 0;
    public float stepSize = 1f;
    public int maxSteps = 40;
    Coroutine laserCoroutine;
    public float minTeleportDistance = 5f;
    [Header("Death State")]
    public float deathTime = 3f;
    public int deathPoints = 70;
    public float maxTileSpawnRadius = 104f;
    public int nextScene = 2;
     public GameObject door;
    public BoxCollider doorCollider;
    [Header("Damaged State")]
    public float damagedTime = 5f;
    public float activeTime = 10f;
    bool shouldDamageLater = false;
    public ParticleSystem ps;
    // bool isTeleporting = false;
    void Awake()
    {
        //Time.timeScale = 0.5f;
        ps = GetComponent<ParticleSystem>();
        cc = GetComponent<CharacterController>();
        lr = GetComponent<LineRenderer>();
        lr.enabled = false;
        currentState = stillState;
        speed = maxSpeed;
        path = new NavMeshPath();
        currentState.EnterState(this);
        SetUpTeleportBlink();
    }
    void Start()
    {
        ScoreManager.Instance?.BeginEncounter();
        GoInactiveAfter(activeTime);
    }
    public void GoInactiveAfter(float time)
    {
        Invoke(nameof(GoInactive), activeTime);
    }
    void GoInactive()
    {
        if (currentState.state != Boss2State.Chasing)
        {
            shouldDamageLater = true;
            return;
        }
        Debug.Log("Making inactive");
        ChangeState(damagedState);
    }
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
            // Debug.Log("[Boss1Script] Found path to player " + path.corners.Length);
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
    public void SetSpeed(float speed)
    {
        this.speed = speed;
        velocity = velocity.normalized * speed;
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
        //MoveBoss();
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
    public void MoveBossNoRotate()
    {
        // lookDirection = velocity - velocity.y * transform.up;
        // if (lookDirection.magnitude > 0.02f)
        // {
        //     //Debug.Log("seeing PLayer");
        //     transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection, Vector3.up), rotateSpeed * Time.deltaTime);
        //     //transform.RotateAround(transform.position, Vector3.up,Mathf.Atan2(velocity.x, velocity.z)*Time.deltaTime*rotateSpeed);
        // }
        // //Debug.Log("Moving Boss");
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
    public void ChangeState(BaseBoss2State nextState = null)
    {
        currentState.ExitState(this);
        if (shouldDamageLater && currentState.state == Boss2State.Chasing)
        {
            damagedState.EnterState(this);
            shouldDamageLater = false;
            return;
        }
        if (nextState == null)
        {
            float rand = Random.value;
            if (rand < 0.3f)
            {
                spinState.EnterState(this);
            }
            else if (rand < 0.7f)
            {
                dashState.EnterState(this);
            }
            else
            {
                Debug.Log("Entering teleportState");
                SetUpTeleportBlink();
                stillState.EnterState(this);
            }
        }
        else
        {
            if (nextState.state == Boss2State.Teleport)
            {
                Debug.Log("Entering teleportState");
                SetUpTeleportBlink();
                stillState.EnterState(this);
            }
            else
            {
                Debug.Log("Entering " + nextState.state);
                nextState.EnterState(this);
            }
        }
    }
    public void Die()
    {
        StopCoroutine(laserCoroutine);
        ChangeState(deathState);
        door.SetActive(true);
        doorCollider.isTrigger = true;
    }
    void SetUpTeleportBlink()
    {
        if (blinkNodes.Length == 0)
        {
            Debug.Log("No Nodes found");
            ChangeState(chasingState);
            return;
        }
        currentNode = 0;
        order.Clear();
        for (int i = 0; i < blinkNodes.Length; i++)
        {
            order.Add(i);
            //Debug.Log("Added " + i + " it is now " + order[i]);
        }
        //Debug.Log(order);
        for (int i = blinkNodes.Length - 1; i >= 0; i--)
        {
            int rand = (int)Mathf.Floor(Random.value * i);
            //Debug.Log("Index was" + rand);
            (order[i], order[rand]) = (order[rand], order[i]);
        }
        //Debug.Log(order);
        // foreach (int i in order)
        // {
        //     Debug.Log(i);
        // }
        Debug.Log("[Tele] completed setup");
        lr.enabled = true;
        lr.positionCount = 0;
        laserCoroutine = StartCoroutine(RunBlink());
    }
    IEnumerator RunBlink()
    {
        float timer = 0f;
        Vector3 prevPosition = PlayerScript.GetPosition();
        Vector3 currPosition;
        while (true)
        {
            timer += Time.deltaTime;
            if (timer > blinkTime)
            {
                //Debug.Log("timer "+ timer + " blinkTime " + blinkTime);
                timer = 0f;
                if (currentNode == blinkNodes.Length)
                {
                    Debug.Log("[Tele] entering Teleport");
                    currentState.ExitState(this);
                    teleportState.EnterState(this);
                    yield break;
                }

                currPosition = PlayerScript.GetPosition() + stepSize * new Vector3(Mathf.Floor(maxSteps * Random.value), 0, Mathf.Floor(maxSteps * Random.value));

                int count = 0;
                while (currPosition.magnitude > maxTileSpawnRadius)//&& count < 10)
                {
                    count++;
                    currPosition = PlayerScript.GetPosition() + stepSize * new Vector3(Mathf.Floor(maxSteps * Random.value), 0, Mathf.Floor(maxSteps * Random.value));
                }
                if (Vector3.Distance(currPosition, prevPosition) < minTeleportDistance)
                {
                    currPosition = Random.value * maxTileSpawnRadius * new Vector3(Random.value, 0, Random.value).normalized;
                }
                //Debug.Log("Position Node:" + currPosition + currPosition.magnitude);
                blinkNodes[order[currentNode]].transform.position = currPosition;
                prevPosition = currPosition;
                lr.positionCount += 1;
                lr.SetPosition(currentNode, blinkNodes[order[currentNode]].GetPos());
                blinkNodes[order[currentNode]].gameObject.SetActive(true);
                blinkNodes[order[currentNode]].SetNext(blinkTime);
                currentNode++;
                yield return null;
            }
            yield return null;
        }
    }
    public void FalterVelocity(float distanceMultiplier = 1)
    {
        Vector2 delta = falterPower * distanceMultiplier * Random.insideUnitCircle;
        velocity += new Vector3(delta.x, 0, delta.y);
        //SetDestination(transform.position + new Vector3(delta.x, 0, delta.y));
        //Debug.Log("[Falter]" + delta);
    }
}
