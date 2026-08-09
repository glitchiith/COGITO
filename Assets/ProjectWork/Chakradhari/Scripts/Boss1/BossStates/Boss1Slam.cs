

using UnityEngine;

public class Boss1Slam : BaseBoss1State
{
    bool teleported = true;
    float slamUpwardVelocity = 0f;
    public Boss1Slam()
    {
        state = Boss1State.Slam;
    }
    public override void EnterState(Boss1Script bs)
    {
        slamUpwardVelocity = (bs.maxSlamUpwardVelocity - bs.minSlamUpwardVelocity) * Random.value + bs.minSlamUpwardVelocity;
        teleported = false;
        base.EnterState(bs);
        bs.AddUpwardImpulse(slamUpwardVelocity);
        bs.SetVelocity(Vector3.zero);
    }
    public override void ExitState(Boss1Script bs)
    {
        teleported = false;
        //bs.SetVelocity(Vector3.zero);
        bs.velocity = Vector3.zero;
        Debug.Log("Vel is zero slam");
    }

    public override void UpdateState(Boss1Script bs)
    {
        if (bs.cc.isGrounded && teleported)
        {
            Collider[] obj = Physics.OverlapSphere(bs.transform.position, 10f);
            Debug.Log("Number of collisions " + obj.Length);
            foreach (Collider c in obj)
            {
                if(c.TryGetComponent(out HealthScript hs))
                {
                    hs.TakeDamage(Vector3.Distance(bs.transform.position, bs.player.position));
                }
            }
            bs.ChangeState(bs.laserState);
        }
        if (!teleported && bs.velocity.y < 0)
        {
            teleported = true;
            //bs.SetPosition(bs.player.position);
            Vector3 jumpDir = bs.player.position - bs.transform.position;
            float height = jumpDir.y;
            jumpDir -= Vector3.up * jumpDir.y;
            bs.velocity = jumpDir * Mathf.Sqrt(bs.accelerationDueToGravity / (2 * height));
        }
    }
}
