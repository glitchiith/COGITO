using Unity.VisualScripting;
using UnityEngine;

public class Boss1Slam : BaseBoss1State
{
    bool teleported = true;
    bool damageApplied = false;
    float slamUpwardVelocity = 0f;
    float startAnimTimer = 0f;
    float animationTimer = 0f;
    public Boss1Slam()
    {
        state = Boss1State.Slam;
    }
    public override void EnterState(Boss1Script bs)
    {
        slamUpwardVelocity = (bs.maxSlamUpwardVelocity - bs.minSlamUpwardVelocity) * Random.value + bs.minSlamUpwardVelocity;
        teleported = false;
        damageApplied = false;
        startAnimTimer = 0f;
        bs.bodyAnim.SetTrigger("StartJump");
        base.EnterState(bs);
        bs.AddUpwardImpulse(slamUpwardVelocity);
        bs.SetVelocity(Vector3.zero);
    }
    public override void ExitState(Boss1Script bs)
    {
        teleported = false;
        //bs.SetVelocity(Vector3.zero);
        bs.velocity = Vector3.zero;

        //Debug.Log("Vel is zero slam");
    }

    public override void UpdateState(Boss1Script bs)
    {
        if (bs.cc.isGrounded && teleported && !damageApplied)
        {
            Collider[] obj = Physics.OverlapSphere(bs.transform.position, 10f);
            //Debug.Log("Number of collisions " + obj.Length);
            damageApplied = true;
            foreach (Collider c in obj)
            {
                if (c.TryGetComponent(out HealthScript hs))
                {
                    hs.TakeDamage(Vector3.Distance(bs.transform.position, bs.player.position), true);
                    if (c.TryGetComponent(out PlayerScript ps))
                    {
                        ps.applyRecoil(bs.player.position - bs.transform.position, bs.slamForce);
                    }
                }
                if (c.TryGetComponent(out Rigidbody rb))
                {
                    rb.AddExplosionForce(bs.slamForce, bs.transform.position - bs.transform.position.y * Vector3.up, bs.slamRadius, bs.upwardsModifier, ForceMode.Force);
                }
            }
        }
        if (!teleported && bs.velocity.y < 0)
        {
            //Debug.Log("Anim timer" + startAnimTimer);
            teleported = true;
            //bs.SetPosition(bs.player.position);
            Vector3 jumpDir = bs.player.position - bs.transform.position;
            float height = jumpDir.y;
            jumpDir -= Vector3.up * jumpDir.y;
            bs.velocity = jumpDir * Mathf.Sqrt(bs.accelerationDueToGravity / (2 * height));
            startAnimTimer = Mathf.Sqrt(-2 * bs.transform.position.y / bs.accelerationDueToGravity) - 0.14f;
            //Debug.Log("Anim timer" + startAnimTimer);
        }
        if (startAnimTimer > 0)
        {
            //Debug.Log("Anim timer" + startAnimTimer);
            startAnimTimer -= Time.deltaTime;
            if (startAnimTimer < 0)
            {
                //Debug.Log("Activated anim");
                bs.bodyAnim.enabled = true;
                animationTimer = 0.14f;
            }
        }else if(animationTimer > 0f)
        {
            animationTimer -= Time.deltaTime;
            if(animationTimer < 0f)
            {
                bs.ChangeState(bs.chasingState);
            }
        }
        
    }
}
