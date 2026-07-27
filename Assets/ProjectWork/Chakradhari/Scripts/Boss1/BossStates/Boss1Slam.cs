

using UnityEngine;

public class Boss1Slam : BaseBoss1State
{
    bool teleported = true;
    public Boss1Slam()
    {
        state = Boss1State.Slam;
    }
    bool slamed = false;
    public override void EnterState(Boss1Script bs)
    {
        teleported = false;
        base.EnterState(bs);
        bs.AddUpwardImpulse(bs.slamUpwardVelocity);
        slamed = true;
        bs.SetVelocity(Vector3.zero);
    }
    public override void ExitState(Boss1Script bs)
    {
        slamed = false;
    }

    public override void UpdateState(Boss1Script bs)
    {
        if (bs.cc.isGrounded && slamed)
        {
            Collider[] obj = Physics.OverlapSphere(bs.transform.position, 10f);
            Debug.Log("Number of collisions " + obj.Length);
            bs.SetVelocity(Vector3.zero);
            bs.ChangeState(bs.laserState);
        }
        if (!teleported)
        {
            if (bs.velocity.y < 0)
            {
                teleported = true;
                //bs.SetPosition(bs.player.position);
                Vector3 jumpDir = bs.player.position - bs.transform.position;
                float height = jumpDir.y;
                jumpDir -= Vector3.up * jumpDir.y;
                bs.velocity = jumpDir*Mathf.Sqrt(bs.accelerationDueToGravity/(2*height));
            }
        }
    }
}
