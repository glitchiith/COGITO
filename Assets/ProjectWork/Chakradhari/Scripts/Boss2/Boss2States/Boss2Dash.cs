using UnityEngine;

public class Boss2Dash : BaseBoss2State
{
    private static readonly int DashHash = Animator.StringToHash("Dash");
    float timer = 0f;
    public Boss2Dash()
    {
        state = Boss2State.Dash;
    }
    public override void EnterState(Boss2Script bs)
    {
        //bs.speed = bs.dashSpeed;
        bs.leftHandParticles.Play();
        bs.rightHandParticles.Play();
        bs.SetPlayerAsDestination();
        bs.anim.SetTrigger(DashHash);
        base.EnterState(bs);
        // AudioManager.instance.PlaySFXAtPosition(
        //     "Boss2 Slash",
        //     bs.transform.position
        // );
    }

    public override void UpdateState(Boss2Script bs)
    {
        bs.MoveBoss();
        //speed += Time.deltaTime * bs.dashAcce;
        bs.SetSpeed(bs.dashSpeed * bs.dashSpeedCurve.Evaluate(timer / bs.dashTimer));
        //Debug.Log("Val   " + bs.dashSpeed * bs.dashSpeedCurve.Evaluate(timer / bs.dashTimer));
        timer += Time.deltaTime;
        if (timer > bs.dashTimer)
        {
            bs.ChangeState(bs.chasingState);
        }
    }

    public override void ExitState(Boss2Script bs)
    {
        timer = 0f;
        bs.SetSpeed(bs.maxSpeed);
        bs.SetDestination(bs.transform.position);
    }
}
