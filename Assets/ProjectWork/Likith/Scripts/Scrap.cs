// using UnityEngine;

// public class Scrap : MonoBehaviour
// {
//     private Player player;

//     void Start()
//     {
//         player = FindObjectOfType<Player>();
//     }

//     private void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("Player"))
//         {
//             TemporaryBuff buff = new TemporaryBuff("Speed Surge", "speed", 1.5f, 10f);
//             player.AddTempBuff(buff);

//             Debug.Log("Speed buff applied Current speed: " + player.GetStat("speed"));

//                 Destroy(gameObject);
//         }
//     }
// }