namespace Nikil.Chakradhari
{
using UnityEngine;
public class BulletScript : MonoBehaviour
{
    public float speed = 50f;
    public float aliveTime = 2f;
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
            hs.TakeDamage(10, false);
        }
    }
}
}
