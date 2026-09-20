namespace Nikil.Chakradhari
{
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DroneScript : MonoBehaviour
{
    NavMeshAgent agent;
    public Transform player;
    public Transform drone;
    public GameObject bullets;
    float timer = 0f;
    public float lockTime = 2f;
    public float dirUpdateTime = 2f;
    bool isLock = false;
    //Rotation Settings
    Quaternion targetRotation;
    public float rotateSpeed = 60f;
    #region Nikil Change
    private void Awake()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }
    }
    #endregion

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        if (isLock) return;
        timer += Time.deltaTime;
        if (Vector3.Distance(player.position + Vector3.up * 2, transform.position) < agent.stoppingDistance)
        {
            isLock = true;
            agent.SetDestination(transform.position);
            StartCoroutine(StartLock());
        }
        else if (timer > dirUpdateTime)
        {
            timer = 0f;
            drone.transform.LookAt(drone.transform.position + transform.forward);
            agent.SetDestination(player.position);
            //Debug.Log("Going to player because " + Vector3.Distance(player.position + Vector3.up * 2, transform.position) + ">" + agent.stoppingDistance);
        }
    }
    // IEnumerator RotateDrone(Quaternion target)
    // {
    //     targetRotation = target;
    //     float timer = 0f;
    //     while (timer < rotateTime)
    //     {
    //         timer += Time.deltaTime;
    //         transform.rotation = Quaternion.Lerp(prevRotation, targetRotation, timer / rotateTime);
    //         yield return null;
    //     }
    //     prevRotation = targetRotation;
    //     yield break;
    // }
    IEnumerator StartLock()
    {
        float timer = 0f;
        float dist;
        while (timer < lockTime)
        {
            dist = Vector3.Distance(player.position + Vector3.up * 2, transform.position);
            if (dist < agent.stoppingDistance)
            {
                timer += Time.deltaTime;
                if (dist > 2f)
                {
                    //drone.transform.LookAt(player.position + 2 * Vector3.up);
                    targetRotation = Quaternion.LookRotation(player.position - drone.transform.position);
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
        Instantiate(bullets, drone.transform.position, Quaternion.LookRotation(player.position - drone.transform.position));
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
}
}
