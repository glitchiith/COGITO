using UnityEngine;

[CreateAssetMenu(
    fileName = "New Health Potion",
    menuName = "Inventory/Health Potion"
)]
public class HealthPotion : Consumable
{
    public float HealAmount = 50f;

    public override void Use(PlayerScript player)
    {
        // player.healthScript.Heal(HealAmount);
        Debug.Log($"[HealthPotion] Healed {HealAmount} HP");
    }
}