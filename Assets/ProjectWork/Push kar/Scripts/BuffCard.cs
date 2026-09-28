using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffCardUI : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text buffNameText;
    public TMP_Text modifierText;
    public TMP_Text typeText;
    public TMP_Text costText;

    public Button buyButton;
    public Image iconImage;

    private Buff buff;

    public Buff GetBuff()
    {
        return buff;
    }

    public void SetBuff(Buff newBuff)
    {
        buff = newBuff;

        if (buff == null)
        {
            buffNameText.text = "";
            modifierText.text = "";
            typeText.text = "";
            costText.text = "";
            if (iconImage != null)
            {
                iconImage.sprite = null;
                iconImage.enabled = false;
            }
            return;
        }

        buffNameText.text = buff.BuffName;
        costText.text = $"Cost: {buff.Cost}";
        if (iconImage != null)                 // ← null check
        {
            iconImage.sprite = buff.Icon;
            iconImage.enabled = buff.Icon != null;
        }

        if (buff.BuffType == BuffType.Permanent)
            typeText.text = "Permanent";
        else
            typeText.text = $"Temporary ({buff.Duration:F0}s)";

        modifierText.text = BuildModifierString(buff);
    }
    public void SetConsumable(Consumable consumable)
    {
        buffNameText.text = consumable.ConsumableName;
        costText.text = $"{consumable.Cost} Scrap";
        modifierText.text = "Restores health";
        typeText.text = "Consumable";          // ← also set this

        if (iconImage != null)                 // ← null check
            iconImage.sprite = consumable.Icon;
    }

    public void SetThrowable(ThrowableData throwable, int quantity)
    {
        buffNameText.text = throwable.ThrowableName;
        costText.text = $"{throwable.Cost} Scrap";
        modifierText.text = $"x{quantity} throwables";
        typeText.text = "Throwable";           // ← also set this

        if (iconImage != null)                 // ← null check
            iconImage.sprite = throwable.Icon;
    }

    private string BuildModifierString(Buff buff)
    {
        string text = "";

        foreach (StatModifier modifier in buff.Modifiers)
        {
            string sign = modifier.Value >= 0 ? "+" : "";

            if (modifier.ModifierType == ModifierType.Flat)
            {
                text += $"{sign}{modifier.Value} {modifier.Stat}\n";
            }
            else
            {
                text += $"{sign}{modifier.Value}% {modifier.Stat}\n";
            }
        }

        return text.TrimEnd();
    }
}
