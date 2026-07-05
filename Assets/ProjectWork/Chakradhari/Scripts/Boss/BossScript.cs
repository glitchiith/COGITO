using UnityEngine;
using UnityEngine.AI;

public class BossScript : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public float minDistance;
    public float maxDistance;
    float distance;
    void Update()
    {
        distance = Vector3.Distance(player.position, transform.position);
        if(minDistance < distance && maxDistance > distance){
        agent.SetDestination(player.position);}
    }
}
