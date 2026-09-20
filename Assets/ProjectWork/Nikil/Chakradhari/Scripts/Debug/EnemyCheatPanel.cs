namespace Nikil.Chakradhari
{
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("Debug/Enemy Cheat Panel")]
[DisallowMultipleComponent]
public class EnemyCheatPanel : MonoBehaviour
{
    static EnemyCheatPanel activePanel;
    [SerializeField] bool includeInactiveEnemies;
    readonly List<MonoBehaviour> spawnedEnemies = new List<MonoBehaviour>();

    public bool IncludeInactiveEnemies => includeInactiveEnemies;

    void Awake()
    {
        if (activePanel != null && activePanel != this)
        {
            Destroy(gameObject);
            return;
        }

        activePanel = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        RefreshEnemyList();
        InvokeRepeating(nameof(RefreshEnemyList), 1f, 1f);
    }

    void OnDisable()
    {
        CancelInvoke(nameof(RefreshEnemyList));
    }

    void OnDestroy()
    {
        if (activePanel == this)
        {
            activePanel = null;
        }
    }

    public List<MonoBehaviour> GetSpawnedEnemies()
    {
        List<MonoBehaviour> liveEnemies = new List<MonoBehaviour>();

        foreach (MonoBehaviour enemy in spawnedEnemies)
        {
            if (enemy != null)
            {
                liveEnemies.Add(enemy);
            }
        }

        return liveEnemies;
    }

    void RefreshEnemyList()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        MonoBehaviour[] components = FindObjectsOfType<MonoBehaviour>(includeInactiveEnemies);
        spawnedEnemies.Clear();
        HashSet<GameObject> enemyObjects = new HashSet<GameObject>();

        foreach (MonoBehaviour component in components)
        {
            if (component is EnemyHealthScript)
            {
                spawnedEnemies.Add(component);
                enemyObjects.Add(component.gameObject);
            }
        }

        foreach (MonoBehaviour component in components)
        {
            if (component is IEnemyHealth && enemyObjects.Add(component.gameObject))
            {
                spawnedEnemies.Add(component);
            }
        }
    }

    public void KillEnemy(MonoBehaviour enemy)
    {
        if (!Application.isPlaying || enemy == null)
        {
            return;
        }

        if (enemy is EnemyHealthScript enemyHealthScript)
        {
            enemyHealthScript.TakeDamage(float.MaxValue);
        }
        else if (enemy is IEnemyHealth enemyHealth)
        {
            enemyHealth.Die();
        }
    }

    public void KillAllEnemies()
    {
        List<MonoBehaviour> enemies = GetSpawnedEnemies();

        foreach (MonoBehaviour enemy in enemies)
        {
            KillEnemy(enemy);
        }
    }
}
}
