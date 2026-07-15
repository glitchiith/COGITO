using UnityEngine;

public class Boss1Rolling : BaseBoss1State, IBoss1Trigger
{
    private static readonly int RollingHash = Animator.StringToHash("Rolling");
    float timer = 0f;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        bs.bodyAnim.SetBool(RollingHash, true);
        base.EnterState(bs);
        //Debug.Log("Currently should roll");
        bs.maxSpeed = 50f;
        bs.SetDestination(bs.player.transform.position);
    }

    public override void ExitState(Boss1Script bs)
    {
        bs.bodyAnim.SetBool(RollingHash, false);
    }

    public void OnBossCollide(ControllerColliderHit hit, Boss1Script bs)
    {
        Debug.Log("reflected");
        Vector3 normalComp = Vector3.Project(bs.velocity, hit.normal);
        bs.SetVelocity(bs.velocity - 2 * normalComp);
    }

    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        if(timer > bs.rollTime)
        {
            bs.ChangeState(bs.idleState);
        }
    }
}
