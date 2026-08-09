using UnityEngine;

public class Boss1Rolling : BaseBoss1State, IBoss1Trigger
{
    public Boss1Rolling()
    {
        state = Boss1State.Roll;
    }
    private static readonly int RollingHash = Animator.StringToHash("Rolling");
    float timer = 0f;
    public override void EnterState(Boss1Script bs)
    {
        timer = 0f;
        bs.bodyAnim.SetBool(RollingHash, true);
        base.EnterState(bs);
        //Debug.Log("Currently should roll");
        bs.speed = bs.rollSpeed;
        bs.SetDestination(bs.player.transform.position);
    }

    public override void ExitState(Boss1Script bs)
    {
        bs.bodyAnim.SetBool(RollingHash, false);
        bs.speed = bs.maxSpeed;
    }

    public void OnBossCollide(ControllerColliderHit hit, Boss1Script bs)
    {
        if (hit.gameObject.layer == bs.rollReflectLayer)
        {
            //Debug.Log("reflect wall");
            Vector3 normalComp = Vector3.Project(bs.velocity, hit.normal);
            bs.SetVelocity(bs.velocity - 2 * normalComp);
        }else if (hit.gameObject.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(10f);
        }
    }

    public override void UpdateState(Boss1Script bs)
    {
        timer += Time.deltaTime;
        if (timer > bs.rollTime)
        {
            bs.ChangeState(bs.chasingState);
        }
    }

    public void OnBossTriggerEnter(Collider other, Boss1Script bs)
    {
        if(other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(10f);
        }
    }
}
