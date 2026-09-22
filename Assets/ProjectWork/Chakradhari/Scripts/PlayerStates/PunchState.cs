using System.Collections.Generic;
using UnityEngine;

public class PunchState : BasePlayerState, IPlayerAttack
{
    float timer = 0;
    //float maxTimer = 1f;

    public PunchState()
    {
        state = PlayerState.punch;
    }
    public override void EnterState(PlayerScript ps)
    {
        base.EnterState(ps);
        //ps.SetSpeed(0);
        timer = 0;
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
        List<EnemyHealthScript> enemyHealthScripts = new List<EnemyHealthScript>();
        foreach (Collider collider in colliders)
        {
            Debug.Log("Collided with " + collider.name);
            if (collider.TryGetComponent(out EnemyHealthScript ehs))
            {
                //      counter ++;
                Debug.Log("[PunchState] Damaged the boss1");
                //ehs.TakeDamage(20);
                AudioManager.instance.PlaySFXAtPosition("Robot Punch", ehs.transform.position);
                enemyHealthScripts.Add(ehs);
                //break;
            }
            else
            {
                Debug.Log("[PunchState] ehs undetected for" + collider.name);
            }
        }

        if (enemyHealthScripts.Count == 0)
        {
            AudioManager.instance.PlaySFX("Robot Punch Air");
            return;
        }
        
        float damageEach = ps.punchDamage / enemyHealthScripts.Count;
        foreach (EnemyHealthScript enemyHealthScript in enemyHealthScripts)
        {
            if (enemyHealthScript != null)
            {
                enemyHealthScript.TakeDamage(damageEach);
            }
        }
        //Debug.Log(counter);
    }
    public override void ExitState(PlayerScript ps)
    {
        //ps.SetSpeed(ps.normalSpeed);
        //        Debug.Log("[PunchState] Exit Punch");
        timer = 0;
    }

    // public void TriggerStay(Collider collider, PlayerScript ps)
    // {
    //     if (shouldPunch)
    //     {
    //         Debug.Log("[PunchState] Found a collider " + collider.name);
    //         if (collider.TryGetComponent(out EnemyHealthScript ehs))
    //         {
    //             Debug.Log("[PunchState] Damaged the boss1");
    //             ehs.TakeDamage(20);
    //             shouldPunch = false;
    //         }
    //         else
    //         {
    //             Debug.Log("[PunchState] ehs undetected for" + collider.name);
    //         }
    //     }
    // }

    public override void UpdateState(PlayerScript ps)
    {
        timer += Time.deltaTime;
        //Debug.Log("Time is" + timer);
        if (timer > ps.punchStallTime)
        {
            ps.ChangeState(PlayerState.NormalMoving);
        }
    }
}
