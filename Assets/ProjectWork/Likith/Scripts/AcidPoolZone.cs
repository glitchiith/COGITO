using UnityEngine;

public class AcidPoolZone : MonoBehaviour
{
    public float Damage = 10f;           // damage per tick
    public float TickRate = 0.5f;        // damage every 0.5 seconds
    public float Duration = 8f;          // pool lasts 8 seconds
    public float Radius = 3f;            // area size

    private float tickTimer = 0f;
    private float durationTimer = 0f;

    void Update()
    {
        // count down duration
        durationTimer += Time.deltaTime;
        if (durationTimer >= Duration)
        {
            Debug.Log("[AcidPoolZone] Expired.");
            Destroy(gameObject);
            return;
        }

        // damage tick
        tickTimer += Time.deltaTime;
        if (tickTimer >= TickRate)
        {
            tickTimer = 0f;
            DamageEnemiesInZone();
        }
    }

    private void DamageEnemiesInZone()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            Radius
        );

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Debug.Log("[AcidPoolZone] Damaged Player");
            }
            // EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            // if (enemy != null)
            // {
            //     enemy.TakeDamage(Damage);
            //     Debug.Log($"[AcidPoolZone] Dealt {Damage} to {hit.name}");
            // }
        }
    }

    private void OnDrawGizmos()
    {
        // visualize acid zone in scene view
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}