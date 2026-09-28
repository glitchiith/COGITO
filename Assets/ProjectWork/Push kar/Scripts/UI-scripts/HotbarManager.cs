using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarManager : MonoBehaviour
{
    private const int HOTBAR_SLOTS = 5;

    [SerializeField] private BuffManager buffManager;
    [SerializeField] private PlayerScript playerScript;

    [SerializeField]
    private HotbarSlot[] slots = new HotbarSlot[HOTBAR_SLOTS];

    private int selectedSlot = 0;

    public int SelectedSlot => selectedSlot;

    // Events for Hotbar UI
    public event System.Action OnHotbarChanged;
    public event System.Action OnSelectedSlotChanged;


    private void Awake()
    {
        // Make sure all slots exist.
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new HotbarSlot();
            }
        }
    }

    // =========================
    // HOTBAR INPUT
    // =========================

    void OnHotbar1()
    {
        Debug.Log("[HotbarManager] Hotbar1 input received");
        SelectSlot(0);
    }

    void OnHotbar2()
    {
        Debug.Log("[HotbarManager] Hotbar2 input received");
        SelectSlot(1);
    }

    void OnHotbar3()
    {
        Debug.Log("[HotbarManager] Hotbar3 input received");
        SelectSlot(2);
    }

    void OnHotbar4()
    {
        Debug.Log("[HotbarManager] Hotbar4 input received");
        SelectSlot(3);
    }

    void OnHotbar5()
    {
        Debug.Log("[HotbarManager] Hotbar5 input received");
        SelectSlot(4);
    }

    void OnHotbarUse()
    {
        UseSelectedSlot();
    }

    void OnScroll(InputValue inputValue)
    {
        float scroll = inputValue.Get<float>();

        Debug.Log($"[HotbarManager] Scroll input received: {scroll}");

        if (scroll > 0f)
        {
            SelectNextSlot();
        }
        else if (scroll < 0f)
        {
            SelectPreviousSlot();
        }
    }


    // =========================
    // SLOT SELECTION
    // =========================

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slots.Length)
        {
            return;
        }

        if (selectedSlot == index)
        {
            return;
        }

        selectedSlot = index;

        Debug.Log(
            $"[HotbarManager] Selected slot: {selectedSlot + 1}"
        );

        OnSelectedSlotChanged?.Invoke();
    }

    private void SelectNextSlot()
    {
        selectedSlot++;

        if (selectedSlot >= slots.Length)
        {
            selectedSlot = 0;
        }

        Debug.Log(
            $"[HotbarManager] Selected slot: {selectedSlot + 1}"
        );

        OnSelectedSlotChanged?.Invoke();
    }

    private void SelectPreviousSlot()
    {
        selectedSlot--;

        if (selectedSlot < 0)
        {
            selectedSlot = slots.Length - 1;
        }

        Debug.Log(
            $"[HotbarManager] Selected slot: {selectedSlot + 1}"
        );

        OnSelectedSlotChanged?.Invoke();
    }


    // =========================
    // USING ITEMS
    // =========================

    private void UseSelectedSlot()
    {
        HotbarSlot slot = slots[selectedSlot];

        if (slot == null || slot.IsEmpty())
        {
            Debug.Log("[HotbarManager] Selected slot is empty.");
            return;
        }

        if (slot.ContainsTemporaryBuff())
        {
            UseTemporaryBuff(slot);
        }
        else if (slot.ContainsConsumable())
        {
            if (slot.consumable.IsThrowable)
            {
                Debug.Log(
                    $"[HotbarManager] {slot.consumable.ConsumableName} " +
                    "is throwable and cannot be used with F."
                );

                return;
            }

            UseConsumable(slot);
        }
    }

    private void UseTemporaryBuff(HotbarSlot slot)
    {
        Buff buff = slot.temporaryBuff;

        bool activated = buffManager.ActivateTemporaryBuff(buff);

        if (!activated)
        {
            // Buff was not consumed.
            // For example, the player may already have
            // the maximum number of active temporary buffs.
            return;
        }

        slot.Clear();

        Debug.Log(
            $"[HotbarManager] Used temporary buff: {buff.BuffName}"
        );

        // Tell the UI that the slot contents changed.
        OnHotbarChanged?.Invoke();
    }

    private void UseConsumable(HotbarSlot slot)
    {
        // 1. get the consumable
        Consumable consumable = slot.consumable;

        // 2. apply its effect
        consumable.Use(playerScript);

        // 3. decrease quantity
        slot.consumableQuantity--;

        Debug.Log($"[HotbarManager] Used {consumable.ConsumableName}. " +
                $"Remaining: {slot.consumableQuantity}");

        // 4. clear slot if empty
        if (slot.consumableQuantity <= 0)
            slot.Clear();

        OnHotbarChanged?.Invoke();
    }


    // =========================
    // SLOT ACCESS
    // =========================

    public HotbarSlot GetSlot(int index)
    {
        if (index < 0 || index >= slots.Length)
        {
            return null;
        }

        return slots[index];
    }


    // =========================
    // ADD / REMOVE ITEMS
    // =========================

    public bool AddTemporaryBuff(Buff buff)
    {
        if (buff == null)
        {
            return false;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].IsEmpty())
            {
                slots[i].temporaryBuff = buff;

                Debug.Log(
                    $"[HotbarManager] Added temporary buff " +
                    $"{buff.BuffName} to slot {i + 1}"
                );

                OnHotbarChanged?.Invoke();

                return true;
            }
        }

        Debug.Log("[HotbarManager] No empty hotbar slots.");

        return false;
    }

    public bool RemoveItem(int index)
    {
        if (index < 0 || index >= slots.Length)
        {
            return false;
        }

        if (slots[index].IsEmpty())
        {
            return false;
        }

        slots[index].Clear();

        Debug.Log(
            $"[HotbarManager] Cleared hotbar slot {index + 1}"
        );

        OnHotbarChanged?.Invoke();

        return true;
    }

    public bool AddConsumable(Consumable consumable, int quantity = 1)
    {
        // check if already in hotbar → stack it
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].consumable == consumable)
            {
                slots[i].consumableQuantity += quantity;
                OnHotbarChanged?.Invoke();
                return true;
            }
        }

        // otherwise find empty slot
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].IsEmpty())
            {
                slots[i].consumable = consumable;
                slots[i].consumableQuantity = quantity;
                OnHotbarChanged?.Invoke();
                return true;
            }
        }

        Debug.Log("[HotbarManager] No empty slots for consumable.");
        return false;
    }
    public bool AddThrowable(ThrowableData throwable, int quantity = 1)
    {
        if (throwable == null)
            return false;

        // check if already in hotbar → stack it
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].throwable == throwable)
            {
                slots[i].throwableQuantity += quantity;
                Debug.Log($"[HotbarManager] Stacked {throwable.ThrowableName}. " +
                        $"Total: {slots[i].throwableQuantity}");
                NotifyHotbarChanged();
                return true;
            }
        }

        // otherwise find empty slot
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].IsEmpty())
            {
                slots[i].throwable = throwable;
                slots[i].throwableQuantity = quantity;
                Debug.Log($"[HotbarManager] Added {throwable.ThrowableName} " +
                        $"to slot {i + 1}");
                NotifyHotbarChanged();
                return true;
            }
        }

        Debug.Log("[HotbarManager] No empty slots for throwable.");
        return false;
    }

    public void NotifyHotbarChanged()
    {
        OnHotbarChanged?.Invoke();
    }


    // =========================
    // TESTING
    // =========================

    // [SerializeField] private Buff testTemporaryBuff;

    // [ContextMenu("Test Add Temporary Buff To Hotbar")]
    // public void TestAddTemporaryBuffToHotbar()
    // {
    //     AddTemporaryBuff(testTemporaryBuff);
    // }
    // [SerializeField] private ThrowableData testThrowable;

    // [ContextMenu("Test Add Throwable To Hotbar")]
    // public void TestAddThrowableToHotbar()
    // {
    //     if (testThrowable == null)
    //     {
    //         Debug.LogWarning("[HotbarManager] testThrowable is not assigned!");
    //         return;
    //     }

    //     HotbarSlot emptySlot = null;

    //     for (int i = 0; i < slots.Length; i++)
    //     {
    //         if (slots[i].IsEmpty())
    //         {
    //             emptySlot = slots[i];
    //             Debug.Log($"[HotbarManager] Found empty slot at index {i}");
    //             break;
    //         }
    //     }

    //     if (emptySlot == null)
    //     {
    //         Debug.LogWarning("[HotbarManager] No empty slots found!");
    //         return;
    //     }

    //     emptySlot.throwable = testThrowable;
    //     emptySlot.throwableQuantity = testThrowable.Quantity;
    //     NotifyHotbarChanged();
    //     Debug.Log($"[HotbarManager] Added throwable: {testThrowable.ThrowableName}");
    // }

    [SerializeField] private ThrowableData testThrowable;

    [ContextMenu("Test Add Throwable To Hotbar")]
    public void TestAddThrowableToHotbar()
    {
        AddThrowable(testThrowable);
    }
}
