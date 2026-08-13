// using UnityEngine;

// public class BuffShopTester : MonoBehaviour
// {
//     [SerializeField] private BuffShop buffShop;
//     [SerializeField] private ScrapManager scrapManager;
//     [SerializeField] private BuffManager buffManager;
//     [SerializeField] private Buff speedSurgeBuff;  // drag your asset here

//     void Update()
//     {
//         // Press G to gain scrap
//         if (Input.GetKeyDown(KeyCode.G))
//             scrapManager.GainScrap(10);

//         // Press B to buy the buff
//         if (Input.GetKeyDown(KeyCode.B))
//             buffShop.PurchaseBuff(speedSurgeBuff);

//         // Press A to activate slot 0
//         if (Input.GetKeyDown(KeyCode.A))
//             buffManager.ActivateStoredBuff(0);
//     }
// }