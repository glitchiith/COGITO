using System.Collections;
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

    private float hitSoundCooldown = 0.15f;
    private float hitSoundTimer = 0f;
    public float Kdefence = 100;
    float defenceModifier = 1;
    public float HealthFraction => _maxHealth > 0f
        ? Mathf.Clamp01(targetHealth / _maxHealth) : 0f;

    void Start()
    {
        targetHealth = normalHealth;
        _maxHealth = normalHealth;
        if (healthBar != null)
            healthBar.value = targetHealth;
        if (healthBarBackground != null)
            healthBarBackground.value = _maxHealth;
    }
    void Update()
    {
        if (healthBar != null)
            healthBar.value = Mathf.SmoothDamp(healthBar.value, Mathf.Clamp(targetHealth, 0f, _maxHealth), ref healthVelocity, healthDampTime);
        if (hitSoundTimer > 0f)
        {
            hitSoundTimer -= Time.deltaTime;
        }
    }
    public void TakeDamage(float damage, bool shouldStall, int attackPenalty,
        UnityEngine.Object source = null, bool continuous = false)
    {
        if (damage <= 0f || (ps != null && ps.IsDead))
            return;

        float appliedDamage = defenceModifier * damage;
        ScoreManager.Instance?.RegisterPlayerHit(source != null ? source : this, continuous);
        if (ps != null && ps.buffManager != null)
            ps.buffManager.RecordPreventedDamage(Mathf.Max(0f, damage - appliedDamage));
        if (!ps.playerAnim.GetBool(HitHash) && shouldStall)
        {
            ps.playerAnim.SetTrigger(HitHash);
        }
        if (shouldStall)
        {
            //Debug.Log("[HealthScript] Entering stall");
            ps.StallNow(damageStallTime);
        }
        targetHealth = Mathf.Max(0f, targetHealth - appliedDamage);

        if (hitSoundTimer <= 0f)
        {
            AudioManager.instance.PlaySFX("Player Hit");
            hitSoundTimer = hitSoundCooldown;
        }
        Debug.Log("Current health" + targetHealth + " defemce " + defenceModifier);
        if (targetHealth <= 0f)
        {
            if (healthBar != null)
                healthBar.value = 0f;
            print("Game Over");
            ps.GameOver();
        }
    }
    public void UpdateDefence(float defence)
    {
        // DEF 15 is neutral. Bonus DEF still caps at 40% damage reduction.
        float bonusArmor = defence - 15f;
        float cappedArmor = Mathf.Clamp(bonusArmor, -Kdefence * 0.5f, Kdefence * (2f / 3f));
        defenceModifier = Kdefence / (Kdefence + cappedArmor);
    }
    public void SetMaxHealth(float maxHealth, bool scaleCurrentHealth = false)
    {
        float previousMaxHealth = _maxHealth;
        _maxHealth = Mathf.Max(1f, maxHealth);
        if (scaleCurrentHealth && previousMaxHealth > 0f)
            targetHealth *= _maxHealth / previousMaxHealth;
        if (targetHealth > _maxHealth)
        {
            targetHealth = _maxHealth;
        }
        if (healthBarBackground != null)
            healthBarBackground.value = _maxHealth;
    }
    public void BindHealthBars(Slider foreground, Slider background)
    {
        healthBar = foreground;
        healthBarBackground = background;
        healthVelocity = 0f;
        if (healthBar != null)
            healthBar.value = Mathf.Clamp(targetHealth, 0f, _maxHealth);
        if (healthBarBackground != null)
            healthBarBackground.value = _maxHealth;
    }
    public float Heal(float health)
    {
        float before = targetHealth;
        targetHealth += health;
        targetHealth = Mathf.Min(targetHealth, _maxHealth);
        float restored = Mathf.Max(0f, targetHealth - before);
        if (ps != null && ps.buffManager != null)
            ps.buffManager.RecordHealing(restored);
        return restored;
    }
}
