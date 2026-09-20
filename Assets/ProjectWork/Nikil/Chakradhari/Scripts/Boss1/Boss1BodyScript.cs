namespace Nikil.Chakradhari
{
using System;
using UnityEngine;

public class Boss1BodyScript : MonoBehaviour
{
    public Boss1Script bs;
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(10f, true);
        }
    }
    // public void SetPlayerAsDestination()
    // {
    //     if (bs.currentState.state == Boss1State.Roll)
    //     {
    //         bs.SetPlayerAsDestination();
    //     }
    // }
    // public void EndSlam()
    // {
    //     bs.ChangeState(bs.chasingState);
    // }
    public void ApplyIdleEnd()
    {
        if (bs.currentState.state == Boss1State.Roll)
        {
            bs.SetPlayerAsDestination();
            bs.bodyAnim.enabled = false;
        }
        else if (bs.currentState.state == Boss1State.Slam)
        {
            if (!bs.cc.isGrounded)
            {
                Debug.Log("Slam not completed");
                bs.bodyAnim.enabled = false;
            }
            else
            {
                Debug.Log("Slam completed so not stopping anim");
            }
        }
    }
    public void ChangeState()
    {
        bs.ChangeState(bs.chasingState);
    }
}
}
