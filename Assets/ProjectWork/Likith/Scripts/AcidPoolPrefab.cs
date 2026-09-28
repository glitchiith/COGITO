using UnityEngine;

public class AcidPoolPrefab : MonoBehaviour
{
    public GameObject acidPoolZonePrefab;  // the pool that spawns on landing
    private bool hasLanded = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (hasLanded) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            // A wall or the player is not a floor for the acid pool.
            if (Vector3.Dot(contact.normal, Vector3.up) < 0.5f)
                continue;

            hasLanded = true;
            Instantiate(
                acidPoolZonePrefab,
                contact.point + Vector3.up * 0.02f,
                Quaternion.identity
            );

            Debug.Log("[AcidPool] Landed, spawning acid zone.");
            Destroy(gameObject);
            return;
        }
    }
}
