using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Buff",
    menuName = "Buff System/Buff"
)]
public class Buff : ScriptableObject
{
    public string BuffId;
    public string BuffName;

    public BuffType BuffType;

    public int Cost;

    public float Duration;
    public float InstantHeal;

    public Sprite Icon;

    public List<StatModifier> Modifiers = new();
}
