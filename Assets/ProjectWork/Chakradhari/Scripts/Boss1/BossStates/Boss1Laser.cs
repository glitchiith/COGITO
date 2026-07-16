using UnityEngine;

public class Boss1Laser : BaseBoss1State
{
    public Boss1Laser()
    {
        state = State.Laser;
    }
    float timer = 0f;
    bool laserStarted = false;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        base.EnterState(bs);
        bs.laserGunJoint.transform.LookAt(bs.player.position);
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
                Debug.Log("Attacked something");
                laserStarted = true;
                timer = 0f;
                bs.ShootLaser();
            }
            else
            {
                Debug.Log("Attacked None Exiting");
                bs.ChangeState(bs.chasingState);
            }
        }
    }
    public override void ExitState(Boss1Script bs)
    {
        //bs.StopLaser();
        laserStarted = false;
        bs.lr.enabled = false;
        bs.laserGunJoint.transform.rotation.SetLookRotation(bs.laserGunJoint.transform.forward, bs.transform.up);
    }


}
