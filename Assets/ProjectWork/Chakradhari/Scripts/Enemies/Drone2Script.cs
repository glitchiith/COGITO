using System.Collections;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]

[RequireComponent(typeof(LineRenderer))]
public class Drone2Script : MonoBehaviour, IEnemyHealth
{
    public int deathPoints = 10;
    public float attackPenaltyRate = 1;
    NavMeshAgent agent;
    //public Transform player;
    public Transform drone;
    float timer = 0f;
    public float lockDelay = 0.5f;
    public float lockTime = 2f;
    public float dirUpdateTime = 2f;
    bool isLock = false;
    //Rotation Settings
    public float rotateSpeed = 60f;
    public float damageSpeed;
    LineRenderer lr;
    public float fallForwardVelocity;
    public AnimationCurve fallY;
    public float deathFallTime = 2f;
    Coroutine LockCoroutine;
    AudioSource laserAudio;
    public LaserParticleScript laserParticleScript;
    void Start()
    {
        lr = GetComponent<LineRenderer>();
        lr.enabled = false;
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        if (isLock) return;
        timer += Time.deltaTime;
        if (Vector3.Distance(PlayerScript.GetPosition() + Vector3.up * 2, transform.position) < agent.stoppingDistance)
        {
            isLock = true;
            agent.SetDestination(transform.position);
            LockCoroutine = StartCoroutine(StartLock());
        }
        else if (timer > dirUpdateTime)
        {
            timer = 0f;
            drone.transform.LookAt(drone.transform.position + transform.forward);
            agent.SetDestination(PlayerScript.GetPosition());
            //Debug.Log("Going to player because " + Vector3.Distance(player.position + Vector3.up * 2, transform.position) + ">" + agent.stoppingDistance);
        }
    }
    IEnumerator StartLock()
    {
        isLock = true;
        Quaternion targetRotation = drone.transform.rotation;
        Vector3 playerPosition = PlayerScript.GetPosition();
        float dist = Vector3.Distance(playerPosition + Vector3.up * 2, transform.position);

        if (dist < agent.stoppingDistance)
        {
            if (dist > 2f)
            {
                //drone.transform.LookAt(player.position + 2 * Vector3.up);
                targetRotation = Quaternion.LookRotation(playerPosition + Vector3.up * 2 - drone.transform.position);
            }
            else
            {
                isLock = false;
                yield break;
            }
        }
        float timer = 0f;
        while (timer < lockDelay)
        {
            timer += Time.deltaTime;
            drone.transform.rotation = Quaternion.RotateTowards(drone.transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            yield return null;
        }
        timer = 0;
        lr.enabled = true;
        laserAudio = AudioManager.instance?.PlaySFXLoop("Lasers", drone);
        laserParticleScript.StartAfterDelay(0);
        lr.SetPosition(0, drone.position);
        while (timer < lockTime)
        {
            timer += Time.deltaTime;
            if (Physics.Raycast(
                origin: drone.position,
                direction: drone.forward,
                maxDistance: 200f,
                hitInfo: out RaycastHit hitdata
            ))
            {
                lr.SetPosition(1, hitdata.point);
                laserParticleScript.SetPosition(hitdata.point);
                if (hitdata.collider.TryGetComponent(out HealthScript hs))
                {
                    hs.TakeDamage(Time.deltaTime * damageSpeed, false, 0, this, true);
                }
            }
            yield return null;
        }
        //      Debug.Log("Shoot");
        laserParticleScript.StopParticles();
        AudioManager.instance?.StopSFXLoop(laserAudio);
        laserAudio = null;
        lr.enabled = false;
        isLock = false;
        yield break;
    }

    public void Die()
    {
        if (LockCoroutine != null)
        {
            StopCoroutine(LockCoroutine);
        }
        AudioManager.instance?.StopSFXLoop(laserAudio);
        laserAudio = null;
        lr.enabled = false;
        isLock = true;
        StartCoroutine(DieCoroutine());
    }
    IEnumerator DieCoroutine()
    {
        float timer = 0f;
        float y = drone.transform.position.y;
        while (timer < deathFallTime)
        {
            timer += Time.deltaTime;
            drone.transform.position = new Vector3(
                drone.transform.position.x,
                y * fallY.Evaluate(timer / deathFallTime),
                drone.transform.position.z
            ) + fallForwardVelocity * Time.deltaTime * drone.transform.forward;
            yield return null;
        }
        Destroy(gameObject);
    }
}
