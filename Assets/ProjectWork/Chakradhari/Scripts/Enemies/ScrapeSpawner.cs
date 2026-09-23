using UnityEngine;

public class ScrapeSpawner : MonoBehaviour
{
    public static ScrapeSpawner Instance;
    public GameObject[] scraps;
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }
    public void SpawnScrapes(Vector3 position, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Debug.Log("Spawning a scrape");
            Instantiate(scraps[Random.Range(0, scraps.Length - 1)], position, transform.rotation);
        }
    }
}
