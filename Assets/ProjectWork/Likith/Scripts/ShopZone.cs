using UnityEngine;

public class ShopZone : MonoBehaviour
{
    [SerializeField] private PG_StoreUI storeUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            storeUI.StoreUI(true);
    }
}