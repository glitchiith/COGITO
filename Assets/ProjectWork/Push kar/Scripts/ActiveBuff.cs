public class ActiveBuff
{
    public Buff Buff { get; private set; }

    public float RemainingTime { get; set; }

    public ActiveBuff(Buff buff)
    {
        Buff = buff;
        RemainingTime = buff.Duration;
    }
}