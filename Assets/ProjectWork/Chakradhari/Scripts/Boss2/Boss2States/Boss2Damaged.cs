using UnityEngine;

public class Boss2Damaged : BaseBoss2State
{
    public Boss2Damaged()
    {
        state = Boss2State.Damaged;
    }
    float timer = 0f;
    public override void EnterState(Boss2Script bs)
    {
        timer = 0f;
        bs.SetVelocity(Vector3.zero);
        base.EnterState(bs);
        bs.ps.Play();
        Debug.Log("Making inactive 2");
    }
    public override void UpdateState(Boss2Script bs)
    {
        timer += Time.deltaTime;
        if (timer > bs.damagedTime)
        {
            Debug.Log("stopping inactive");
            bs.ChangeState();
        }
        //bs.MoveBoss();
    }
    public override void ExitState(Boss2Script bs)
    {
        timer = 0f;
        bs.ps.Stop();
        bs.GoInactiveAfter(bs.activeTime);
    }
}
