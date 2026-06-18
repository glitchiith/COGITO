// using System.Collections.Generic;
// using UnityEngine;

// public class Player : MonoBehaviour
// {
//     // Base 
//     private Dictionary<string, float> baseStats = new Dictionary<string, float>
//     {
//         { "speed", 100f },
//         { "damage", 50f }
//     };

//     // Buff lists
//     private List<TemporaryBuff> tempBuffs = new List<TemporaryBuff>();
//     private List<PermanentBuff> permBuffs = new List<PermanentBuff>();
//     private List<string> inventory = new List<string>();

//     // Stat calculator
//     public float GetStat(string stat)
//     {
//         if (!baseStats.ContainsKey(stat)) return 0f;

//         float total = baseStats[stat];

//         foreach (TemporaryBuff buff in tempBuffs)
//             if (buff.StatAffected == stat)
//                 total *= buff.Multiplier;

//         foreach (PermanentBuff buff in permBuffs)
//             if (buff.StatAffected == stat)
//                 total *= buff.Multiplier;

//         return total;
//     }

//     // Add Buffs
//     public void AddTempBuff(TemporaryBuff buff)
//     {
//         tempBuffs.Add(buff);
//         Debug.Log($"Temp buff added: {buff.Name}");
//     }

//     public void AddPermBuff(PermanentBuff buff)
//     {
//         permBuffs.Add(buff);
//         Debug.Log($"Perm buff added: {buff.Name}");
//     }

//     void Update()
//     {
//         // Timer 
//         for (int i = tempBuffs.Count - 1; i >= 0; i--)
//         {
//             tempBuffs[i].Duration -= Time.deltaTime;

//             if (tempBuffs[i].Duration <= 0f)
//             {
//                 Debug.Log($"Buff expired: {tempBuffs[i].Name}");
//                 tempBuffs.RemoveAt(i);
//             }
//         }
//     }

//     public void AddToInventory(string itemName)
//     {
//         inventory.Add(itemName);
//         Debug.Log($"Item added to inventory: {itemName}");
//     }
// }