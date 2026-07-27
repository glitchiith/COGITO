using UnityEngine;

public class Boss1Chasing : BaseBoss1State
{
    float timer = 0f;
    public Boss1Chasing()
    {
        state = Boss1State.Chase;
    }
    public override void EnterState(Boss1Script bs)
    {

        base.EnterState(bs);
    }

    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        if (timer > bs.maxChaseTime)
        {
            bs.ChangeState();
        }
        if (Vector3.Distance(bs.player.position, bs.transform.position) < bs.stoppingDistance)
        {
            bs.SetDestination(bs.transform.position);
            bs.ChangeState();
        }
        else if (Vector3.Distance(bs.player.position, bs.transform.position) > bs.maxDistanceBeforeStart)
        {
            bs.SetDestination(bs.transform.position);
            bs.ChangeState(bs.idleState);
        }
        else
        {
            bs.laserGunJoint.transform.LookAt(bs.player.position);
            bs.SetDestination(bs.player.position);
        }
    }

    public override void ExitState(Boss1Script bs)
    {
        timer = 0f;
    }
}
