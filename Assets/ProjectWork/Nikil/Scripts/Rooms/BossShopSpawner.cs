using System.Collections;
using UnityEngine;

public sealed class BossShopSpawner : MonoBehaviour
{
    [SerializeField] private GameObject shopPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private string shopSpawnSfx = "Shop Spawn";

    private bool spawnRequested;

    public void SpawnShop()
    {
        if (spawnRequested)
            return;

        if (shopPrefab == null || spawnPoint == null)
        {
            Debug.LogError("Boss shop needs a prefab and spawn point assigned in the scene.", this);
            return;
        }

        spawnRequested = true;
        StartCoroutine(SpawnWhenPlayerIsClear());
    }

    private IEnumerator SpawnWhenPlayerIsClear()
    {
        BoxCollider[] shopColliders = shopPrefab.GetComponents<BoxCollider>();
        if (shopColliders.Length == 0)
        {
            Debug.LogError("Boss shop prefab has no physical/trigger BoxColliders.", this);
            yield break;
        }

        yield return null;
        while (PlayerScript.ps != null && IsPlayerOverlapping(shopColliders, PlayerScript.ps.transform))
            yield return null;

        Vector3 position = spawnPoint.position;
        Instantiate(shopPrefab, position, spawnPoint.rotation);
        AudioManager.instance?.PlaySFXAtPosition(shopSpawnSfx, position);
    }

    private bool IsPlayerOverlapping(BoxCollider[] shopColliders, Transform player)
    {
        Physics.SyncTransforms();
        Vector3 scale = shopPrefab.transform.localScale;
        foreach (BoxCollider box in shopColliders)
        {
            if (!box.enabled)
                continue;

            Vector3 halfExtents = Vector3.Scale(box.size * 0.5f,
                new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
            Collider[] overlaps = Physics.OverlapBox(
                spawnPoint.position + spawnPoint.rotation * Vector3.Scale(box.center, scale),
                halfExtents, spawnPoint.rotation, ~0, QueryTriggerInteraction.Collide);

            foreach (Collider overlap in overlaps)
            {
                if (overlap.transform == player || overlap.transform.IsChildOf(player))
                    return true;
            }
        }

        return false;
    }
}
