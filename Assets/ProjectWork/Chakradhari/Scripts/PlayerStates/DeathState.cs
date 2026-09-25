using UnityEngine;

public class DeathState : BasePlayerState
{
    public DeathState()
    {
        this.state = PlayerState.death;
    }
    public override void EnterState(PlayerScript ps)
    {
        base.EnterState(ps);
        //ps.SetSpeed(0);
        ps.playerAnim.SetTrigger("Die");
       LevelLoader.instance.Invoke(nameof(LevelLoader.LoadEndingLevel), 2f);
    }
    public override void ExitState(PlayerScript ps)
    {
    }

    public override void UpdateState(PlayerScript ps)
    {
    }
}
