using UnityEngine;
using UnityEngine.UI;

public class PG_StoreUI : MonoBehaviour
{
    [Header("Available Buffs")]
    public Buff[] buffs;

    private Buff[] displayBuffs = new Buff[3];

    [Header("UI")]
    public Text[] buffButtonText;

    [Header("References")]
    public PlayerScript playerScript;

    public void BuffButtonClicked(int index)
    {

        Debug.Log("Button " + index + " clicked");
        Buff buff = displayBuffs[index];

        if (buff == null)
            return;

        // if (!playerScript.resourceManager.CanAfford(buff.Cost))
        //     return;

        // playerScript.resourceManager.Spend(buff.Cost);

        bool added = playerScript.buffManager.AddBuff(buff);

        if (!added)
            return;

        playerScript.UpdateUI();

        AssignSingleBuff(index);
    }

    public void AssignBuffs()
    {
        for (int i = 0; i < displayBuffs.Length; i++)
        {
            AssignSingleBuff(i);
        }
    }

    private void AssignSingleBuff(int slot)
    {
        while (true)
        {
            Buff candidate = buffs[Random.Range(0, buffs.Length)];

            Debug.Log("Trying " + candidate.BuffName);

            // Don't show permanent buffs already owned
            if (candidate.BuffType == BuffType.Permanent &&
                playerScript.buffManager.HasPermanentBuff(candidate))
            {
                Debug.Log("Already owned. Trying again...");
                continue;
            }

            // Don't show duplicate buffs in the shop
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
            {
                Debug.Log("Already in the shop. Trying again...");
                continue;
            }

            displayBuffs[slot] = candidate;
            buffButtonText[slot].text = candidate.BuffName;

            Debug.Log("Assigned " + candidate.BuffName + " to slot " + slot);

            return;
        }
    }

    public void StoreUI(bool show)
    {
        playerScript.SetInputActive(!show);
        gameObject.SetActive(show);

        if (show)
        {
            AssignBuffs();
        }
    }

    public void Reroll()
    {
        // if (!playerScript.resourceManager.CanAfford(rerollCost))
        //     return;

        // playerScript.resourceManager.Spend(rerollCost);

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