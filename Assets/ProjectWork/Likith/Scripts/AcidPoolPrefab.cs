using UnityEngine;

public class AcidPoolPrefab : MonoBehaviour
{
    public GameObject acidPoolZonePrefab;  // the pool that spawns on landing
    private bool hasLanded = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (hasLanded) return;
        hasLanded = true;

        // spawn acid pool at landing point
        Instantiate(
            acidPoolZonePrefab,
            transform.position,
            Quaternion.identity
        );

        Debug.Log("[AcidPool] Landed, spawning acid zone.");
        Destroy(gameObject);
    }
}