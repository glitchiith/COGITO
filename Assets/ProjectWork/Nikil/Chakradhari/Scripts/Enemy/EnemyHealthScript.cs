namespace Nikil.Chakradhari
{
using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthScript : MonoBehaviour, IEnemyDefeatNotifier
{
    public float maxHealth = 100f;
    public Slider healthDisplay;
    float currentHealth;
    IEnemyHealth eh;
    private bool hasDefeated;
    public event Action Defeated;

    void Start()
    {
        currentHealth = maxHealth;
        eh = GetComponent<IEnemyHealth>();
    }
    public void TakeDamage(float damage)
    {
        Debug.Log("Boss is attacked");
        currentHealth -= damage;
        if (currentHealth <= 0f && !hasDefeated)
        {
            hasDefeated = true;
            Defeated?.Invoke();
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
