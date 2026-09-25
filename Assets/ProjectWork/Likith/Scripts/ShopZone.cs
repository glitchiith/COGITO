using UnityEngine;

public class ShopZone : MonoBehaviour
{
    [SerializeField] private PG_StoreUI storeUI;

    public void SetStoreUI(PG_StoreUI configuredStoreUI)
    {
        storeUI = configuredStoreUI;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && storeUI != null)
            storeUI.StoreUI(true);
    }
}
