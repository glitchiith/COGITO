using UnityEngine;

public class Boss2HandsScript : MonoBehaviour
{
    float damage = 15f;
    int triggerPenalty = 3;
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(damage, false, triggerPenalty, this);
        }
    }
}
