using UnityEngine;

public class LandminePrefab : MonoBehaviour
{
    public float Damage = 80f;
    public float ExplosionRadius = 4f;
    public float TriggerRadius = 1.5f;   

    private bool isArmed = false;
    private Rigidbody rb;
    public GameObject explosionEffectPrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // stick to ground on landing
    private void OnCollisionEnter(Collision collision)
    {
        if (!isArmed)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;      

            // transform.rotation = Quaternion.identity;

            isArmed = true;
            Debug.Log("[Landmine] Armed and stuck to ground.");
        }
    }

    // check for enemies every frame
    void Update()
    {
        if (!isArmed) return;

        // find all colliders nearby
        Collider[] hits = Physics.OverlapSphere(
            transform.position, 
            TriggerRadius
        );

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Explode();
                return;
            }
        }
    }

    private void Explode()
    {
        Debug.Log("[Landmine] Triggered! Exploding...");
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
            // EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            // if (enemy != null)
            //     enemy.TakeDamage(Damage);
        }

        // spawn VFX if needed
        Destroy(gameObject);
    }

    // visualize radii in editor
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, TriggerRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, ExplosionRadius);
    }
}