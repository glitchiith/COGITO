using UnityEngine;

public class ConsumablePickup : MonoBehaviour
{
    [SerializeField] private Consumable consumable;
    [SerializeField] private int quantity = 1;

    private HotbarManager hotbarManager;

    void Start()
    {
        hotbarManager = Object.FindFirstObjectByType<HotbarManager>();

        if (hotbarManager == null)
            Debug.LogWarning("[ConsumablePickup] HotbarManager not found in scene!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (hotbarManager == null) return;

            bool added = hotbarManager.AddConsumable(consumable, quantity);

            if (added)
            {
                Debug.Log($"[ConsumablePickup] Picked up {quantity}x {consumable.ConsumableName}");
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("[ConsumablePickup] Hotbar full, couldn't pick up!");
            }
        }
    }
}