namespace Nikil.Chakradhari
{
using UnityEngine;

public class Boss2HandsScript : MonoBehaviour
{
    float damage = 1f;
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(damage, false);
        }
    }
}
}
