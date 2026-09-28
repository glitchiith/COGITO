using System;
using System.Collections.Generic;
using UnityEngine;

public class PunchState : BasePlayerState
{
    private static readonly int KickHash = Animator.StringToHash("Kick");
    private static readonly int PunchHash = Animator.StringToHash("Punch");
    float timer = 0;
    //float maxTimer = 1f;
    int typeCounter = 0;
    PlayerAttack currentAttack;

    public PunchState()
    {
        state = PlayerState.punch;
    }
    public override void EnterState(PlayerScript ps)
    {
        base.EnterState(ps);
        //ps.SetSpeed(0);
        timer = 0;
        typeCounter++;
        currentAttack = ps.normalPunch;
        if (typeCounter >= 3)
        {
            typeCounter = 0;
            currentAttack = ps.otherAttacks[(int)Mathf.Floor(UnityEngine.Random.value * ps.otherAttacks.Length)];
        }
        ps.playerAnim.SetTrigger(currentAttack.animTriggerName);
        // if (Physics.Raycast(ps.transform.position + Vector3.up*2, ps.transform.forward, out RaycastHit hit))
        // {
        //     Debug.Log("Sent raycast");
        //     if (hit.collider.TryGetComponent(out EnemyHealthScript es))
        //     {
        //         Debug.Log("Hit boss");
        //         es.TakeDamage(30);
        //     }
        // }
        Collider[] colliders = Physics.OverlapSphere(ps.transform.position + ps.transform.forward * ps.forwardOffset + ps.transform.up * ps.upwardOffset, ps.size);
        //int counter = 0;
        Dictionary<int, EnemyHealthScript> enemyHealthScripts = new Dictionary<int, EnemyHealthScript>();
        foreach (Collider collider in colliders)
        {
            Debug.Log("Collided with " + collider.name);
            EnemyHealthScript ehs = collider.GetComponentInParent<EnemyHealthScript>();
            if (ehs != null && !ehs.IsDead)
            {
                //      counter ++;
                Debug.Log("[PunchState] Damaged the boss1");
                //ehs.TakeDamage(20);
                IEnemyHealth enemy = ehs.GetComponentInParent<IEnemyHealth>();
                MonoBehaviour owner = enemy as MonoBehaviour;
                int id = owner != null ? owner.GetInstanceID() : ehs.GetInstanceID();
                if (!enemyHealthScripts.ContainsKey(id))
                {
                    enemyHealthScripts.Add(id, ehs);
                }
                //break;
            }
            else
            {
                Debug.Log("[PunchState] ehs undetected for" + collider.name);
            }
        }


        if (enemyHealthScripts.Count == 0)
        {
            AudioManager.instance?.PlaySFX("Robot Punch Air");
            return;
        }

        float damageEach = currentAttack.damageModifier * ps.punchDamage / enemyHealthScripts.Count;
        bool hitConnected = false;
        foreach (EnemyHealthScript enemyHealthScript in enemyHealthScripts.Values)
        {
            if (enemyHealthScript != null && damageEach > 0f)
            {
                enemyHealthScript.TakeDamage(damageEach);
                hitConnected = true;
            }
        }
        if (hitConnected)
            AudioManager.instance?.PlaySFX("Robot Punch Impact", 1.25f);
        //Debug.Log(counter);
    }
    public override void ExitState(PlayerScript ps)
    {
        //ps.SetSpeed(ps.normalSpeed);
        //        Debug.Log("[PunchState] Exit Punch");
        timer = 0;
    }
    public override void UpdateState(PlayerScript ps)
    {
        timer += Time.deltaTime;
        //Debug.Log("Time is" + timer);
        if (timer > currentAttack.stallTime)
        {
            ps.ChangeState(PlayerState.NormalMoving);
        }
    }
}
