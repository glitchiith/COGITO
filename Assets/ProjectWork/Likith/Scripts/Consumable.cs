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

    [Header("Throwable")]
    public bool IsThrowable;
    public GameObject ThrowablePrefab;

    public abstract void Use(PlayerScript player);
}