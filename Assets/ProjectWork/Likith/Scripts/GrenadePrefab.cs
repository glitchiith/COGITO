using UnityEngine;

public class GrenadePrefab : MonoBehaviour
{
    public float Damage = 50f;
    public float ExplosionRadius = 5f;
    public float FuseTime = 3f;
    private float fuseTimer;
    public GameObject explosionEffectPrefab;
    private void Start()
    {
        Invoke(nameof(Explode), FuseTime);
    }

    // private void OnCollisionEnter(Collision collision)
    // {
    //     Explode();
    // }

    private void Explode()
    {
        if (explosionEffectPrefab != null)
        {
            GameObject explosion = Instantiate(
                explosionEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }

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
