using System;
using UnityEngine;

public sealed class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyProfiles enemyProfiles;
    [SerializeField, Min(0)] private int profileIndexToSpawn;
    [SerializeField] private Transform spawnPoints;
    [SerializeField, Min(0f)] private float groundRaycastHeight = 20f;
    [SerializeField, Min(0f)] private float groundRaycastDistance = 100f;
    [SerializeField] private LayerMask groundRaycastLayers = ~0;

    private EnemyProfile profile;
    private GameObject trackedEnemy;
    private Action enemyDefeated;
    private Vector2Int trackedRoom;
    private bool trackingEnemy;

    private void Awake()
    {
        if (enemyProfiles == null
            || enemyProfiles.profiles == null
            || profileIndexToSpawn < 0
            || profileIndexToSpawn >= enemyProfiles.profiles.Count
            || enemyProfiles.profiles[profileIndexToSpawn] == null
            || enemyProfiles.profiles[profileIndexToSpawn].prefab == null)
        {
            Debug.LogError("EnemySpawner requires a valid profile index and prefab.", this);
            return;
        }

        profile = enemyProfiles.profiles[profileIndexToSpawn];
    }

    public bool SpawnForRoom(Vector2Int roomPosition, Action onEnemyDefeated)
    {
        if (trackingEnemy)
            return trackedRoom == roomPosition && trackedEnemy != null;

        if (profile == null)
            return false;

        Transform spawnPoint = GetSpawnPoint();
        Vector3 rayOrigin = spawnPoint.position + Vector3.up * groundRaycastHeight;
        if (!Physics.Raycast(
                rayOrigin,
                Vector3.down,
                out RaycastHit groundHit,
                groundRaycastDistance,
                groundRaycastLayers,
                QueryTriggerInteraction.Ignore))
        {
            Debug.LogWarning($"EnemySpawner found no ground below '{spawnPoint.name}'; skipping spawn.", this);
            return false;
        }

        trackedEnemy = Instantiate(
            profile.prefab,
            groundHit.point,
            spawnPoint.rotation);
        if (trackedEnemy == null)
            return false;

        trackedRoom = roomPosition;
        enemyDefeated = onEnemyDefeated;
        trackingEnemy = true;
        return true;
    }

    private void Update()
    {
        if (!trackingEnemy || trackedEnemy != null)
            return;

        trackingEnemy = false;
        trackedEnemy = null;
        Action callback = enemyDefeated;
        enemyDefeated = null;
        callback?.Invoke();
    }

    private Transform GetSpawnPoint()
    {
        Transform points = spawnPoints != null ? spawnPoints : transform.Find("Spawns");
        if (points == null || points.childCount == 0)
            return transform;

        return points.GetChild(UnityEngine.Random.Range(0, points.childCount));
    }
}
