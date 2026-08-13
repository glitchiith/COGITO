// using UnityEngine;

// public class BuffTester : MonoBehaviour
// {
//     [SerializeField] private Buff testBuff;
//     [SerializeField] private BuffManager buffManager;
//     [SerializeField] private PlayerStats playerStats;

//     private void Start()
//     {
//         Debug.Log("===== INITIAL STATS =====");
//         PrintStats();

//         if (buffManager.AddBuff(testBuff))
//         {
//             Debug.Log($"Added {testBuff.BuffName} to a buff slot.");
//         }

//         buffManager.PrintBuffs();

//         Debug.Log("Press 1, 2, or 3 to activate a buff slot.");
//         Debug.Log("Press P to print all buffs.");
//     }

//     private void Update()
//     {
//         if (Input.GetKeyDown(KeyCode.Alpha1))
//         {
//             ActivateSlot(0);
//         }

//         if (Input.GetKeyDown(KeyCode.Alpha2))
//         {
//             ActivateSlot(1);
//         }

//         if (Input.GetKeyDown(KeyCode.Alpha3))
//         {
//             ActivateSlot(2);
//         }

//         if (Input.GetKeyDown(KeyCode.P))
//         {
//             buffManager.PrintBuffs();
//         }
//     }

//     private void ActivateSlot(int slot)
//     {
//         Buff buff = buffManager.GetStoredBuff(slot);

//         if (buff == null)
//         {
//             Debug.Log($"Slot {slot + 1} is empty.");
//             return;
//         }

//         Debug.Log($"Activating slot {slot + 1}: {buff.BuffName}");

//         bool activated = buffManager.ActivateStoredBuff(slot);

//         if (activated)
//         {
//             Debug.Log("===== STATS AFTER ACTIVATION =====");
//             PrintStats();

//             Invoke(nameof(PrintStatsAfterExpiry), buff.Duration + 0.5f);
//         }

//         buffManager.PrintBuffs();
//     }

//     private void PrintStats()
//     {
//         Debug.Log($"Speed: {playerStats.GetCurrentStat(StatType.Speed)}");
//         Debug.Log($"Strength: {playerStats.GetCurrentStat(StatType.Strength)}");
//         Debug.Log($"Health: {playerStats.GetCurrentStat(StatType.Health)}");
//         Debug.Log($"Defense: {playerStats.GetCurrentStat(StatType.Defense)}");
//     }

//     private void PrintStatsAfterExpiry()
//     {
//         Debug.Log("===== STATS AFTER EXPIRY =====");

//         PrintStats();

//         buffManager.PrintBuffs();
//     }
// }