namespace Nikil.Chakradhari
{
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthScript : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthDisplay;
    float currentHealth;
    IEnemyHealth eh;
    void Start()
    {
        currentHealth = maxHealth;
        eh = GetComponent<IEnemyHealth>();
    }
    public void TakeDamage(float damage)
    {
        Debug.Log("Boss is attacked");
        currentHealth -= damage;
        if (currentHealth < 0)
        {
            eh.Die();
        }
        if (healthDisplay != null)
        {
            healthDisplay.value = currentHealth / maxHealth;
        }
        else
        {
            Debug.Log("No Health Display Found");
        }
    }
}
}
