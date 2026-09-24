using UnityEngine;

public class Boss2Death: BaseBoss2State
{
    public Boss2Death()
    {
        state = Boss2State.Dying;
    }
    float timer = 0f;
    public override void EnterState(Boss2Script bs)
    {
        bs.SetVelocity(Vector3.zero);
        base.EnterState(bs);
        bs.anim.SetTrigger("Die");
    }
    public override void UpdateState(Boss2Script bs)
    {
        timer += Time.deltaTime;
        if (timer > bs.deathTime)
        {
            Object.Destroy(bs.gameObject);
            ExitState(bs);
        }
        //bs.MoveBoss();
    }
    public override void ExitState(Boss2Script bs)
    {
        timer = 0f;
        ScoreManager.Instance.AddScore(bs.deathPoints);
    }
}
