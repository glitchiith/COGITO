namespace Nikil.Chakradhari
{
public enum Boss1State
{
    Idle = 0,
    Roll,
    Laser,
    Chase,
    Slam
 }

public abstract class BaseBoss1State
{
    public Boss1State state
    {
        get;
        protected set;
    }
    virtual public void EnterState(Boss1Script bs)
    {
        bs.currentState = this;
    }
    abstract public void UpdateState(Boss1Script bs);
    abstract public void ExitState(Boss1Script bs);
}
}
