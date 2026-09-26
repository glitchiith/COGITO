using UnityEngine;
public class BulletScript : MonoBehaviour
{
    public float speed = 50f;
    public float aliveTime = 2f;
    public int attackPenalty = 1;
    public float hitDamage = 10f;
    public void SetDamage(float damage) => hitDamage = damage;
    private bool hasHit;
    void Start()
    {
        Invoke(nameof(Die), 2);
    }
    void Die()
    {
        Destroy(gameObject);
    }
    void Update()
    {
        transform.position += Time.deltaTime * speed * transform.forward;
    }
    void OnTriggerEnter(Collider other)
    {
        if (!hasHit && other.TryGetComponent(out HealthScript hs))
        {
            hasHit = true;
            hs.TakeDamage(hitDamage, false, attackPenalty, this);
            Destroy(gameObject);
        }else if (!hasHit && other.TryGetComponent(out EnemyHealthScript ehs))
        {
            hasHit = true;
            ehs.TakeDamage(hitDamage, false);
            Destroy(gameObject);
        }
    }
}
