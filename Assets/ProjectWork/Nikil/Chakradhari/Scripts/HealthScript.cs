namespace Nikil.Chakradhari
{
using UnityEngine;
using UnityEngine.UI;

public class HealthScript : MonoBehaviour
{
    private static readonly int HitHash = Animator.StringToHash("Hit");
    public PlayerScript ps;
    float _maxHealth = 100f;
    public const float normalHealth = 100f;
    public Slider healthBar;
    public Slider healthBarBackground;
    public float targetHealth;
    public float healthDampTime = 1f;
    float healthVelocity = 0;
    public float damageStallTime = 1f;
    void Start()
    {
        targetHealth = _maxHealth;
        if (ps == null)
            ps = PlayerScript.ps;
    }
    void Update()
    {
        healthBar.value = Mathf.SmoothDamp(healthBar.value, targetHealth, ref healthVelocity, healthDampTime);
    }
    public void TakeDamage(float damage, bool shouldStall)
    {
        if (shouldStall && ps != null && ps.playerAnim != null && !ps.playerAnim.GetBool(HitHash))
        {
            ps.playerAnim.SetTrigger(HitHash);
        }
        if (shouldStall)
        {
            //Debug.Log("[HealthScript] Entering stall");
            if (ps != null)
                ps.StallNow(damageStallTime);
        }
        targetHealth -= damage;
        if (targetHealth < 0)
        {
            print("Game Over");
            if (ps != null)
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
}
