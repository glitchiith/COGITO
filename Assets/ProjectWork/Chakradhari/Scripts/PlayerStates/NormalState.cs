using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class NormalState : BasePlayerState
{
    public NormalState()
    {
        this.state = PlayerState.NormalMoving;
    }
    public override void EnterState(PlayerScript ps)
    {
        base.EnterState(ps);
    }
    public override void UpdateState(PlayerScript ps)
    {
        //ps.transform.RotateAround(ps.transform.position, ps.transform.up, ps.turnSpeed*ps.moveInput.x*Time.deltaTime);
        ps.velocity = ps._speed * (ps.forwardDir * ps.moveInput.y + ps.rightDir * ps.moveInput.x) + ps.velocity.y * ps.transform.up;
        if (ps._speed > 0.01f)
        {
            ps.transform.rotation = Quaternion.RotateTowards(
                to: Quaternion.LookRotation(ps.velocity, ps.transform.up),
                from: ps.transform.rotation,
                maxDegreesDelta: ps.maxTurnSpeed * Time.deltaTime
            );
        }
        else if (ps._speed < 0.01f)
        {
            ps.transform.rotation = Quaternion.LookRotation(ps.forwardDir, Vector3.up);
        }
        if (!ps.cc.isGrounded)
        {
            ps.velocity -= 9.8f * Time.deltaTime * ps.transform.up;
        }
        else
        {
            ps.velocity.y = -0.1f;
        }
        if (ps.jump)
        {
            ps.velocity.y += ps.jumpSpeed;
            ps.jump = false;
        }
        ps.cc.Move(Time.deltaTime * ps.velocity);
    }
    public override void ExitState(PlayerScript ps)
    {
    }
}