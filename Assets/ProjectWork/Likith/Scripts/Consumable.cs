using UnityEngine;

[CreateAssetMenu(
    fileName = "New Consumable",
    menuName = "Inventory/Consumable"
)]
public abstract class Consumable : ScriptableObject
{
    public string ConsumableName;
    public Sprite Icon;
    public int Cost;

    public abstract void Use(PlayerScript player);
}