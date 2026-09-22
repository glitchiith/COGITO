using UnityEngine;

public class PG_StoreUI : MonoBehaviour
{
    [Header("Available Buffs")]
    public Buff[] buffs;

    private Buff[] displayBuffs = new Buff[3];

    [Header("UI")]
    public BuffCardUI[] cards;

    [Header("References")]
    public PlayerScript playerScript;
    
    [Header("Costs")]
    public int rerollCost = 10; 
    public void BuffButtonClicked(int index)
    {
        Buff buff = displayBuffs[index];

        if (buff == null)
            return;

        if (!playerScript.resourceManager.CanAfford(buff.Cost))
        {
            Debug.Log("[Shop] Not enough scrap!");
            return;
        }

        playerScript.resourceManager.SpendScrap(buff.Cost);

        bool added = playerScript.buffManager.AddBuff(buff);

        if (!added)
            return;

        AudioManager.instance.PlaySFX("Shop Buy");

        playerScript.UpdateUI();

        // Clear the purchased slot before rerolling
        displayBuffs[index] = null;

        AssignSingleBuff(index);
    }

    public void AssignBuffs()
    {
        Debug.Log("Assigning shop...");

        for (int i = 0; i < displayBuffs.Length; i++)
        {
            displayBuffs[i] = null;
            AssignSingleBuff(i);

            int index = i;

            cards[i].buyButton.onClick.RemoveAllListeners();
            cards[i].buyButton.onClick.AddListener(() => BuffButtonClicked(index));

            Debug.Log($"Assigned listener to card {index}");
        }
    }

    private void AssignSingleBuff(int slot)
    {
        int attempts = 0;

        while (attempts < 100)
        {
            attempts++;

            Buff candidate = buffs[Random.Range(0, buffs.Length)];

            // Don't show owned permanent buffs
            if (candidate.BuffType == BuffType.Permanent &&
                playerScript.buffManager.HasPermanentBuff(candidate))
            {
                continue;
            }

            // Don't show duplicates
            bool duplicate = false;

            for (int i = 0; i < displayBuffs.Length; i++)
            {
                if (i == slot)
                    continue;

                if (displayBuffs[i] == candidate)
                {
                    duplicate = true;
                    break;
                }
            }

            if (duplicate)
                continue;

            displayBuffs[slot] = candidate;
            cards[slot].SetBuff(candidate);

            return;
        }

        Debug.LogWarning("No valid buff found for slot " + slot);
    }

    public void StoreUI(bool show)
    {
        //playerScript.SetInputActive(!show);
        gameObject.SetActive(show);

        if (show)
            AssignBuffs();
    }

    // In PG_StoreUI.cs
    public void CloseShop()
    {
        StoreUI(false);  
    }

    public void Reroll()
    {
        if (!playerScript.resourceManager.CanAfford(rerollCost))
        {
            Debug.Log("[Shop] Not enough scrap to reroll!");
            return;
        }

        playerScript.resourceManager.SpendScrap(rerollCost);

        for (int i = 0; i < displayBuffs.Length; i++)
        {
            displayBuffs[i] = null;
        }

        AssignBuffs();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
            StoreUI(true);
    }
}