using UnityEngine;

public class ScrapeSpawner : MonoBehaviour
{
    private const int MaxPhysicalPickups = 10;
    public static ScrapeSpawner Instance;
    public GameObject[] scraps;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SpawnScrapes(Vector3 position, int totalValue)
    {
        if (totalValue <= 0 || scraps == null || scraps.Length == 0)
            return;

        int pickupCount = Mathf.Min(totalValue, MaxPhysicalPickups);
        int valuePerPickup = totalValue / pickupCount;
        int remainder = totalValue % pickupCount;
        for (int i = 0; i < pickupCount; i++)
        {
            GameObject pickup = Instantiate(
                scraps[Random.Range(0, scraps.Length)],
                position + new Vector3(Random.Range(-0.35f, 0.35f), 0f, Random.Range(-0.35f, 0.35f)),
                transform.rotation);
            ScrapFloat scrap = pickup.GetComponent<ScrapFloat>();
            if (scrap != null)
                scrap.scrapVal = valuePerPickup + (i < remainder ? 1 : 0);
        }
    }
}
