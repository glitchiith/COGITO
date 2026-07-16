

using UnityEngine;

public class Boss1Slam : BaseBoss1State
{
    public Boss1Slam()
    {
        state = State.Slam;
    }
    bool slamed = false;
    public override void EnterState(Boss1Script bs)
    {
        base.EnterState(bs);
        bs.AddUpwardImpulse(bs.slamUpwardVelocity);
        slamed = true;
        bs.SetVelocity(Vector3.zero);
    }
    public override void ExitState(Boss1Script bs)
    {
        slamed = false;
    }

    public override void UpdateState(Boss1Script bs)
    {
        if (bs.cc.isGrounded && slamed)
        {
            bs.ChangeState(bs.chasingState);
        }
    }
}
