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
        ThrowableImpact.DamageEnemies(transform.position, ExplosionRadius, Damage);

        Debug.Log($"[Throwable] Exploded at {transform.position}");
        Destroy(gameObject);
    }
}
