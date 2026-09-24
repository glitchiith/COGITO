using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyProfiles", menuName = "Enemies/Enemy Profiles")]
public sealed class EnemyProfiles : ScriptableObject
{
    public List<EnemyProfile> profiles = new List<EnemyProfile>();
}
