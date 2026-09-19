using UnityEngine;

public class StallState : BasePlayerState
{
    float timer = 0;
    float maxTimer = 1f;
    public StallState()
    {
        this.state = PlayerState.stall;
    }
    public override void EnterState(PlayerScript ps)
    {
        base.EnterState(ps);
        //ps.SetSpeed(0);
        timer = 0;
        maxTimer = ps.stallTime;
        ps.playerAnim.enabled = false;
        //Debug.Log("Entered Stall state");
    }
    public override void ExitState(PlayerScript ps)
    {
        //ps.SetSpeed(ps.normalSpeed);
        //Debug.Log("Exited Stall state");
        ps.playerAnim.enabled = true;
    }

    public override void UpdateState(PlayerScript ps)
    {
        timer += Time.deltaTime;
        //Debug.Log("Time is" + timer);
        if(timer > maxTimer)
        {
            ps.ChangeState(PlayerState.NormalMoving);
        }
    }
}
