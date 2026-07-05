using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    [SerializeField] private int currentScrap = 0;

    public int CurrentScrap => currentScrap;

    public void GainScrap(int amount)
    {
        currentScrap += amount;
        Debug.Log($"[ScrapManager] Gained {amount} scrap. Total: {currentScrap}");
    }

    public bool CanAfford(int cost)
    {
        return currentScrap >= cost;
    }

    public bool SpendScrap(int cost)
    {
        if (!CanAfford(cost))
        {
            Debug.Log("[ScrapManager] Not enough scrap!");
            return false;
        }

        currentScrap -= cost;
        Debug.Log($"[ScrapManager] Spent {cost} scrap. Remaining: {currentScrap}");
        return true;
    }

    void Update()
{
    if (Input.GetKeyDown(KeyCode.G))
        GainScrap(50);
}
}
