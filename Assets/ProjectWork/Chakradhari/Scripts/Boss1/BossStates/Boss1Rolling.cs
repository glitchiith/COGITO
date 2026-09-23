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
    Vector3 position;
    float timer = 0f;
    private AudioSource rollAudio;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        base.EnterState(bs);
        rollAudio = AudioManager.instance.PlaySFXLoop(
            "Boss1 Roll",
            bs.transform
        );
        bs.speed = bs.rollSpeed;
        bs.SetDestination(bs.transform.position);
        bs.bodyCollider.isTrigger = true;
        originalRotation = bs.rotateRig.transform.localRotation;
        position = bs.rotateRig.transform.localPosition;
        bs.boss1RollParticles.Play();
        bs.bodyAnim.SetTrigger(RollingHash);
    }

    public override void ExitState(Boss1Script bs)
    {
        AudioManager.instance.StopSFXLoop(rollAudio);
        rollAudio = null;

        bs.bodyAnim.enabled = true;
        bs.speed = bs.maxSpeed;
        bs.rotateRig.transform.localRotation = originalRotation;
        bs.rotateRig.transform.localPosition = position;
        Debug.Log("Start position"+position);
        Debug.Log("Start rotation"+originalRotation);
        bs.bodyCollider.isTrigger = false;
        bs.boss1RollParticles.Stop();
    }

    public void OnBossCollide(ControllerColliderHit hit, Boss1Script bs)
    {
        if (hit.gameObject.layer == bs.rollReflectLayer)
        {
            AudioManager.instance.PlaySFXAtPosition(
                "Boss1 Wall Hit",
                hit.point
            );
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
        bs.rotateRig.transform.RotateAround(bs.rotatePivote.transform.position,bs.transform.right, Time.deltaTime*bs.rollSpeed*bs.rollSpinFactor);
    }
}
