using UnityEngine;
using UnityEngine.UI;

public class HealthScript : MonoBehaviour
{
    float _maxHealth = 100f;
    public const float normalHealth = 100f;
    public Slider healthBar;
    public Slider healthBarBackground;
    public float targetHealth;
    public float healthDampTime = 1f;
    float healthVelocity = 0;
    void Start()
    {
        targetHealth = _maxHealth;
    }
    void Update()
    {
        healthBar.value = Mathf.SmoothDamp(healthBar.value, targetHealth, ref healthVelocity, healthDampTime);
    }
    public void TakeDamage(float damage)
    {
        targetHealth -= damage;
        if (targetHealth < 0)
        {
            print("Game Over");
        }
    }
    public void SetMaxHealth(float maxHealth)
    {
        healthBarBackground.value = maxHealth;
        _maxHealth = maxHealth;
        targetHealth = maxHealth;
    }
}
