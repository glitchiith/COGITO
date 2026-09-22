using UnityEngine;

public class DogeState : BasePlayerState, IPlayerAttack
{
    private static readonly int DogeHash = Animator.StringToHash("Doge");
    float timer = 0;
    //float maxTimer = 1f;
    public DogeState()
    {
        state = PlayerState.doge;
    }
    public override void EnterState(PlayerScript ps)
    {
        if (!ps.canDoge)
        {
            ps.ChangeState(ps.normalState.state);
            return;
        }
        base.EnterState(ps);
        AudioManager.instance.PlaySFX("Robot DodgeRoll");
        ps.playerAnim.SetTrigger(DogeHash);
        timer = 0;
        ps.SetSpeed(ps.dogeSpeed);
        ps.velocity = ps._speed * (-ps.transform.right + ps.transform.forward).normalized;
    }
    public override void ExitState(PlayerScript ps)
    {
        ps.SetSpeed(0);
        timer = 0;
    }
    public override void UpdateState(PlayerScript ps)
    {
        timer += Time.deltaTime;
        //Debug.Log("Time is" + timer);
        if (timer > ps.punchStallTime)
        {
            ps.ChangeState(PlayerState.NormalMoving);
        }
        ps.cc.Move(Time.deltaTime * ps.velocity);
    }
}
