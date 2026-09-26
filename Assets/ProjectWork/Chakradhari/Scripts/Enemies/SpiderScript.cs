using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
//using UnityEngine.Rendering;
[RequireComponent(typeof(LineRenderer))]
public class SpiderScript : MonoBehaviour, IEnemyHealth
{
    public int deathPoints = 10;
    public int attackPenalty = 1;
    private static readonly int DieHash = Animator.StringToHash("Die");
    private static readonly int WalkHash = Animator.StringToHash("Walk");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    NavMeshAgent agent;
    float dirTimer = 0f;
    float attackTimer = 0f;
    public float attackDelay = 10f;
    public float dirUpdateTime = 2f;
    public Animator anim;
    bool shouldChase = true;
    LineRenderer lr;
    public bool enable = false;
    public float deviationModifier = 1f;
    public float lightningDelay = 0.2f;
    public float lightningTime = 0.1f;
    public int points = 5;
    public float playerFreezeTime = 2f;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        lr = GetComponent<LineRenderer>();
        attackTimer = attackDelay + 1;
    }
    void Update()
    {
        if (enable)
        {
            Attack();
            enable = false;
        }
        dirTimer += Time.deltaTime;
        attackTimer += Time.deltaTime;
        if (shouldChase)
        {
            if (dirTimer > dirUpdateTime)
            {
                dirTimer = 0f;
                agent.SetDestination(PlayerScript.GetPosition());
                anim.SetBool(WalkHash, true);
            }
            if (Vector3.Distance(PlayerScript.GetPosition(), transform.position) < agent.stoppingDistance)
            {
                anim.SetBool(WalkHash, false);
                if (attackTimer > attackDelay)
                {
                    attackTimer = 0f;
                    shouldChase = false;
                    agent.SetDestination(transform.position);
                    StartCoroutine(Attack());
                }
            }
        }
    }
    IEnumerator Attack()
    {
        shouldChase = false;
        lr.positionCount = points;
        anim.SetTrigger(AttackHash);
        float timer = 0f;
        while (timer < lightningDelay)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        Vector3 playerPosition = PlayerScript.GetPosition() + 2 * Vector3.up;
        lr.SetPosition(0, transform.position);
        lr.SetPosition(points - 1, playerPosition);
        float[] pos = new float[points - 2];
        for (int i = 0; i < points - 2; i++)
        {
            pos[i] = UnityEngine.Random.value;
        }
        Array.Sort(pos);
        lr.enabled = false;
        for (int i = 1; i < points - 1; i++)
        {
            lr.SetPosition(i, transform.position + (playerPosition - transform.position) * pos[i - 1] + new Vector3(UnityEngine.Random.value * 2 - 1, transform.position.y, UnityEngine.Random.value * 2 - 1) * deviationModifier);
            //Debug.Log("[SpiderScript]" + transform.position + (playerPosition - transform.position) * Random.value + Random.onUnitSphere * 2);
        }
        timer = 0f;
        lr.enabled = true;
        AudioManager.instance.PlaySFXAtPosition(
            "Spider Zap",
            transform.position
        );
        PlayerScript.ps.ElectricShock(playerFreezeTime);
        if (PlayerScript.ps.healthScript != null)
            PlayerScript.ps.healthScript.TakeDamage(5f, false, attackPenalty, this);
        while (timer < lightningTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        lr.enabled = false;
        shouldChase = true;
    }
    public void Die()
    {
        shouldChase = false;
        anim.SetBool(AttackHash, false);
        anim.SetBool(WalkHash, false);
        anim.SetTrigger(DieHash);
        AudioManager.instance.PlaySFXAtPosition(
            "Robot Death",
            transform.position
        );
        Invoke(nameof(RemoveGameObject), 3f);
    }
    public void RemoveGameObject()
    {
        Destroy(gameObject);
    }
}
