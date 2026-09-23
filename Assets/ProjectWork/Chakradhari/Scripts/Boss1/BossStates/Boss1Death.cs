using UnityEngine;

public class Boss1Death: BaseBoss1State
{
    public Boss1Death()
    {
        state = Boss1State.Death;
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
    }
    public override void ExitState(Boss1Script bs)
    {
        timer = 0f;
    }
}
