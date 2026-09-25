using UnityEngine;

public class Boss1Death: BaseBoss1State
{
    private static readonly int DieHash = Animator.StringToHash("Die");

    public Boss1Death()
    {
        state = Boss1State.Death;
    }
    public override void EnterState(Boss1Script bs)
    {
        bs.SetVelocity(Vector3.zero);
        bs.bodyAnim.SetTrigger(DieHash);
        base.EnterState(bs);
        Debug.Log("[Boss1] queued Transition scene");
        ScoreManager.Instance.AddScore(bs.deathPoints);
    }
    public override void UpdateState(Boss1Script bs)
    {
    }
    public override void ExitState(Boss1Script bs)
    {
    }
}
