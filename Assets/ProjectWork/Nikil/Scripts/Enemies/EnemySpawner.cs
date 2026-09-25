using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyProfiles enemyProfiles;
    [SerializeField, Min(0)] private int profileIndexToSpawn;
    [SerializeField, Min(1)] private int allowedProfileCount = 3;
    [SerializeField] private Transform spawnPoints;
    [SerializeField, Min(0f)] private float groundRaycastHeight = 20f;
    [SerializeField, Min(0f)] private float groundRaycastDistance = 100f;
    [SerializeField] private LayerMask groundRaycastLayers = ~0;
    [SerializeField] private AnimationCurve roomBudgetByDepth;

    private EnemyProfile profile;
    private readonly List<GameObject> trackedEnemies = new List<GameObject>();
    private Action encounterCleared;
    private Vector2Int trackedRoom;

    #region Debug Room Plans
#if UNITY_EDITOR
    private readonly Dictionary<Vector2Int, List<RoomMapDebugEnemyPlan>> debugRoomPlans =
        new Dictionary<Vector2Int, List<RoomMapDebugEnemyPlan>>();

    public IReadOnlyDictionary<Vector2Int, List<RoomMapDebugEnemyPlan>> DebugRoomPlans => debugRoomPlans;
#endif
    #endregion

    private void Awake()
    {
        if (enemyProfiles == null || enemyProfiles.profiles == null)
        {
            Debug.LogError("EnemySpawner requires an EnemyProfiles asset with a profile list.", this);
            return;
        }

        allowedProfileCount = Mathf.Clamp(allowedProfileCount, 1, enemyProfiles.profiles.Count);

        if (profileIndexToSpawn >= 0
            && profileIndexToSpawn < enemyProfiles.profiles.Count
            && enemyProfiles.profiles[profileIndexToSpawn] != null
            && enemyProfiles.profiles[profileIndexToSpawn].prefab != null)
        {
            profile = enemyProfiles.profiles[profileIndexToSpawn];
        }
        else
        {
            Debug.LogError("EnemySpawner requires a valid single-profile index and prefab for boss-room spawns.", this);
        }
    }

    public bool SpawnForRoom(Vector2Int roomPosition, Action onEnemyDefeated)
    {
        if (trackedEnemies.Count > 0)
            return trackedRoom == roomPosition;

        if (profile == null || !TryGetGroundSpawnPoint(out Vector3 spawnPosition, out Quaternion spawnRotation))
            return false;

        GameObject spawnedEnemy = Instantiate(profile.prefab, spawnPosition, spawnRotation);
        if (spawnedEnemy == null)
            return false;

        trackedEnemies.Add(spawnedEnemy);
        BeginTracking(roomPosition, onEnemyDefeated);
        return true;
    }

    public bool SpawnBudgetedForRoom(Vector2Int roomPosition, int roomDepth, Action onEncounterCleared)
    {
        if (trackedEnemies.Count > 0)
            return trackedRoom == roomPosition;

        if (enemyProfiles == null
            || enemyProfiles.profiles == null
            || roomBudgetByDepth == null
            || roomBudgetByDepth.length == 0)
        {
            return false;
        }

        float remainingBudget = roomBudgetByDepth.Evaluate(roomDepth);
        if (float.IsNaN(remainingBudget) || float.IsInfinity(remainingBudget) || remainingBudget <= 0f)
            return false;

        int[] roomSpawnCounts = new int[enemyProfiles.profiles.Count];
        List<GameObject> spawnedEnemies = new List<GameObject>();

        while (TryChooseProfile(remainingBudget, roomSpawnCounts, out int profileIndex, out _))
        {
            if (!TryGetGroundSpawnPoint(out Vector3 spawnPosition, out Quaternion spawnRotation))
                break;

            EnemyProfile selectedProfile = enemyProfiles.profiles[profileIndex];
            GameObject spawnedEnemy = Instantiate(selectedProfile.prefab, spawnPosition, spawnRotation);
            if (spawnedEnemy == null)
                break;

            spawnedEnemies.Add(spawnedEnemy);
            roomSpawnCounts[profileIndex]++;
            remainingBudget -= selectedProfile.difficultyScore;
        }

        if (spawnedEnemies.Count == 0)
            return false;

        trackedEnemies.AddRange(spawnedEnemies);
        BeginTracking(roomPosition, onEncounterCleared);
        return true;
    }

    private bool TryChooseProfile(
        float remainingBudget,
        int[] roomSpawnCounts,
        out int profileIndex,
        out float selectionProbability)
    {
        profileIndex = -1;
        selectionProbability = 0f;
        if (enemyProfiles == null
            || enemyProfiles.profiles == null
            || roomSpawnCounts == null
            || roomSpawnCounts.Length != enemyProfiles.profiles.Count)
        {
            return false;
        }

        double totalWeight = 0d;
        int lastCandidateIndex = -1;

        for (int index = 0; index < enemyProfiles.profiles.Count; index++)
        {
            if (!IsEligibleProfile(index, remainingBudget, roomSpawnCounts))
                continue;

            EnemyProfile candidate = enemyProfiles.profiles[index];
            totalWeight += candidate.weight;
            lastCandidateIndex = index;
        }

        if (totalWeight <= 0d || lastCandidateIndex < 0)
            return false;

        double selection = UnityEngine.Random.value * totalWeight;

        for (int index = 0; index < enemyProfiles.profiles.Count; index++)
        {
            if (!IsEligibleProfile(index, remainingBudget, roomSpawnCounts))
                continue;

            selection -= enemyProfiles.profiles[index].weight;
            if (selection <= 0d)
            {
                profileIndex = index;
                selectionProbability = (float)(enemyProfiles.profiles[index].weight / totalWeight);
                return true;
            }
        }

        profileIndex = lastCandidateIndex;
        selectionProbability = (float)(
            enemyProfiles.profiles[lastCandidateIndex].weight / totalWeight);
        return true;
    }

    private bool IsEligibleProfile(int index, float remainingBudget, int[] roomSpawnCounts)
    {
        if (index < 0 || index >= allowedProfileCount)
            return false;

        EnemyProfile candidate = enemyProfiles.profiles[index];
        return candidate != null
            && candidate.prefab != null
            && IsFinitePositive(candidate.weight)
            && IsFinitePositive(candidate.difficultyScore)
            && roomSpawnCounts[index] < candidate.maxSpawnedPerRoom
            && candidate.difficultyScore <= remainingBudget;
    }

    private static bool IsFinitePositive(float value)
    {
        return value > 0f && !float.IsNaN(value) && !float.IsInfinity(value);
    }

    private void Update()
    {
        if (trackedEnemies.Count == 0)
            return;

        foreach (GameObject trackedEnemy in trackedEnemies)
        {
            if (trackedEnemy != null)
                return;
        }

        trackedEnemies.Clear();
        Action callback = encounterCleared;
        encounterCleared = null;
        callback?.Invoke();
    }

    private void BeginTracking(Vector2Int roomPosition, Action onCleared)
    {
        trackedRoom = roomPosition;
        encounterCleared = onCleared;
    }

    #region Debug Room Plan Generation
#if UNITY_EDITOR
    public void PrepareDebugRoomPlans(IReadOnlyDictionary<Vector2Int, GeneratedRoomData> rooms)
    {
        debugRoomPlans.Clear();
        if (rooms == null)
            return;

        foreach (GeneratedRoomData room in rooms.Values)
        {
            List<RoomMapDebugEnemyPlan> roomPlans = new List<RoomMapDebugEnemyPlan>();

            if (room.IsBossRoom)
            {
                if (profile != null
                    && TryGetGroundSpawnPoint(out Vector3 bossPosition, out Quaternion bossRotation))
                {
                    roomPlans.Add(CreateDebugPlan(
                        profile,
                        bossPosition,
                        bossRotation,
                        1f,
                        0f,
                        true));
                }
            }
            else if (enemyProfiles != null
                && enemyProfiles.profiles != null
                && roomBudgetByDepth != null
                && roomBudgetByDepth.length > 0)
            {
                float remainingBudget = GetDebugRoomBudget(room.Depth);
                int[] roomSpawnCounts = new int[enemyProfiles.profiles.Count];

                while (IsFinitePositive(remainingBudget)
                    && TryChooseProfile(
                        remainingBudget,
                        roomSpawnCounts,
                        out int profileIndex,
                        out float selectionProbability))
                {
                    if (!TryGetGroundSpawnPoint(out Vector3 spawnPosition, out Quaternion spawnRotation))
                        break;

                    EnemyProfile selectedProfile = enemyProfiles.profiles[profileIndex];
                    roomPlans.Add(CreateDebugPlan(
                        selectedProfile,
                        spawnPosition,
                        spawnRotation,
                        selectionProbability,
                        remainingBudget,
                        false));
                    roomSpawnCounts[profileIndex]++;
                    remainingBudget -= selectedProfile.difficultyScore;
                }
            }

            debugRoomPlans[room.GridPosition] = roomPlans;
        }
    }

    public bool SpawnDebugPlannedRoom(Vector2Int roomPosition, Action onEncounterCleared)
    {
        if (trackedEnemies.Count > 0)
            return trackedRoom == roomPosition;

        if (!debugRoomPlans.TryGetValue(roomPosition, out List<RoomMapDebugEnemyPlan> roomPlans))
            return false;

        List<GameObject> spawnedEnemies = new List<GameObject>();
        foreach (RoomMapDebugEnemyPlan plan in roomPlans)
        {
            if (plan.Prefab == null)
                continue;

            GameObject spawnedEnemy = Instantiate(
                plan.Prefab,
                transform.TransformPoint(plan.LocalPosition),
                transform.rotation * plan.LocalRotation);
            if (spawnedEnemy != null)
                spawnedEnemies.Add(spawnedEnemy);
        }

        if (spawnedEnemies.Count == 0)
            return false;

        trackedEnemies.AddRange(spawnedEnemies);
        BeginTracking(roomPosition, onEncounterCleared);
        return true;
    }

    public float GetDebugRoomBudget(int roomDepth)
    {
        if (roomBudgetByDepth == null || roomBudgetByDepth.length == 0)
            return 0f;

        float budget = roomBudgetByDepth.Evaluate(roomDepth);
        return IsFinitePositive(budget) ? budget : 0f;
    }

    private RoomMapDebugEnemyPlan CreateDebugPlan(
        EnemyProfile selectedProfile,
        Vector3 spawnPosition,
        Quaternion spawnRotation,
        float selectionProbability,
        float budgetBeforeSelection,
        bool isFixedProfileSelection)
    {
        return new RoomMapDebugEnemyPlan(
            selectedProfile.prefab,
            selectedProfile.difficultyScore,
            selectedProfile.weight,
            selectionProbability,
            budgetBeforeSelection,
            isFixedProfileSelection,
            transform.InverseTransformPoint(spawnPosition),
            Quaternion.Inverse(transform.rotation) * spawnRotation);
    }
#endif
    #endregion

    private bool TryGetGroundSpawnPoint(out Vector3 spawnPosition, out Quaternion spawnRotation)
    {
        Transform points = spawnPoints != null ? spawnPoints : transform.Find("Spawns");
        if (points == null || points.childCount == 0)
        {
            if (TryRaycastSpawnPoint(transform, out spawnPosition))
            {
                spawnRotation = transform.rotation;
                return true;
            }

            Debug.LogWarning($"EnemySpawner found no ground below '{transform.name}'.", this);
            spawnRotation = Quaternion.identity;
            return false;
        }

        int startIndex = UnityEngine.Random.Range(0, points.childCount);
        for (int offset = 0; offset < points.childCount; offset++)
        {
            Transform point = points.GetChild((startIndex + offset) % points.childCount);
            if (!TryRaycastSpawnPoint(point, out spawnPosition))
                continue;

            spawnRotation = point.rotation;
            return true;
        }

        Debug.LogWarning($"EnemySpawner found no ground below any spawn point in '{points.name}'.", this);
        spawnPosition = Vector3.zero;
        spawnRotation = Quaternion.identity;
        return false;
    }

    private bool TryRaycastSpawnPoint(Transform spawnPoint, out Vector3 spawnPosition)
    {
        Vector3 rayOrigin = spawnPoint.position + Vector3.up * groundRaycastHeight;
        if (Physics.Raycast(
                rayOrigin,
                Vector3.down,
                out RaycastHit groundHit,
                groundRaycastDistance,
                groundRaycastLayers,
                QueryTriggerInteraction.Ignore))
        {
            spawnPosition = groundHit.point;
            return true;
        }

        spawnPosition = Vector3.zero;
        return false;
    }
}
