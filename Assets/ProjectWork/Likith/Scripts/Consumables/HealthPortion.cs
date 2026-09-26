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
        float restored = player.healthScript.Heal(HealAmount);
        if (restored >= 15f)
            ScoreManager.Instance?.RegisterEffectiveConsumableUse();
        Debug.Log($"[HealthPotion] Healed {HealAmount} HP");
    }
}
