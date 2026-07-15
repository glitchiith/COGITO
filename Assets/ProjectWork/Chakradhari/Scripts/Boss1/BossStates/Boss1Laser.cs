using UnityEngine;

public class Boss1Laser : BaseBoss1State
{
    float timer = 0f;
    bool laserStarted = false;
    float toRollProbability = 0.5f;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        bs.laserGunJoint.transform.LookAt(bs.player.position);
        base.EnterState(bs);
    }

    public override void UpdateState(Boss1Script bs)
    {
        if (!laserStarted)
        {
            timer += Time.deltaTime;
        }
        //Debug.Log(timer);
        if (timer > bs.laserAttackDelay)
        {
            bool attackedSomething = bs.ShootLaser();
            timer = 0;
            if (attackedSomething)
            {
                laserStarted = true;
                timer = 0f;
                bs.ShootLaser();
            }
            else
            {
                bs.ChangeState(bs.chasingState);
            }
        }
    }
    public override void ExitState(Boss1Script bs)
    {
        //bs.StopLaser();
        laserStarted = false;
    }


}
