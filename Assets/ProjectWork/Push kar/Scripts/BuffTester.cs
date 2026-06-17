using UnityEngine;

public class BuffTester : MonoBehaviour
{
    [SerializeField] private Buff testBuff;
    [SerializeField] private BuffManager buffManager;
    [SerializeField] private PlayerStats playerStats;

    private void Start()
    {
        Debug.Log("===== BEFORE BUFF =====");
        PrintStats();

        buffManager.AddBuff(testBuff);

        Debug.Log("===== AFTER BUFF =====");
        PrintStats();

        Invoke(nameof(PrintStatsAfterExpiry), 6f);
    }

    private void PrintStats()
    {
        Debug.Log($"Speed: {playerStats.GetCurrentStat(StatType.Speed)}");
        Debug.Log($"Strength: {playerStats.GetCurrentStat(StatType.Strength)}");
        Debug.Log($"Health: {playerStats.GetCurrentStat(StatType.Health)}");
        Debug.Log($"Defense: {playerStats.GetCurrentStat(StatType.Defense)}");
    }

    private void PrintStatsAfterExpiry()
    {
        Debug.Log("===== AFTER EXPIRY =====");
        PrintStats();
    }
}