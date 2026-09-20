namespace Nikil.Chakradhari
{
using UnityEngine;

public class Boss2Idle : BaseBoss2State
{
    public Boss2Idle()
    {
        state = Boss2State.Idle;
    }
    float timer = 0f;
    public override void EnterState(Boss2Script bs)
    {
        bs.SetVelocity(Vector3.zero);
        base.EnterState(bs);
    }
    public override void UpdateState(Boss2Script bs)
    {
        timer += Time.deltaTime;
        if (bs.DistanceFromPlayer() < bs.maxDistanceBeforeStart)
        {
            bs.ChangeState(bs.chasingState);
        }
        if(timer > bs.maxIdleTime)
        {
            bs.ChangeState();
        }
        bs.MoveBoss();
    }
    public override void ExitState(Boss2Script bs)
    {
        timer = 0f;
    }
}
}
