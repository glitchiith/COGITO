namespace Nikil.Chakradhari
{
using UnityEngine;

public class Boss1Idle : BaseBoss1State
{
    public Boss1Idle()
    {
        state = Boss1State.Idle;
    }
    float timer = 0f;
    public override void EnterState(Boss1Script bs)
    {
        bs.SetVelocity(Vector3.zero);
        base.EnterState(bs);
    }
    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        if (bs.DistanceFromPlayer() < bs.maxDistanceBeforeStart)
        {
            bs.ChangeState(bs.chasingState);   
        }
        if(timer > bs.maxIdleTime)
        {
            bs.ChangeState(bs.rollingState);
        }
    }
    public override void ExitState(Boss1Script bs)
    {
        timer = 0f;
    }
}
}
