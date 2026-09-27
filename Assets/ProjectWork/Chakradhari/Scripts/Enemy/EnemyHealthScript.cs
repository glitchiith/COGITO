using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthScript : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthDisplay;
    float currentHealth;
    IEnemyHealth eh;
    bool isDead;
    public bool IsDead => isDead;
    public int scrapeVal = 2;
    void Awake()
    {
        currentHealth = maxHealth;
        eh = GetComponent<IEnemyHealth>();
        if (eh == null)
            eh = GetComponentInParent<IEnemyHealth>();
    }
    public void TakeDamage(float damage, bool countScoreHit = true)
    {
        if (isDead || damage <= 0f)
            return;

        float actualDamage = Mathf.Min(currentHealth, damage);
        currentHealth = Mathf.Max(0f, currentHealth - damage);
        if (countScoreHit && actualDamage > 0f)
        {
            ScoreManager.Instance?.RegisterSuccessfulHit();
            if (PlayerScript.ps != null && PlayerScript.ps.buffManager != null)
                PlayerScript.ps.buffManager.RecordDamageDealt(actualDamage);
        }

        if (healthDisplay != null)
            healthDisplay.value = currentHealth / maxHealth;

        if (currentHealth <= 0f)
        {
            isDead = true;
            AudioManager.instance?.PlaySFXAtPosition("Robot Death", transform.position);
            MonoBehaviour enemyRoot = eh as MonoBehaviour;
            if (enemyRoot != null)
            {
                foreach (EnemyHealthScript sibling in enemyRoot.GetComponentsInChildren<EnemyHealthScript>())
                    sibling.isDead = true;
            }
            if (ScrapeSpawner.Instance != null)
                ScrapeSpawner.Instance.SpawnScrapes(transform.position, scrapeVal);
            ScoreManager.Instance?.AwardEnemyKill(eh);
            eh?.Die();
        }
    }
}
