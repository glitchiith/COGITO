public class Boss1Idle : BaseBoss1State
{
    public override void EnterState(Boss1Script bs)
    {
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
