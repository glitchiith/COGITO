using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    private const int TEMPORARY_BUFF_SLOTS = 3;
    private const int MAX_PERMANENT_BUFFS = 3;
    private const int MAX_ACTIVE_TEMPORARY_BUFFS = 5;
    private readonly List<Buff> permanentBuffs = new();
    private readonly Buff[] storedTemporaryBuffs = new Buff[TEMPORARY_BUFF_SLOTS];
    private readonly List<ActiveBuff> temporaryBuffs = new();
    public event System.Action OnPermanentBuffsChanged;
    public event System.Action OnStoredTemporaryBuffsChanged;
    public event System.Action OnActiveTemporaryBuffsChanged;


    public bool AddBuff(Buff buff)
    {
        if (buff.BuffType == BuffType.Permanent)
        {
            if (permanentBuffs.Contains(buff))
            {
                Debug.Log("Already own this buff.");
                return false;
            }
            if(permanentBuffs.Count >= MAX_PERMANENT_BUFFS)
            {
                Debug.Log("No permanent buff slots available.");
                return false;
            }

            permanentBuffs.Add(buff);
            Debug.Log($"[BuffManager] Permanent buff added: {buff.BuffName}");
            OnPermanentBuffsChanged?.Invoke();
            return true;
        }

        for (int i = 0; i < storedTemporaryBuffs.Length; i++)
        {
            if (storedTemporaryBuffs[i] == null)
            {
                storedTemporaryBuffs[i] = buff;

                Debug.Log(
                    $"[BuffManager] Stored temporary buff: {buff.BuffName} in slot {i + 1}"
                );
                OnStoredTemporaryBuffsChanged?.Invoke();
                return true;
            }
        }

        Debug.Log("[BuffManager] No empty temporary buff slots available.");

        return false;
    }

    public bool ActivateStoredBuff(int slot)
    {
        if (slot < 0 || slot >= storedTemporaryBuffs.Length)
        {
            return false;
        }

        if (temporaryBuffs.Count >= MAX_ACTIVE_TEMPORARY_BUFFS)
        {
            Debug.Log("[BuffManager] Maximum number of active temporary buffs reached.");
            return false;
        }

        Buff buff = storedTemporaryBuffs[slot];

        if (buff == null)
        {
            return false;
        }

        storedTemporaryBuffs[slot] = null;
        OnStoredTemporaryBuffsChanged?.Invoke();

        temporaryBuffs.Add(new ActiveBuff(buff));
        OnActiveTemporaryBuffsChanged?.Invoke();

        Debug.Log(
            $"[BuffManager] Activated buff: {buff.BuffName} ({buff.Duration}s)"
        );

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

    public bool RemoveStoredBuff(int slot)
    {
        if (slot < 0 || slot >= storedTemporaryBuffs.Length)
        {
            return false;
        }

        if (storedTemporaryBuffs[slot] == null)
        {
            return false;
        }

        storedTemporaryBuffs[slot] = null;
        OnStoredTemporaryBuffsChanged?.Invoke();

        return true;
    }

    public Buff GetStoredBuff(int slot)
    {
        if (slot < 0 || slot >= storedTemporaryBuffs.Length)
        {
            return null;
        }

        return storedTemporaryBuffs[slot];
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
                    totalPercent += modifier.Value;
                }
            }
        }

        return 1f + totalPercent / 100f;
    }

    public IReadOnlyList<Buff> GetPermanentBuffs()
    {
        return permanentBuffs;
    }

    public IReadOnlyList<ActiveBuff> GetTemporaryBuffs()
    {
        return temporaryBuffs;
    }

    public IReadOnlyList<Buff> GetStoredTemporaryBuffs()
    {
        return storedTemporaryBuffs;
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

        Debug.Log("===== Stored Temporary Buffs =====");

        for (int i = 0; i < storedTemporaryBuffs.Length; i++)
        {
            string buffName =
                storedTemporaryBuffs[i] == null
                ? "Empty"
                : storedTemporaryBuffs[i].BuffName;

            Debug.Log($"Slot {i + 1}: {buffName}");
        }

        Debug.Log("===== Active Temporary Buffs =====");

        foreach (ActiveBuff buff in temporaryBuffs)
        {
            Debug.Log(
                $"{buff.Buff.BuffName} ({buff.RemainingTime:F1}s)"
            );
        }
    }

    // [SerializeField] private Buff testPermBuff;

    // [ContextMenu("Test Add Permanent Buff")]
    // public void TestAddPermanentBuff()
    // {
    //     AddBuff(testPermBuff);
    // }

    // [ContextMenu("Test Remove Permanent Buff")]
    // public void TestRemovePermanentBuff()
    // {
    //     RemovePermanentBuff(testPermBuff);
    // }

    [SerializeField] private Buff testTemporaryBuff;

    [ContextMenu("Test Add Temporary Buff")]
    public void TestAddTemporaryBuff()
    {
        AddBuff(testTemporaryBuff);
    }

    [ContextMenu("Test Activate Temporary Buff")]
    public void TestActivateTemporaryBuff()
    {
        ActivateStoredBuff(0);
    }
}