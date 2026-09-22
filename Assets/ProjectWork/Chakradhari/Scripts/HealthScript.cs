using UnityEngine;
using UnityEngine.UI;

public class HealthScript : MonoBehaviour
{
    private static readonly int HitHash = Animator.StringToHash("Hit");
    public PlayerScript ps;
    float _maxHealth = 100f;
    public float normalHealth = 100f;
    public Slider healthBar;
    public Slider healthBarBackground;
    public float targetHealth;
    public float healthDampTime = 1f;
    float healthVelocity = 0;
    public float damageStallTime = 1f;
    public float damageMultiplier;

    private float hitSoundCooldown = 0.15f;
    private float hitSoundTimer = 0f;

    void Start()
    {
        targetHealth = normalHealth;
        _maxHealth = normalHealth;
    }
    void Update()
    {
        healthBar.value = Mathf.SmoothDamp(healthBar.value, targetHealth, ref healthVelocity, healthDampTime);
        if (hitSoundTimer > 0f)
        {
            hitSoundTimer -= Time.deltaTime;
        }
    }
    public void TakeDamage(float damage, bool shouldStall, int attackPenalty)
    {
        ScoreManager.Instance.RemoveScore(attackPenalty);
        if (!ps.playerAnim.GetBool(HitHash) && shouldStall)
        {
            ps.playerAnim.SetTrigger(HitHash);
        }
        if (shouldStall)
        {
            //Debug.Log("[HealthScript] Entering stall");
            ps.StallNow(damageStallTime);
        }
        targetHealth -= damage;

        if (hitSoundTimer <= 0f)
        {
            AudioManager.instance.PlaySFX("Player Hit");
            hitSoundTimer = hitSoundCooldown;
        }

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
        if (targetHealth > maxHealth)
        {
            targetHealth = maxHealth;
        }
    }
    public void Heal(float health)
    {
        targetHealth += health;
        targetHealth = Mathf.Min(targetHealth, _maxHealth);
    }
}
