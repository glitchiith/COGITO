namespace Nikil.Chakradhari
{
using UnityEngine;

public class Boss2Spin : BaseBoss2State
{
    float timer = 0f;
    float dirTimer = 0f;
    float falterTimer = 0f;
    float falterTimerEnd = 1f;
    public Boss2Spin()
    {
        state = Boss2State.Spin;
    }
    public override void EnterState(Boss2Script bs)
    {
        base.EnterState(bs);
        bs.anim.SetBool("Spin", true);
        bs.SetSpeed(bs.spinSpeed);
    }

    public override void UpdateState(Boss2Script bs)
    {
        timer += Time.deltaTime;
        dirTimer += Time.deltaTime;
        falterTimer += Time.deltaTime;
        if (timer > bs.maxSpinTime)
        {
            bs.ChangeState();
        }
        if (dirTimer > bs.spinUpdateTime)
        {
            dirTimer = 0;
            bs.SetPlayerAsDestination();
        }
        if (falterTimer > falterTimerEnd)
        {
            falterTimerEnd = Random.value*bs.falterIntervalDelta + bs.minFalterInterval;
            falterTimer = 0;
            bs.FalterVelocity();
        }
        bs.MoveBossNoRotate();
    }

    public override void ExitState(Boss2Script bs)
    {
        timer = 0;
        dirTimer = 0;
        bs.anim.SetBool("Spin", false);
    }
}
}
