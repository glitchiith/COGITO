using UnityEngine;

public class ThrowablePrefab : MonoBehaviour
{
    public float Damage = 50f;
    public float ExplosionRadius = 5f;

    private void OnCollisionEnter(Collision collision)
    {
        Explode();
    }

    private void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position, 
            ExplosionRadius
        );

        foreach (Collider hit in hits)
        {
            // Damge enemy
            
            // EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            // if (enemy != null)
            //     enemy.TakeDamage(Damage);
            Debug.Log($"[Throwable] Hit {hit.name} at {hit.transform.position}");
        }

        Debug.Log($"[Throwable] Exploded at {transform.position}");
        Destroy(gameObject);
    }
}