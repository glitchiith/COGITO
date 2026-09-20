namespace Nikil.Chakradhari
{
using UnityEngine;

public class IdleStateEnter : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.TryGetComponent(out Boss1BodyScript bsb1))
        {
                Debug.Log("Rolling towards player");
                bsb1.ApplyIdleEnd();
        }
        //animator.enabled = false;
    }
}
}
