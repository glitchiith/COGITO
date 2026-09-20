namespace Nikil.Chakradhari
{
public enum PlayerState
{
    NormalMoving = 0,
    stall = 1,
    punch = 2
}
public abstract class BasePlayerState
{
    public PlayerState state
    {
        get;
        protected set;
    }
    virtual public void EnterState(PlayerScript ps)
    {
        ps.currentState = this;
    }
    abstract public void UpdateState(PlayerScript ps);
    abstract public void ExitState(PlayerScript ps);
}
}
