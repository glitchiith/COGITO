using TMPro;
using UnityEngine;

public class ScrapUI : MonoBehaviour
{
    public TextMeshProUGUI scrapCountText;
    public ResourceManager resourceManager;

    void Start()
    {
        if (resourceManager == null)
        {
            resourceManager = FindFirstObjectByType<ResourceManager>();
        }
    }

    void Update()
    {
        if (scrapCountText == null)
        {
            scrapCountText = GetComponent<TextMeshProUGUI>();
        }

        if (scrapCountText != null && resourceManager != null)
        {
            scrapCountText.text = $"Scrap: {resourceManager.CurrentScrap}";
        }
    }
}
