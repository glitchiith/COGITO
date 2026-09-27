using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DroneScript : MonoBehaviour, IEnemyHealth
{
    public int deathPoints = 10;
    NavMeshAgent agent;
    //public Transform player;
    public Transform drone;
    public GameObject bullets;
    float timer = 0f;
    public float lockTime = 2f;
    public float dirUpdateTime = 2f;
    bool isLock = false;
    //Rotation Settings
    Quaternion targetRotation;
    public float rotateSpeed = 60f;
    [Header("Death")]
    public float fallForwardVelocity;
    public AnimationCurve fallY;
    public float deathFallTime = 2f;
    Coroutine LockCoroutine;
    void Start()
    {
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
        float timer = 0f;
        float dist;
        Vector3 playerPosition;
        while (timer < lockTime)
        {
            playerPosition = PlayerScript.GetPosition();
            dist = Vector3.Distance(playerPosition+ Vector3.up * 2, transform.position);
            if (dist < agent.stoppingDistance)
            {
                timer += Time.deltaTime;
                if (dist > 2f)
                {
                    //drone.transform.LookAt(player.position + 2 * Vector3.up);
                    targetRotation = Quaternion.LookRotation(playerPosition - drone.transform.position);
                }
                else
                {
                    //drone.transform.LookAt(drone.transform.position + transform.forward);
                    //break;
                    targetRotation = Quaternion.LookRotation(transform.forward);
                }
                drone.transform.rotation = Quaternion.RotateTowards(drone.transform.rotation, targetRotation, rotateSpeed*Time.deltaTime);
                yield return null;
            }
            else
            {
                break;
            }
        }
        Debug.Log("Shoot");
        AudioManager.instance?.PlaySFXAtPosition("Drone Shoot", drone.transform.position);
        GameObject shot = Instantiate(bullets, drone.transform.position, Quaternion.LookRotation(PlayerScript.GetPosition() - drone.transform.position));
        foreach (BulletScript bullet in shot.GetComponentsInChildren<BulletScript>())
            bullet.SetDamage(8f);
        // if (dist > 2f)
        // {
        //     drone.transform.LookAt(player.position + 2 * Vector3.up);
        // }
        // else
        // {
        //     drone.transform.LookAt(drone.transform.position + transform.forward);
        //     //break;
        // }
        this.timer = 0f;
        isLock = false;
        yield break;
    }
    public void Die()
    {
        if (LockCoroutine != null)
        {
            StopCoroutine(LockCoroutine);
        }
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
