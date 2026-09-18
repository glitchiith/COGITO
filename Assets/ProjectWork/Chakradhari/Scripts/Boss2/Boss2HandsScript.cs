using UnityEngine;

public class Boss2HandsScript : MonoBehaviour
{
    float damage = 1f;
    int triggerPenalty = 3;
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(damage, false, triggerPenalty);
        }
    }
}
