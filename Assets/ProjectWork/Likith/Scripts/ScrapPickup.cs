using UnityEngine;

public class ScrapPickup : MonoBehaviour
{
    [SerializeField] private int scrapValue = 10;
    private ScrapManager scrapManager;

    void Start()
    {
        scrapManager = Object.FindFirstObjectByType<ScrapManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            scrapManager.GainScrap(scrapValue);
            Destroy(gameObject);
        }
    }
}