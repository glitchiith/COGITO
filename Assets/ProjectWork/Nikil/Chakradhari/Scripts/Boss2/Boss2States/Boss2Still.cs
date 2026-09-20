namespace Nikil.Chakradhari
{
using UnityEngine;

public class Boss2Still : BaseBoss2State
{
    public Boss2Still()
    {
        state = Boss2State.Still;
    }
    float timer = 0f;
    public override void EnterState(Boss2Script bs)
    {
        bs.SetVelocity(Vector3.zero);
        base.EnterState(bs);
    }
    public override void UpdateState(Boss2Script bs)
    {
        timer += Time.deltaTime;
        bs.MoveBoss();
    }
    public override void ExitState(Boss2Script bs)
    {
        timer = 0f;
    }
}
}
