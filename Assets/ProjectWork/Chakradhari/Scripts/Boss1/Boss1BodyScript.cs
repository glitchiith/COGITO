using UnityEngine;

public class Boss1BodyScript : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(10f, true);
        }
    }
}

