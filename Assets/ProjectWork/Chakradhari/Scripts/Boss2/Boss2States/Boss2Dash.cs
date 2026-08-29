using UnityEngine;

public class Boss2Dash : BaseBoss2State
{
    float timer = 0f;
    public Boss2Dash()
    {
        state = Boss2State.Dash;
    }
    public override void EnterState(Boss2Script bs)
    {
        bs.speed = bs.dashSpeed;
        bs.SetPlayerAsDestination();
        bs.anim.SetTrigger("Dash");
        base.EnterState(bs);
    }

    public override void UpdateState(Boss2Script bs)
    {
        timer+=Time.deltaTime;
        if (timer>bs.dashTimer)
        {
            bs.ChangeState(bs.chasingState);
        }
        bs.MoveBoss();
    }

    public override void ExitState(Boss2Script bs)
    {
        timer = 0f;
        bs.speed = bs.maxSpeed;
        bs.SetDestination(bs.transform.position);
    }
}
