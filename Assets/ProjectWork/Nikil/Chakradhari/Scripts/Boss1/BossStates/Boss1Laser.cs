namespace Nikil.Chakradhari
{

using UnityEngine;

public class Boss1Laser : BaseBoss1State
{
    Quaternion lookRotation;
    public Boss1Laser()
    {
        state = Boss1State.Laser;
    }
    float timer = 0f;
    float laserAttackDelay = 0;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        bs.bodyAnim.enabled = false;
        laserAttackDelay = bs.maxLaserAttackDelay * Random.value;
        base.EnterState(bs);
        lookRotation = Quaternion.LookRotation(bs.player.position - bs.laserGunJoint.transform.position);
        bs.laserGunJoint.transform.position += 0.002f*Vector3.up;
    }

    public override void UpdateState(Boss1Script bs)
    {
        
        timer += Time.deltaTime;
        //Debug.Log(timer);
        if (timer > laserAttackDelay)
        {
            if(!ShootLaser(bs))
            {
                bs.bodyAnim.enabled = true;
                bs.ChangeState(bs.chasingState);
            }
            if (timer > laserAttackDelay + bs.laserLifetime)
            {
                bs.bodyAnim.enabled = true;
                bs.ChangeState(bs.chasingState);
            }

        }
        else
        {
            bs.laserGunJoint.transform.rotation = Quaternion.Lerp(bs.laserGunJoint.transform.rotation, lookRotation, bs.laserRotateSpeed * Time.deltaTime);
            //bs.laserGunJoint.transform.LookAt(bs.player.position);
        }
    }
    public override void ExitState(Boss1Script bs)
    {
        bs.bodyAnim.enabled = true;
        bs.laserGunJoint.transform.position -= 0.002f*Vector3.up;
        //bs.StopLaser();
        bs.lr.enabled = false;
        bs.laserGunJoint.transform.rotation.SetLookRotation(bs.transform.forward, bs.transform.up);
    }
    public bool ShootLaser(Boss1Script bs)
    {
        //laserGunJoint.transform.LookAt(player.position);
        if (Physics.Raycast(
                origin: bs.laserGunJoint.transform.position + 2 * bs.laserGunJoint.transform.forward,
                direction: bs.laserGunJoint.transform.forward,
                hitInfo: out RaycastHit ray,
                maxDistance: 1000f,
                layerMask: ~bs.noLaserEffect
               )
               )
        {
            bs.lr.enabled = true;
            bs.lr.SetPosition(0, bs.laserGunJoint.transform.position);
            bs.lr.SetPosition(1, ray.point);

            if (ray.collider.TryGetComponent(out HealthScript hs))
            {
                hs.TakeDamage(bs.laserDamageSpeed * Time.deltaTime, false);
            }
            //Invoke(nameof(StopLaser), laserLifetime);
            return true;
        }
        return false;
    }

}
}
