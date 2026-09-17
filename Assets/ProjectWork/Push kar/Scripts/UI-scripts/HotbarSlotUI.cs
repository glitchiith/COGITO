using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HotbarSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private GameObject selectedHighlight;
    [SerializeField] private TextMeshProUGUI quantityText; 

    public void SetConsumable(Consumable consumable, int quantity)
    {
        if (consumable == null)
        {
            Clear();
            return;
        }

        icon.sprite = consumable.Icon;
        icon.enabled = true;

        if (quantityText != null)
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
    }

    public void Clear()
    {
        icon.sprite = null;
        icon.enabled = false;

        if (quantityText != null)
            quantityText.text = "";
    }

    public void SetBuff(Buff buff)
    {
        if (buff == null)
        {
            Clear();
            return;
        }

        icon.sprite = buff.Icon;
        icon.enabled = true;
    }

    // MADE a new Clear Function
    // public void Clear()
    // {
    //     icon.sprite = null;
    //     icon.enabled = false;
    // }

    public void SetThrowable(ThrowableData throwable, int quantity)
    {
        if (throwable == null)
        {
            Clear();
            return;
        }

        icon.sprite = throwable.Icon;
        icon.enabled = true;

        if (quantityText != null)
            quantityText.text = quantity > 1 ? quantity.ToString() : "";
    }

    public void SetSelected(bool selected)
    {
        if (selectedHighlight != null)
        {
            selectedHighlight.SetActive(selected);
        }
    }
}