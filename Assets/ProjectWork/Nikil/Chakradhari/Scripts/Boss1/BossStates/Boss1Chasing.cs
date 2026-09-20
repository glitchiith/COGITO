namespace Nikil.Chakradhari
{
using UnityEngine;

public class Boss1Chasing : BaseBoss1State
{
    float timer = 0f;
    float updateDirTimer = 0f;
    public Boss1Chasing()
    {
        state = Boss1State.Chase;
    }
    public override void EnterState(Boss1Script bs)
    {
        updateDirTimer = 0f;
        base.EnterState(bs);
    }

    public override void UpdateState(Boss1Script bs)
    {
        bs.laserGunJoint.transform.LookAt(bs.player.position);
        updateDirTimer += Time.deltaTime;
        if (updateDirTimer > bs.dirUpdateDelay)
        {
            updateDirTimer = 0f;
            bs.SetPlayerAsDestination();
        }
        timer += Time.deltaTime;
        if (timer > bs.maxChaseTime)
        {
            bs.ChangeState();
        }
        if (timer < bs.minChaseTime)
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
            bs.ChangeState(bs.idleState);
        }
        else
        {
            bs.laserGunJoint.transform.LookAt(bs.player.position);
            bs.SetPlayerAsDestination();
        }
    }

    public override void ExitState(Boss1Script bs)
    {
        timer = 0f;
    }
}
}
