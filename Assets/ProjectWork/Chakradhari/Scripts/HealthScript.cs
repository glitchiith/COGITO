using UnityEngine;
using UnityEngine.UI;

public class HealthScript : MonoBehaviour
{
    public PlayerScript ps;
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
        if (!ps.playerAnim.GetBool("Hit"))
        {
            ps.playerAnim.SetTrigger("Hit");
        }
        else
        {
            Debug.Log("Already started Animation");
        }
        targetHealth -= damage;
        if (targetHealth < 0)
        {
            print("Game Over");
            ps.GameOver();
        }
    }
    public void SetMaxHealth(float maxHealth)
    {
        healthBarBackground.value = maxHealth;
        _maxHealth = maxHealth;
        targetHealth = maxHealth;
    }
}
