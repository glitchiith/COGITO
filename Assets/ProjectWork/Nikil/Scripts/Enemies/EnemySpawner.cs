using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    private class EnemySpawnOption
    {
        public GameObject prefab;
        [Min(0f)] public float weight = 1f;
    }

    #region References

    [Header("References")]
    [SerializeField] private List<EnemySpawnOption> enemyOptions = new List<EnemySpawnOption>();
    [SerializeField] private Transform spawns;

    [Header("Spawning")]
    [SerializeField] private bool allowMultipleSpawns;
    [SerializeField] private float raycastHeight = 50f;
    [SerializeField] private float raycastDistance = 100f;
    [SerializeField] private LayerMask groundLayers = ~0;
    [SerializeField] private float spawnHeightAboveGround;

    #endregion

    #region Runtime State

    private bool hasSpawned;
    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();

    #endregion

    #region Spawning

    public void ResetForRoom()
    {
        ClearSpawnedEnemies();
        hasSpawned = false;
        SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        if (!allowMultipleSpawns && hasSpawned)
            return;

        if (!HasValidEnemyOptions())
        {
            Debug.LogWarning("EnemySpawner has no enemy prefabs with positive weights assigned.", this);
            return;
        }

        if (spawns == null)
        {
            Debug.LogWarning("EnemySpawner has no spawns reference assigned.", this);
            return;
        }

        for (int i = 0; i < spawns.childCount; i++)
        {
            Transform spawnPoint = spawns.GetChild(i);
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
                continue;
            }

            TryGetRandomEnemyPrefab(out GameObject enemyPrefab);
            Vector3 spawnPosition = hit.point + Vector3.up * spawnHeightAboveGround;
            GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPosition, spawnPoint.rotation, transform);
            spawnedEnemies.Add(spawnedEnemy);
        }

        hasSpawned = true;
    }

    private void ClearSpawnedEnemies()
    {
        for (int index = spawnedEnemies.Count - 1; index >= 0; index--)
        {
            if (spawnedEnemies[index] != null)
                Destroy(spawnedEnemies[index]);
        }

        spawnedEnemies.Clear();
    }

    private bool HasValidEnemyOptions()
    {
        if (enemyOptions == null)
            return false;

        foreach (EnemySpawnOption option in enemyOptions)
        {
            if (option != null && option.prefab != null && option.weight > 0f)
                return true;
        }

        return false;
    }

    private bool TryGetRandomEnemyPrefab(out GameObject selectedPrefab)
    {
        selectedPrefab = null;
        float totalWeight = 0f;
        GameObject fallbackPrefab = null;

        foreach (EnemySpawnOption option in enemyOptions)
        {
            if (option == null || option.prefab == null || option.weight <= 0f)
                continue;

            totalWeight += option.weight;
            fallbackPrefab = option.prefab;
        }

        if (totalWeight <= 0f)
            return false;

        float randomWeight = Random.Range(0f, totalWeight);
        foreach (EnemySpawnOption option in enemyOptions)
        {
            if (option == null || option.prefab == null || option.weight <= 0f)
                continue;

            if (randomWeight < option.weight)
            {
                selectedPrefab = option.prefab;
                return true;
            }

            randomWeight -= option.weight;
        }

        selectedPrefab = fallbackPrefab;
        return selectedPrefab != null;
    }

    #endregion
}
