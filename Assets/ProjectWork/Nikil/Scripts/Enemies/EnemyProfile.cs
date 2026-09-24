using System;
using UnityEngine;

[Serializable]
public sealed class EnemyProfile
{
    public GameObject prefab;
    [Min(0f)] public float weight = 1f;
    [Min(0f)] public float difficultyScore = 1f;
    [Min(0)] public int maxSpawnedPerRoom = 1;
}
