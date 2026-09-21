using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthScript : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthDisplay;
    public GameObject[] scraps;
    float currentHealth;
    IEnemyHealth eh;
    public int scrapeVal = 2;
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
            if (scraps != null)
            {
                SpawnScrapes(scrapeVal);
            }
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
    public void SpawnScrapes(int num)
    {
        for (int i = 0; i < num; i++)
        {
            Debug.Log("Spawning a scrape");
            Instantiate(scraps[(int)(scraps.Length * Random.value)], transform.position + 2 * Vector3.up, transform.rotation);
        }
    }
}
