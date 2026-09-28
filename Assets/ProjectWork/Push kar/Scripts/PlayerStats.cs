using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public const float MaximumSpeed = 30f;

    [SerializeField] private BuffManager buffManager;

    private Dictionary<StatType, float> baseStats;

    private void Awake()
    {
        PlayerScript player = GetComponent<PlayerScript>();
        HealthScript health = GetComponent<HealthScript>();
        baseStats = new Dictionary<StatType, float>()
        {
            { StatType.Speed, player != null ? player.normalSpeed : 20f },
            { StatType.Strength, player != null ? player.normalPunchDamage : 10f },
            { StatType.Health, health != null ? health.normalHealth : 100f },
            { StatType.Defense, 15f }
        };
    }

    // -----------------------------
    // Base Stats
    // -----------------------------

    public float GetBaseStat(StatType stat)
    {
        if (!baseStats.ContainsKey(stat))
            return 0f;

        return baseStats[stat];
    }

    public void SetBaseStat(StatType stat, float value)
    {
        if (!baseStats.ContainsKey(stat))
            return;

        baseStats[stat] = value;
    }

    public void ModifyBaseStat(StatType stat, float amount)
    {
        if (!baseStats.ContainsKey(stat))
            return;

        baseStats[stat] += amount;
    }

    // -----------------------------
    // Final Stats (Base + Buffs)
    // -----------------------------

    public float GetCurrentStat(StatType stat)
    {
        float baseValue = GetBaseStat(stat);

        float flatBonus = 0f;
        float percentMultiplier = 1f;

        if (buffManager != null)
        {
            flatBonus = buffManager.GetFlatBonus(stat);
            percentMultiplier = buffManager.GetPercentMultiplier(stat);
        }

        float value = (baseValue + flatBonus) * percentMultiplier;
        return stat == StatType.Speed ? Mathf.Clamp(value, 0f, MaximumSpeed) : value;
    }

    // -----------------------------
    // Utility
    // -----------------------------

    public bool HasStat(StatType stat)
    {
        return baseStats.ContainsKey(stat);
    }

    public Dictionary<StatType, float> GetAllBaseStats()
    {
        return new Dictionary<StatType, float>(baseStats);
    }

    public Dictionary<StatType, float> GetAllCurrentStats()
    {
        Dictionary<StatType, float> currentStats = new();

        foreach (StatType stat in baseStats.Keys)
        {
            currentStats[stat] = GetCurrentStat(stat);
        }

        return currentStats;
    }
}
