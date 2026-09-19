using UnityEngine;
public class BulletScript : MonoBehaviour
{
    public float speed = 50f;
    public float aliveTime = 2f;
    public int attackPenalty = 1;
    public float hitDamage = 10f;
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
        if (other.TryGetComponent(out HealthScript hs))
        {
            hs.TakeDamage(hitDamage, false, attackPenalty);
        }
    }
}