using UnityEngine;

public class Slamend : StateMachineBehaviour
{
    public Boss1Script bs;
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        bs.ChangeState(bs.chasingState);
    }
}
