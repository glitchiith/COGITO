using System;
using System.Collections.Generic;
using Nikil.Chakradhari;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    private class EnemySpawnOption
    {
        public GameObject prefab;
        [Min(0f)] public float weight = 1f;
        [Min(0f)] public float difficultyScore = 1f;
    }

    private class TrackedEnemy
    {
        public GameObject instance;
        public IEnemyDefeatNotifier defeatNotifier;
        public Action defeatHandler;
    }

    #region References

    [Header("References")]
    [SerializeField] private List<EnemySpawnOption> enemyOptions = new List<EnemySpawnOption>();
    [SerializeField] private Transform spawns;

    [Header("Spawning")]
    [SerializeField] private AnimationCurve enemyCountByDepth = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(1f, 2f),
        new Keyframe(2f, 3f),
        new Keyframe(4f, 4f),
        new Keyframe(8f, 5f));
    [SerializeField, Min(0f)] private float difficultyBudgetPerEnemy = 2f;
    [SerializeField] private float raycastHeight = 50f;
    [SerializeField] private float raycastDistance = 100f;
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private float spawnHeightAboveGround;

    #endregion

    #region Runtime State

    private readonly HashSet<Vector2Int> clearedRooms = new HashSet<Vector2Int>();
    private readonly List<TrackedEnemy> trackedEnemies = new List<TrackedEnemy>();
    private Vector2Int activeRoomPosition;
    private bool hasActiveRoom;
    private bool isCleaningUp;

    #endregion

    #region Room Encounters

    public event Action<Vector2Int> EncounterCleared;

    public bool IsRoomCleared(Vector2Int roomPosition)
    {
        return clearedRooms.Contains(roomPosition);
    }

    public bool EnterRoom(Vector2Int roomPosition, int structuralDepth)
    {
        ClearActiveEnemies();
        activeRoomPosition = roomPosition;
        hasActiveRoom = true;

        if (clearedRooms.Contains(roomPosition))
            return true;

        int enemyCount = EvaluateEnemyCount(structuralDepth);
        if (!TrySpawnEncounter(enemyCount))
        {
            hasActiveRoom = false;
            Debug.LogError("EnemySpawner could not start the room encounter; doors will remain usable.", this);
            return false;
        }

        return true;
    }

    private int EvaluateEnemyCount(int structuralDepth)
    {
        if (enemyCountByDepth == null || enemyCountByDepth.keys.Length == 0)
        {
            Debug.LogError("EnemySpawner has no enemy count curve configured.", this);
            return 0;
        }

        Keyframe[] keys = enemyCountByDepth.keys;
        float clampedDepth = Mathf.Clamp(structuralDepth, keys[0].time, keys[keys.Length - 1].time);
        return Mathf.Max(1, Mathf.RoundToInt(enemyCountByDepth.Evaluate(clampedDepth)));
    }

    private void CompleteEncounterIfEmpty()
    {
        if (isCleaningUp || trackedEnemies.Count != 0 || !hasActiveRoom)
            return;

        Vector2Int completedRoom = activeRoomPosition;
        bool roomWasAdded = clearedRooms.Add(completedRoom);
        hasActiveRoom = false;
        if (roomWasAdded)
            EncounterCleared?.Invoke(completedRoom);
    }

    #endregion

    #region Spawning

    private bool TrySpawnEncounter(int enemyCount)
    {
        if (enemyCount <= 0)
            return false;

        List<EnemySpawnOption> validOptions = GetValidEnemyOptions();
        if (validOptions.Count == 0)
        {
            Debug.LogWarning("EnemySpawner has no enemy prefabs with positive weights and non-negative difficulty scores assigned.", this);
            return false;
        }

        if (spawns == null || spawns.childCount == 0)
        {
            Debug.LogWarning("EnemySpawner has no spawn points assigned.", this);
            return false;
        }

        if (!IsFinite(difficultyBudgetPerEnemy) || difficultyBudgetPerEnemy < 0f)
        {
            Debug.LogError("EnemySpawner has an invalid difficulty budget per enemy configured.", this);
            ClearActiveEnemies();
            return false;
        }

        float totalDifficultyBudget = enemyCount * difficultyBudgetPerEnemy;
        if (!IsFinite(totalDifficultyBudget))
        {
            Debug.LogError("EnemySpawner difficulty budget overflowed for the requested encounter.", this);
            ClearActiveEnemies();
            return false;
        }

        List<EnemySpawnOption> selectedOptions = SelectEnemyOptions(validOptions, enemyCount);
        List<Vector3> spawnPositions = new List<Vector3>(selectedOptions.Count);
        for (int index = 0; index < selectedOptions.Count; index++)
        {
            Transform spawnPoint = spawns.GetChild(index % spawns.childCount);
            Vector3 rayOrigin = new Vector3(
                spawnPoint.position.x,
                spawnPoint.position.y + raycastHeight,
                spawnPoint.position.z);

            if (!Physics.Raycast(
                    rayOrigin,
                    Vector3.down,
                    out RaycastHit hit,
                    raycastDistance,
                    groundLayers,
                    QueryTriggerInteraction.Ignore))
            {
                Debug.LogWarning($"EnemySpawner found no ground below spawn point '{spawnPoint.name}'.", this);
                ClearActiveEnemies();
                Debug.LogError("EnemySpawner could not place any enemies for the room encounter.", this);
                return false;
            }

            spawnPositions.Add(hit.point + Vector3.up * spawnHeightAboveGround);
        }

        for (int index = 0; index < selectedOptions.Count; index++)
        {
            Transform spawnPoint = spawns.GetChild(index % spawns.childCount);
            GameObject spawnedEnemy = Instantiate(
                selectedOptions[index].prefab,
                spawnPositions[index],
                spawnPoint.rotation,
                transform);
            TrackEnemy(spawnedEnemy);
        }

        if (trackedEnemies.Count != selectedOptions.Count)
        {
            ClearActiveEnemies();
            Debug.LogError("EnemySpawner could not place any enemies for the room encounter.", this);
            return false;
        }

        return true;
    }

    private List<EnemySpawnOption> GetValidEnemyOptions()
    {
        List<EnemySpawnOption> validOptions = new List<EnemySpawnOption>();
        if (enemyOptions == null)
            return validOptions;

        foreach (EnemySpawnOption option in enemyOptions)
        {
            if (option == null || option.prefab == null || !IsFinite(option.weight) || option.weight <= 0f)
                continue;
            if (!IsFinite(option.difficultyScore) || option.difficultyScore < 0f)
                continue;

            validOptions.Add(option);
        }

        return validOptions;
    }

    private List<EnemySpawnOption> SelectEnemyOptions(List<EnemySpawnOption> validOptions, int enemyCount)
    {
        List<EnemySpawnOption> selectedOptions = new List<EnemySpawnOption>(enemyCount);
        EnemySpawnOption lowestScoreOption = validOptions[0];
        for (int index = 1; index < validOptions.Count; index++)
        {
            if (validOptions[index].difficultyScore < lowestScoreOption.difficultyScore)
                lowestScoreOption = validOptions[index];
        }

        float minimumScore = lowestScoreOption.difficultyScore;
        float remainingBudget = enemyCount * difficultyBudgetPerEnemy;
        float minimumTotalScore = enemyCount * minimumScore;
        bool budgetBelowMinimum = float.IsNaN(remainingBudget) || remainingBudget < minimumTotalScore;
        if (budgetBelowMinimum)
        {
            Debug.LogWarning("EnemySpawner difficulty budget is below the minimum encounter cost; using the lowest-score enemy for every slot.", this);
        }

        for (int slot = 0; slot < enemyCount; slot++)
        {
            if (budgetBelowMinimum)
            {
                selectedOptions.Add(lowestScoreOption);
                remainingBudget -= lowestScoreOption.difficultyScore;
                continue;
            }

            int remainingSlots = enemyCount - slot - 1;
            float highestAllowedScore = remainingBudget - minimumScore * remainingSlots;
            List<EnemySpawnOption> candidates = new List<EnemySpawnOption>();
            foreach (EnemySpawnOption option in validOptions)
            {
                if (option.difficultyScore <= highestAllowedScore)
                    candidates.Add(option);
            }

            EnemySpawnOption selectedOption = candidates.Count == 0
                ? lowestScoreOption
                : SelectWeightedOption(candidates);
            selectedOptions.Add(selectedOption);
            remainingBudget -= selectedOption.difficultyScore;
        }

        return selectedOptions;
    }

    private EnemySpawnOption SelectWeightedOption(List<EnemySpawnOption> options)
    {
        double totalWeight = 0d;
        foreach (EnemySpawnOption option in options)
            totalWeight += option.weight;

        if (double.IsNaN(totalWeight) || double.IsInfinity(totalWeight) || totalWeight <= 0d)
            return options[0];

        float maximumWeight = 0f;
        foreach (EnemySpawnOption option in options)
        {
            if (option.weight > maximumWeight)
                maximumWeight = option.weight;
        }

        double normalizedTotalWeight = 0d;
        foreach (EnemySpawnOption option in options)
            normalizedTotalWeight += option.weight / maximumWeight;

        if (double.IsNaN(normalizedTotalWeight) || double.IsInfinity(normalizedTotalWeight) || normalizedTotalWeight <= 0d || normalizedTotalWeight > float.MaxValue)
            return options[0];

        float randomWeight = UnityEngine.Random.Range(0f, (float)normalizedTotalWeight);
        foreach (EnemySpawnOption option in options)
        {
            float normalizedWeight = option.weight / maximumWeight;
            if (randomWeight < normalizedWeight)
                return option;

            randomWeight -= normalizedWeight;
        }

        return options[options.Count - 1];
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    #endregion

    #region Enemy Tracking

    private void TrackEnemy(GameObject instance)
    {
        TrackedEnemy trackedEnemy = new TrackedEnemy
        {
            instance = instance
        };

        MonoBehaviour[] components = instance.GetComponentsInChildren<MonoBehaviour>(true);
        foreach (MonoBehaviour component in components)
        {
            if (component == null)
                continue;

            IEnemyDefeatNotifier defeatNotifier = component as IEnemyDefeatNotifier;
            if (defeatNotifier == null)
                continue;

            trackedEnemy.defeatNotifier = defeatNotifier;
            break;
        }

        trackedEnemies.Add(trackedEnemy);
        if (trackedEnemy.defeatNotifier != null)
        {
            trackedEnemy.defeatHandler = () => HandleEnemyDefeated(trackedEnemy);
            trackedEnemy.defeatNotifier.Defeated += trackedEnemy.defeatHandler;
        }
    }

    private void HandleEnemyDefeated(TrackedEnemy trackedEnemy)
    {
        if (isCleaningUp || trackedEnemy == null)
            return;

        int trackedIndex = trackedEnemies.IndexOf(trackedEnemy);
        if (trackedIndex < 0)
            return;

        UnsubscribeDefeatHandler(trackedEnemy);
        trackedEnemies.RemoveAt(trackedIndex);
        CompleteEncounterIfEmpty();
    }

    private void UnsubscribeDefeatHandler(TrackedEnemy trackedEnemy)
    {
        if (trackedEnemy.defeatNotifier == null || trackedEnemy.defeatHandler == null)
            return;

        trackedEnemy.defeatNotifier.Defeated -= trackedEnemy.defeatHandler;
        trackedEnemy.defeatHandler = null;
    }

    private void ClearActiveEnemies()
    {
        foreach (TrackedEnemy trackedEnemy in trackedEnemies)
            UnsubscribeDefeatHandler(trackedEnemy);

        isCleaningUp = true;
        try
        {
            foreach (TrackedEnemy trackedEnemy in trackedEnemies)
            {
                if (trackedEnemy.instance != null)
                    Destroy(trackedEnemy.instance);
            }

            trackedEnemies.Clear();
        }
        finally
        {
            isCleaningUp = false;
        }
    }

    private void Update()
    {
        if (isCleaningUp || !hasActiveRoom)
            return;

        for (int index = trackedEnemies.Count - 1; index >= 0; index--)
        {
            if (trackedEnemies[index].instance == null)
                HandleEnemyDefeated(trackedEnemies[index]);
        }
    }

    private void OnDisable()
    {
        ClearActiveEnemies();
        hasActiveRoom = false;
    }

    #endregion
}
