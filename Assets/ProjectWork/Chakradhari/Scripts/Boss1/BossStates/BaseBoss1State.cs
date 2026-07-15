using UnityEngine;
public abstract class BaseBoss1State
{
    virtual public void EnterState(Boss1Script bs)
    {
        bs.currentState = this;   
    }
    abstract public void UpdateState(Boss1Script bs);
    abstract public void ExitState(Boss1Script bs);
}
