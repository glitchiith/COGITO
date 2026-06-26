using UnityEngine;

public class BuffShop : MonoBehaviour
{
    [SerializeField] private ScrapManager scrapManager;
    [SerializeField] private BuffManager buffManager;

    public bool PurchaseBuff(Buff buff)
    {
        if (!scrapManager.CanAfford(buff.Cost))
        {
            Debug.Log("[BuffShop] Not enough scrap!");
            return false;
        }

        scrapManager.SpendScrap(buff.Cost);
        buffManager.AddBuff(buff);
        Debug.Log($"[BuffShop] Purchased: {buff.BuffName}");
        return true;
    }
}