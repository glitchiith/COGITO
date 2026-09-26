using UnityEngine;

public class Boss1Idle : BaseBoss1State
{
    public Boss1Idle()
    {
        state = Boss1State.Idle;
    }
    public override void EnterState(Boss1Script bs)
    {
        bs.SetVelocity(Vector3.zero);
        base.EnterState(bs);
    }
    public override void UpdateState(Boss1Script bs)
    {
        if (bs.DistanceFromPlayer() < bs.maxDistanceBeforeStart)
        {
            bs.ChangeState(bs.chasingState);   
        }
    }
    public override void ExitState(Boss1Script bs)
    {
    }
}
