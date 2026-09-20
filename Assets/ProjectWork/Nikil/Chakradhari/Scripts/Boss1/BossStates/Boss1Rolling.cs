namespace Nikil.Chakradhari
{
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class Boss1Rolling : BaseBoss1State, IBoss1Trigger
{
    public Boss1Rolling()
    {
        state = Boss1State.Roll;
    }
    private static readonly int RollingHash = Animator.StringToHash("StartRoll");
    Quaternion originalRotation;
    float timer = 0f;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        bs.bodyAnim.SetTrigger(RollingHash);
        base.EnterState(bs);
        bs.speed = bs.rollSpeed;
        bs.SetDestination(bs.transform.position);
        bs.bodyCollider.isTrigger = true;
        originalRotation = bs.rotateRig.transform.rotation;
    }

    public override void ExitState(Boss1Script bs)
    {
        bs.bodyAnim.enabled = true;
        bs.speed = bs.maxSpeed;
        bs.bodyCollider.isTrigger = false;
        bs.rotateRig.transform.rotation = originalRotation;
    }

    public void OnBossCollide(ControllerColliderHit hit, Boss1Script bs)
    {
        if (hit.gameObject.layer == bs.rollReflectLayer)
        {
            //Debug.Log("reflect wall");
            Vector3 normalComp = Vector3.Project(bs.velocity, hit.normal);
            bs.SetVelocity(bs.velocity - 2 * normalComp);
        }
    }

    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        if (timer > bs.rollTime)
        {
            bs.ChangeState(bs.chasingState);
        }
        bs.rotateRig.transform.RotateAround(bs.rotatePivote.transform.position, bs.transform.right, Time.deltaTime*bs.rollSpeed*bs.rollSpinFactor);
    }

    // public void OnBossTriggerEnter(Collider other, Boss1Script bs)
    // {
    //     if(other.TryGetComponent(out HealthScript hs))
    //     {
    //         hs.TakeDamage(10f, false);
    //     }
    // }
}
}
