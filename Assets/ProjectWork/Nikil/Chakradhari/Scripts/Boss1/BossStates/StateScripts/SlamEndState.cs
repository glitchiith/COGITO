namespace Nikil.Chakradhari
{
using UnityEngine;

public class SlamEndState : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.TryGetComponent(out Boss1BodyScript bsb1))
        {
            Debug.Log("Changing state after slam");
            bsb1.ChangeState();
        }
    }
}
}
