using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    private readonly List<Buff> permanentBuffs = new();
    private readonly List<ActiveBuff> temporaryBuffs = new();

    private void Update()
    {
        UpdateTemporaryBuffs();
    }

    public void AddBuff(Buff buff)
    {
        if (buff.BuffType == BuffType.Permanent)
        {
            permanentBuffs.Add(buff);

            Debug.Log($"[BuffManager] Permanent buff added: {buff.BuffName}");
        }
        else
        {
            temporaryBuffs.Add(new ActiveBuff(buff));

            Debug.Log($"[BuffManager] Temporary buff added: {buff.BuffName} ({buff.Duration}s)");
        }
    }

    public void RemovePermanentBuff(Buff buff)
    {
        if (permanentBuffs.Remove(buff))
        {
            Debug.Log($"[BuffManager] Permanent buff removed: {buff.BuffName}");
        }
    }

    public void ResetRun()
    {
        Debug.Log($"[BuffManager] Clearing {temporaryBuffs.Count} temporary buffs.");

        temporaryBuffs.Clear();
    }

    private void UpdateTemporaryBuffs()
    {
        for (int i = temporaryBuffs.Count - 1; i >= 0; i--)
        {
            temporaryBuffs[i].RemainingTime -= Time.deltaTime;

            if (temporaryBuffs[i].RemainingTime <= 0f)
            {
                Debug.Log(
                    $"[BuffManager] Buff expired: {temporaryBuffs[i].Buff.BuffName}"
                );

                temporaryBuffs.RemoveAt(i);
            }
        }
    }

    public float GetFlatBonus(StatType stat)
    {
        float total = 0f;

        foreach (Buff buff in permanentBuffs)
        {
            foreach (StatModifier modifier in buff.Modifiers)
            {
                if (modifier.Stat == stat &&
                    modifier.ModifierType == ModifierType.Flat)
                {
                    total += modifier.Value;
                }
            }
        }

        foreach (ActiveBuff activeBuff in temporaryBuffs)
        {
            foreach (StatModifier modifier in activeBuff.Buff.Modifiers)
            {
                if (modifier.Stat == stat &&
                    modifier.ModifierType == ModifierType.Flat)
                {
                    total += modifier.Value;
                }
            }
        }

        return total;
    }

    public float GetPercentMultiplier(StatType stat)
    {
        float multiplier = 1f;

        foreach (Buff buff in permanentBuffs)
        {
            foreach (StatModifier modifier in buff.Modifiers)
            {
                if (modifier.Stat == stat &&
                    modifier.ModifierType == ModifierType.Percent)
                {
                    multiplier *= (1f + modifier.Value / 100f);
                }
            }
        }

        foreach (ActiveBuff activeBuff in temporaryBuffs)
        {
            foreach (StatModifier modifier in activeBuff.Buff.Modifiers)
            {
                if (modifier.Stat == stat &&
                    modifier.ModifierType == ModifierType.Percent)
                {
                    multiplier *= (1f + modifier.Value / 100f);
                }
            }
        }

        return multiplier;
    }

    public IReadOnlyList<Buff> GetPermanentBuffs()
    {
        return permanentBuffs;
    }

    public IReadOnlyList<ActiveBuff> GetTemporaryBuffs()
    {
        return temporaryBuffs;
    }

    [ContextMenu("Print Active Buffs")]
    public void PrintActiveBuffs()
    {
        Debug.Log("===== Permanent Buffs =====");

        foreach (Buff buff in permanentBuffs)
        {
            Debug.Log(buff.BuffName);
        }

        Debug.Log("===== Temporary Buffs =====");

        foreach (ActiveBuff buff in temporaryBuffs)
        {
            Debug.Log(
                $"{buff.Buff.BuffName} ({buff.RemainingTime:F1}s)"
            );
        }
    }

    public bool HasPermanentBuff(Buff buff)
    {
        return permanentBuffs.Contains(buff);
    }
}