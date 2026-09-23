
using System;
using UnityEditor;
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
    private AudioSource laserAudio;
    public override void EnterState(Boss1Script bs)
    {
        if (Vector3.Distance(bs.player.position, bs.transform.position) < bs.minLaserDistance)
        {
            bs.ChangeState(bs.chasingState);
            return;
        }
        timer = 0f;
        bs.bodyAnim.enabled = false;
        laserAttackDelay = bs.maxLaserAttackDelay * UnityEngine.Random.value;
        base.EnterState(bs);
        bs.laserGunJoint.transform.position = bs.laserStartLocation.position;
        bs.laserParticleScript.StartAfterDelay(laserAttackDelay);
        lookRotation = Quaternion.LookRotation(bs.player.position - bs.laserGunJoint.transform.position);
    }
    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        if (timer > laserAttackDelay)
        {
            if (!ShootLaser(bs) || timer > laserAttackDelay + bs.laserLifetime)
            {
                bs.bodyAnim.enabled = true;
                bs.ChangeState(bs.chasingState);
            }
        }
        else
        {
            bs.laserGunJoint.transform.rotation = Quaternion.Lerp(bs.laserGunJoint.transform.rotation, lookRotation, timer / laserAttackDelay);
            //Debug.Log("Ratio: " + timer / laserAttackDelay + " " + bs.laserGunJoint.transform.rotation + " " + lookRotation + ";");
        }
    }
    public override void ExitState(Boss1Script bs)
    {
        AudioManager.instance.StopSFXLoop(laserAudio);
        laserAudio = null;
        bs.bodyAnim.enabled = true;
        //bs.StopLaser();
        bs.lr.enabled = false;
        bs.laserGunJoint.transform.rotation.SetLookRotation(bs.transform.forward, bs.transform.up);
        bs.laserGunJoint.transform.position = bs.laserEndLocation;
        bs.laserParticleScript.StopParticles();
    }
    bool ShootLaser(Boss1Script bs)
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
            if (Vector3.Distance(ray.point, bs.transform.position) < bs.minLaserDistance)
            {
                return false;
            }
            bs.lr.enabled = true;
            if (laserAudio == null)
            {
                laserAudio = AudioManager.instance.PlaySFXLoop(
                    "Boss1 Laser",
                    bs.laserGunJoint.transform
                );
            }
            bs.lr.SetPosition(0, bs.laserGunJoint.transform.position);
            bs.lr.SetPosition(1, ray.point);
            bs.laserParticleScript.SetPosition(ray.point);
            if (ray.collider.TryGetComponent(out HealthScript hs))
            {
                hs.TakeDamage(bs.laserDamageSpeed * Time.deltaTime, false, 0);
            }
            //Invoke(nameof(StopLaser), laserLifetime);
            return true;
        }
        return false;
    }

}
