namespace Nikil.Chakradhari
{
using UnityEngine;

public class Boss2Chasing : BaseBoss2State
{
    float timer = 0f;
    float updateDirTimer = 0f;
    public Boss2Chasing()
    {
        state = Boss2State.Chasing;
    }
    public override void EnterState(Boss2Script bs)
    {
        updateDirTimer= 0f;
        bs.anim.SetBool("Chase", true);
        base.EnterState(bs);
    }

    public override void UpdateState(Boss2Script bs)
    {
        bs.MoveBoss();
        updateDirTimer += Time.deltaTime;
        timer += Time.deltaTime;
        if (updateDirTimer > bs.dirUpdateDelay)
        {
            updateDirTimer = 0f;
            bs.SetPlayerAsDestination();
            //return;
        }
        if (timer > bs.maxChaseTime)
        {
            bs.ChangeState(bs.teleportState);
        }
        if(timer < bs.minChaseTime)
        {
            return;
        }
        if (Vector3.Distance(bs.player.position, bs.transform.position) < bs.stoppingDistance)
        {
            bs.SetDestination(bs.transform.position);
            bs.ChangeState();
        }
        else if (Vector3.Distance(bs.player.position, bs.transform.position) > bs.maxDistanceBeforeStart)
        {
            bs.SetDestination(bs.transform.position);
            bs.ChangeState();
        }
    }

    public override void ExitState(Boss2Script bs)
    {
        timer = 0f;
        bs.anim.SetBool("Chase", false);
    }
}
}
