using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [SerializeField] private HotbarManager hotbarManager;
    [SerializeField] private HotbarSlotUI[] slotUIs;

    private void OnEnable()
    {
        if (hotbarManager != null)
        {
            hotbarManager.OnHotbarChanged += UpdateAllSlots;
            hotbarManager.OnSelectedSlotChanged += UpdateSelection;
            UpdateAllSlots();
            UpdateSelection();
        }
    }

    private void OnDisable()
    {
        if (hotbarManager != null)
        {
            hotbarManager.OnHotbarChanged -= UpdateAllSlots;
            hotbarManager.OnSelectedSlotChanged -= UpdateSelection;
        }
    }

    private void Start()
    {
        UpdateAllSlots();
        UpdateSelection();
    }

    public void UpdateAllSlots()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            UpdateSlot(i);
        }
    }

    public void UpdateSlot(int index)
    {
        if (index < 0 || index >= slotUIs.Length)
        {
            return;
        }

        HotbarSlot slot = hotbarManager.GetSlot(index);

        if (slot == null || slot.IsEmpty())
        {
            slotUIs[index].Clear();
            return;
        }

        if (slot.ContainsTemporaryBuff())
        {
            slotUIs[index].SetBuff(slot.temporaryBuff);
        }
        else if (slot.ContainsConsumable())
        {
            slotUIs[index].SetConsumable(slot.consumable, slot.consumableQuantity);
        }
        else if (slot.ContainsThrowable())                   
            slotUIs[index].SetThrowable(slot.throwable, slot.throwableQuantity);
    }

    private void UpdateSelection()
    {
        int selectedSlot = hotbarManager.SelectedSlot;

        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i].SetSelected(i == selectedSlot);
        }
    }
}
