using System.Collections;
using UnityEngine;
using UnityEngine.AI;
//using UnityEngine.Rendering;
[RequireComponent(typeof(NavMeshAgent))]

public class CatBotScript : MonoBehaviour, IEnemyHealth
{
    private static readonly int DieHash = Animator.StringToHash("Die");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    public int deathPoints = 10;
    public int attackPenalty = 1;
    public float attackDamage = 10f;
    NavMeshAgent agent;
    float timer = 0f;
    public float attackTimer = 10f;
    public float dirUpdateTime = 2f;
    public Animator anim;
    bool shouldChase = true;
    Coroutine AttackCoroutine; 
    public LayerMask playerLayer;
    [Header("Attack Settings")]
    public float forwardOffset = 2f;
    public float upwardOffset = 1f;
    public float size = 2f;
    public LayerMask noTouch;
    void OnDrawGizmos()
    {
        Gizmos.DrawSphere(transform.position + transform.forward * forwardOffset + transform.up * upwardOffset, size);
    }
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (shouldChase)
        {
            if (timer > dirUpdateTime)
            {
                timer = 0f;
                agent.SetDestination(PlayerScript.GetPosition());
                anim.SetBool(WalkHash, true);
            }
            if (Vector3.Distance(PlayerScript.GetPosition(), transform.position) < agent.stoppingDistance)
            {
                shouldChase = false;
                agent.isStopped = true;
                agent.ResetPath();
                anim.SetBool(WalkHash, false);
                AttackCoroutine = StartCoroutine(Attack());
            }
        }
    }
    IEnumerator Attack()
    {
        float timer = 0f;
        anim.SetBool(AttackHash, true);
        while (true)
        {
            timer += Time.deltaTime;
            if (timer > attackTimer)
            {
                DamagePlayer();
                timer = 0f;
            }
            agent.updateRotation = false;
            Vector3 toPlayer = PlayerScript.GetPosition() - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(toPlayer, Vector3.up);
            if (Vector3.Distance(PlayerScript.GetPosition(), transform.position) > agent.stoppingDistance)
            {
                break;
            }
            yield return null;
        }
        anim.SetBool(AttackHash, false);
        shouldChase = true;
        agent.updateRotation = true;
        agent.isStopped = false;
        yield break;
    }
    void DamagePlayer()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.forward * forwardOffset + transform.up * upwardOffset, size, noTouch);
        if (colliders.Length != 0)
        {
            if (colliders[0].TryGetComponent(out HealthScript hs))
            {
                ScoreManager.Instance.RemoveScore(attackPenalty);
                hs.TakeDamage(attackDamage, false, attackPenalty);

                AudioManager.instance.PlaySFXAtPosition(
                    "NekoBot scratch",
                    transform.position
                );
            }
        }
    }

    public void Die()
    {
        shouldChase = false;
        agent.isStopped = true;
        agent.ResetPath();
        if(AttackCoroutine != null)
        {
            StopCoroutine(AttackCoroutine);
        }
        anim.SetBool(AttackHash, false);
        anim.SetBool(WalkHash, false);
        anim.SetTrigger(DieHash);
        Invoke(nameof(RemoveGameObject), 3f);
    }
    public void RemoveGameObject()
    {
        ScoreManager.Instance.AddScore(deathPoints);
        Destroy(gameObject);
    }
}
