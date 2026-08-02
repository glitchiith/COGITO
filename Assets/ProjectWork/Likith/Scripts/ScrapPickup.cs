using UnityEngine;

public class ScrapPickup : MonoBehaviour
{
    [SerializeField] private int scrapValue = 10;
    private ResourceManager ResourceManager;

    void Start()
    {
        ResourceManager = Object.FindFirstObjectByType<ResourceManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ResourceManager.GainScrap(scrapValue);
            Destroy(gameObject);
        }
    }
}