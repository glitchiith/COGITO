using UnityEngine;

public class Boss1Death: BaseBoss1State
{
    private static readonly int DieHash = Animator.StringToHash("Die");

    public Boss1Death()
    {
        state = Boss1State.Death;
    }
    float timer = 0f;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        bs.SetVelocity(Vector3.zero);
        bs.bodyAnim.SetTrigger(DieHash);
        base.EnterState(bs);
        Debug.Log("[Boss1] queued Transition scene");
        ScoreManager.Instance.AddScore(bs.deathPoints);
    }
    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        if(timer > bs.deathTime)
        {
            Debug.Log("[Boss1] Transition scene first");
            Debug.Log("If came here this is success");
            ExitState(bs);
        }
    }
    public override void ExitState(Boss1Script bs)
    {
    }
}
