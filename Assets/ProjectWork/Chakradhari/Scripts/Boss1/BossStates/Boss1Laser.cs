using UnityEngine;

public class Boss1Laser : BaseBoss1State
{
    Quaternion lookRotation;
    public Boss1Laser()
    {
        state = Boss1State.Laser;
    }
    float timer = 0f;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        base.EnterState(bs);
        lookRotation = Quaternion.LookRotation(bs.player.position-bs.laserGunJoint.transform.position);
    }

    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        //Debug.Log(timer);
        if (timer > bs.laserAttackDelay)
        {
            bool attackedSomething = bs.ShootLaser();
            if (attackedSomething)
            {
                bs.ShootLaser();
            }
            else
            {
                bs.ChangeState(bs.chasingState);
            }
            if (timer > bs.laserAttackDelay + bs.laserLifetime)
            {
                bs.ChangeState(bs.chasingState);
            }

        }
        else
        {
            Debug.Log("Looking player");
            //bs.laserGunJoint.transform.LookAt(bs.player.position);
            bs.laserGunJoint.transform.rotation = Quaternion.Lerp(bs.laserGunJoint.transform.rotation, lookRotation, bs.laserRotateSpeed*Time.deltaTime);
        }
    }
    public override void ExitState(Boss1Script bs)
    {
        //bs.StopLaser();
        bs.lr.enabled = false;
        bs.laserGunJoint.transform.rotation.SetLookRotation(bs.transform.forward, bs.transform.up);
    }


}
