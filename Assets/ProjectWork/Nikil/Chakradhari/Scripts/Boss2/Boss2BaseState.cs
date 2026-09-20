namespace Nikil.Chakradhari
{
public enum Boss2State
{
    Idle = 0,
    Spin,
    Teleport,
    Dash,
    Chasing,
    Still,
    Dying
 }

public abstract class BaseBoss2State
{
    public Boss2State state
    {
        get;
        protected set;
    }
    virtual public void EnterState(Boss2Script bs)
    {
        bs.currentState = this;
    }
    abstract public void UpdateState(Boss2Script bs);
    abstract public void ExitState(Boss2Script bs);
}
}
