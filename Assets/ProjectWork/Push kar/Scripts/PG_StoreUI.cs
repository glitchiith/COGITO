using System.Collections.Generic;
using UnityEngine;

public class PG_StoreUI : MonoBehaviour
{
    [Header("Buffs (permanent and temporary, random)")]
    public Buff[] permanentBuffs;

    [Header("Consumables (fixed)")]
    public Consumable[] consumables;

    [Header("Throwables (random)")]
    public ThrowableData[] throwables;

    [Header("UI — 7 cards total")]
    public BuffCardUI[] consumableCards;   // 1-2 cards
    public BuffCardUI[] buffCards;         // 3 cards
    public BuffCardUI[] throwableCards;    // 1-2 cards

    [Header("References")]
    public PlayerScript playerScript;

    [Header("Costs")]
    public int rerollCost = 10;

    // runtime tracking
    private Buff[] displayBuffs;
    private ThrowableData[] displayThrowables;
    private Consumable[] displayConsumables;
    private ShopZone currentShop;
    private bool stockAssigned;

    void Awake()
    {
        ResolvePlayer();
        displayBuffs = new Buff[buffCards != null ? buffCards.Length : 0];
        displayThrowables = new ThrowableData[throwableCards != null ? throwableCards.Length : 0];
        displayConsumables = new Consumable[consumableCards != null ? consumableCards.Length : 0];
    }

    private bool ResolvePlayer()
    {
        if (playerScript == null)
            playerScript = FindFirstObjectByType<PlayerScript>();

        if (playerScript != null)
            return true;

        Debug.LogWarning("[Shop] Could not find the active PlayerScript.", this);
        return false;
    }

    // ================================
    // ASSIGN ALL SLOTS
    // ================================

    public void AssignBuffs()
    {
        if (!ResolvePlayer())
            return;

        Debug.Log("[Shop] Assigning shop...");

        AssignConsumableSlots();
        AssignBuffSlots();
        AssignThrowableSlots();
        stockAssigned = true;
    }

    public void EnsureStockAssigned()
    {
        if (!stockAssigned)
            AssignBuffs();
    }

    // ---- Consumables (fixed, no randomness) ----
    private void AssignConsumableSlots()
    {
        for (int i = 0; i < consumableCards.Length; i++)
        {
            if (i >= consumables.Length) break;

            displayConsumables[i] = consumables[i];
            consumableCards[i].SetConsumable(consumables[i]);

            int index = i;
            consumableCards[i].buyButton.onClick.RemoveAllListeners();
            consumableCards[i].buyButton.onClick.AddListener(
                () => ConsumableButtonClicked(index)
            );
        }
    }

    // ---- Permanent Buffs (random) ----
    private void AssignBuffSlots()
    {
        for (int i = 0; i < buffCards.Length; i++)
        {
            displayBuffs[i] = null;
            AssignSingleBuff(i);

            int index = i;
            buffCards[i].buyButton.onClick.RemoveAllListeners();
            buffCards[i].buyButton.onClick.AddListener(
                () => BuffButtonClicked(index)
            );
        }
    }

    // ---- Throwables (random) ----
    private void AssignThrowableSlots()
    {
        for (int i = 0; i < throwableCards.Length; i++)
        {
            displayThrowables[i] = null;
            AssignSingleThrowable(i);

            int index = i;
            throwableCards[i].buyButton.onClick.RemoveAllListeners();
            throwableCards[i].buyButton.onClick.AddListener(
                () => ThrowableButtonClicked(index)
            );
        }
    }

    // ================================
    // RANDOM PICKERS
    // ================================

    private void AssignSingleBuff(int slot)
    {
        List<Buff> available = new();
        foreach (Buff candidate in permanentBuffs)
        {
            if (candidate == null ||
                (candidate.BuffType == BuffType.Permanent &&
                 playerScript.buffManager.GetPermanentBuffs().Count >= BuffManager.MaxPermanentBuffs))
                continue;

            bool duplicate = false;
            for (int i = 0; i < displayBuffs.Length; i++)
            {
                if (i == slot) continue;
                if (displayBuffs[i] == candidate)
                {
                    duplicate = true;
                    break;
                }
            }
            if (!duplicate && !available.Contains(candidate))
                available.Add(candidate);
        }

        Buff selected = available.Count > 0 ? available[Random.Range(0, available.Count)] : null;
        displayBuffs[slot] = selected;
        buffCards[slot].SetBuff(selected);
        buffCards[slot].buyButton.interactable = selected != null;
    }

    private void AssignSingleThrowable(int slot)
    {
        int attempts = 0;

        while (attempts < 100)
        {
            attempts++;

            ThrowableData candidate = throwables[
                Random.Range(0, throwables.Length)
            ];

            // skip duplicates
            bool duplicate = false;
            for (int i = 0; i < displayThrowables.Length; i++)
            {
                if (i == slot) continue;
                if (displayThrowables[i] == candidate)
                {
                    duplicate = true;
                    break;
                }
            }
            if (duplicate) continue;

            displayThrowables[slot] = candidate;
            throwableCards[slot].SetThrowable(
                candidate, 
                candidate.ShopQuantity
            );
            return;
        }

        Debug.LogWarning("[Shop] No valid throwable for slot " + slot);
    }

    // ================================
    // BUY BUTTONS
    // ================================

    public void ConsumableButtonClicked(int index)
    {
        Consumable consumable = displayConsumables[index];
        if (consumable == null) return;

        if (!playerScript.resourceManager.CanAfford(consumable.Cost))
        {
            Debug.Log("[Shop] Not enough scrap!");
            return;
        }

        if (!playerScript.hotbarManager.AddConsumable(consumable, 1))
            return;

        playerScript.resourceManager.SpendScrap(consumable.Cost);
        AudioManager.instance?.PlaySFX("Shop Buy");
        playerScript.UpdateUI();

        Debug.Log($"[Shop] Bought {consumable.ConsumableName}");
    }

    public void BuffButtonClicked(int index)
    {
        Buff buff = displayBuffs[index];
        if (buff == null) return;

        if (!playerScript.resourceManager.CanAfford(buff.Cost))
        {
            Debug.Log("[Shop] Not enough scrap!");
            return;
        }

        bool added = playerScript.buffManager.AddBuff(buff);
        if (!added) return;

        playerScript.resourceManager.SpendScrap(buff.Cost);

        AudioManager.instance.PlaySFX("Shop Buy");

        playerScript.UpdateUI();

        // Reroll the purchased slot. Once the fourth permanent buff is bought,
        // replace any other permanent offers already visible in this shop.
        displayBuffs[index] = null;
        if (buff.BuffType == BuffType.Permanent &&
            playerScript.buffManager.GetPermanentBuffs().Count >= BuffManager.MaxPermanentBuffs)
        {
            for (int i = 0; i < displayBuffs.Length; i++)
            {
                if (displayBuffs[i] != null && displayBuffs[i].BuffType == BuffType.Permanent)
                    displayBuffs[i] = null;
            }

            for (int i = 0; i < displayBuffs.Length; i++)
            {
                if (displayBuffs[i] == null)
                    AssignSingleBuff(i);
            }
            return;
        }

        AssignSingleBuff(index);
    }

    public void ThrowableButtonClicked(int index)
    {
        ThrowableData throwable = displayThrowables[index];
        if (throwable == null) return;

        if (!playerScript.resourceManager.CanAfford(throwable.Cost))
        {
            Debug.Log("[Shop] Not enough scrap!");
            return;
        }

        if (!playerScript.hotbarManager.AddThrowable(throwable, throwable.ShopQuantity))
            return;

        playerScript.resourceManager.SpendScrap(throwable.Cost);
        AudioManager.instance?.PlaySFX("Shop Buy");
        playerScript.UpdateUI();

        Debug.Log($"[Shop] Bought {throwable.ShopQuantity}x {throwable.ThrowableName}");
    }

    // ================================
    // SHOP CONTROL
    // ================================

    public void OpenShop(ShopZone shop)
    {
        if (currentShop != shop)
        {
            currentShop = shop;
            stockAssigned = false;
        }

        StoreUI(true);
    }

    public void StoreUI(bool show)
    {
        ScoreManager.Instance?.SetShopOpen(show);

        if (gameObject.activeSelf == show)
        {
            if (show) EnsureStockAssigned();
            return;
        }

        UIController controller = UIController.getInstance();
        if (controller != null && controller.storeUiScript == this)
        {
            controller.SetUI(show ? (int)UIState.store : (int)UIState.player);
            return;
        }

        gameObject.SetActive(show);
        if (show) EnsureStockAssigned();
    }

    private void OnDisable()
    {
        ScoreManager.Instance?.SetShopOpen(false);
    }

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
            displayBuffs[i] = null;

        for (int i = 0; i < displayThrowables.Length; i++)
            displayThrowables[i] = null;

        AssignBuffs();
    }

}
