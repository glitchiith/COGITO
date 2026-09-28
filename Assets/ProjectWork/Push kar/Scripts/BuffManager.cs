using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    private const int MAX_PERMANENT_BUFFS = 3;
    private const int MAX_ACTIVE_TEMPORARY_BUFFS = 5;
    private readonly List<Buff> permanentBuffs = new();
    private readonly List<ActiveBuff> temporaryBuffs = new();
    private Vector3 lastPosition;
    private bool hasLastPosition;
    public event System.Action OnPermanentBuffsChanged;
    public event System.Action OnActiveTemporaryBuffsChanged;
    
    public HotbarManager hotbarManager;

    public bool AddBuff(Buff buff)
    {
        if (buff == null)
        {
            return false;
        }

        if (buff.BuffType != BuffType.Permanent)
        {
            return hotbarManager != null && hotbarManager.AddTemporaryBuff(buff);
        }

        if (permanentBuffs.Contains(buff))
        {
            Debug.Log("Already own this buff.");
            return false;
        }

        if (permanentBuffs.Count >= MAX_PERMANENT_BUFFS)
        {
            Debug.Log("No permanent buff slots available.");
            return false;
        }

        permanentBuffs.Add(buff);

        Debug.Log(
            $"[BuffManager] Permanent buff added: {buff.BuffName}"
        );

        OnPermanentBuffsChanged?.Invoke();

        return true;
    }


    public void RemovePermanentBuff(Buff buff)
    {
        if (permanentBuffs.Remove(buff))
        {
            Debug.Log($"[BuffManager] Permanent buff removed: {buff.BuffName}");
            OnPermanentBuffsChanged?.Invoke();
        }
    }

    public bool ActivateTemporaryBuff(Buff buff)
    {
        if (buff == null)
        {
            return false;
        }

        if (buff.InstantHeal > 0f)
        {
            HealthScript health = GetComponent<HealthScript>();
            if (health == null)
                return false;

            float restored = health.Heal(buff.InstantHeal);
            if (restored <= 0f)
                return false;

            if (restored >= 15f)
                ScoreManager.Instance?.AddMultiplier(0.04f);
            return true;
        }

        if (temporaryBuffs.Count >= MAX_ACTIVE_TEMPORARY_BUFFS)
        {
            Debug.Log(
                "[BuffManager] Maximum number of active temporary buffs reached."
            );

            return false;
        }

        temporaryBuffs.Add(new ActiveBuff(buff));

        Debug.Log(
            $"[BuffManager] Activated buff: {buff.BuffName} ({buff.Duration}s)"
        );

        OnActiveTemporaryBuffsChanged?.Invoke();

        return true;
    }



    public void ResetRun()
    {
        Debug.Log(
            $"[BuffManager] Clearing {temporaryBuffs.Count} active temporary buffs."
        );

        temporaryBuffs.Clear();
        OnActiveTemporaryBuffsChanged?.Invoke();
    }

    public bool UpdateTemporaryBuffs()
    {
        if (hasLastPosition)
        {
            float distance = Vector3.Distance(lastPosition, transform.position);
            // Room transitions teleport the player; they are not speed-buff use.
            if (distance < 5f)
            {
                foreach (ActiveBuff activeBuff in temporaryBuffs)
                    activeBuff.DistanceTravelled += distance;
            }
        }
        lastPosition = transform.position;
        hasLastPosition = true;

        int expired = 0;
        for (int i = temporaryBuffs.Count - 1; i >= 0; i--)
        {
            temporaryBuffs[i].RemainingTime -= Time.deltaTime;

            if (temporaryBuffs[i].RemainingTime <= 0f)
            {
                expired++;
                Debug.Log(
                    $"[BuffManager] Buff expired: {temporaryBuffs[i].Buff.BuffName}"
                );

                temporaryBuffs.RemoveAt(i);
            }
        }
        if (expired > 0)
        {
            OnActiveTemporaryBuffsChanged?.Invoke();
            return true;
        }
        else
        {
            return false;
        }
    }

    public void RecordDamageDealt(float damage)
    {
        if (damage <= 0f)
            return;

        foreach (ActiveBuff activeBuff in temporaryBuffs)
        {
            if (!HasModifier(activeBuff.Buff, StatType.Strength))
                continue;

            activeBuff.DamageDealt += damage;
            if (activeBuff.DamageDealt >= 20f)
                ScoreManager.Instance?.RegisterEffectiveBuffUse(activeBuff);
        }
    }

    public void RecordPreventedDamage(float damage)
    {
        if (damage <= 0f)
            return;

        foreach (ActiveBuff activeBuff in temporaryBuffs)
        {
            if (!HasModifier(activeBuff.Buff, StatType.Defense))
                continue;

            activeBuff.DamagePrevented += damage;
            if (activeBuff.DamagePrevented >= 10f)
                ScoreManager.Instance?.RegisterEffectiveBuffUse(activeBuff);
        }
    }

    public void RecordHealing(float restored)
    {
        if (restored <= 0f)
            return;

        foreach (ActiveBuff activeBuff in temporaryBuffs)
        {
            if (!HasModifier(activeBuff.Buff, StatType.Health))
                continue;

            activeBuff.HealthRestored += restored;
            if (activeBuff.HealthRestored >= 15f)
                ScoreManager.Instance?.RegisterEffectiveBuffUse(activeBuff);
        }
    }

    public void RecordRoomClear()
    {
        foreach (ActiveBuff activeBuff in temporaryBuffs)
        {
            if (HasModifier(activeBuff.Buff, StatType.Speed)
                && activeBuff.DistanceTravelled >= 10f)
                ScoreManager.Instance?.RegisterEffectiveBuffUse(activeBuff);
        }
    }

    private static bool HasModifier(Buff buff, StatType stat)
    {
        if (buff == null || buff.Modifiers == null)
            return false;

        foreach (StatModifier modifier in buff.Modifiers)
        {
            if (modifier.Stat == stat && modifier.Value > 0f)
                return true;
        }
        return false;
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
        float totalPercent = 0f;
        float temporaryHealthFactor = 1f;

        foreach (Buff buff in permanentBuffs)
        {
            foreach (StatModifier modifier in buff.Modifiers)
            {
                if (modifier.Stat == stat &&
                    modifier.ModifierType == ModifierType.Percent)
                {
                    totalPercent += modifier.Value;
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
                    if (stat == StatType.Health && modifier.Value < 0f)
                        temporaryHealthFactor *= Mathf.Max(0f, 1f + modifier.Value / 100f);
                    else
                        totalPercent += modifier.Value;
                }
            }
        }

        return (1f + totalPercent / 100f) * temporaryHealthFactor;
    }

    public IReadOnlyList<Buff> GetPermanentBuffs()
    {
        return permanentBuffs;
    }

    public IReadOnlyList<ActiveBuff> GetTemporaryBuffs()
    {
        return temporaryBuffs;
    }

    public bool HasPermanentBuff(Buff buff)
    {
        return permanentBuffs.Contains(buff);
    }

    [ContextMenu("Print Buffs")]
    public void PrintBuffs()
    {
        Debug.Log("===== Permanent Buffs =====");

        foreach (Buff buff in permanentBuffs)
        {
            Debug.Log(buff.BuffName);
        }

        Debug.Log("===== Active Temporary Buffs =====");

        foreach (ActiveBuff buff in temporaryBuffs)
        {
            Debug.Log(
                $"{buff.Buff.BuffName} ({buff.RemainingTime:F1}s)"
            );
        }
    }


    // [SerializeField] private Buff testTemporaryBuff;

    // [ContextMenu("Test Add Temporary Buff")]
    // public void TestAddTemporaryBuff()
    // {
    //     AddBuff(testTemporaryBuff);
    // }

    // [ContextMenu("Test Activate Temporary Buff")]
    // public void TestActivateTemporaryBuff()
    // {
    //     ActivateStoredBuff(0);
    // }
}
