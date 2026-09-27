using UnityEngine;

public class ShopZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        UIController controller = UIController.getInstance();
        if (controller == null || controller.storeUiScript == null)
        {
            Debug.LogWarning("[Shop] The gameplay UI has no StoreUI assigned.", this);
            return;
        }

        controller.storeUiScript.OpenShop(this);
    }
}
