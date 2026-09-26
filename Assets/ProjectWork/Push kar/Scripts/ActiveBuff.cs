public class ActiveBuff
{
    public Buff Buff { get; private set; }

    public float RemainingTime { get; set; }
    public bool ScoreAwarded { get; set; }
    public float DamageDealt { get; set; }
    public float DamagePrevented { get; set; }
    public float DistanceTravelled { get; set; }
    public float HealthRestored { get; set; }

    public ActiveBuff(Buff buff)
    {
        Buff = buff;
        RemainingTime = buff.Duration;
    }
}
