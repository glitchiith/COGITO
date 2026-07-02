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
            return;
        }

        buffNameText.text = buff.BuffName;
        costText.text = $"Cost: {buff.Cost}";

        if (buff.BuffType == BuffType.Permanent)
            typeText.text = "Permanent";
        else
            typeText.text = $"Temporary ({buff.Duration:F0}s)";

        modifierText.text = BuildModifierString(buff);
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