using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class RoomNavigator : MonoBehaviour
{
    [SerializeField] private RoomGenerator roomGenerator;
    [SerializeField] private Room visibleRoom;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject shopPrefab;
    [SerializeField] private Vector3 shopLocalOffset = new Vector3(0f, 1.5f, 0f);
    [SerializeField, Min(1)] private int roomsPerShop = 2;
    [SerializeField] private string shopSpawnSfx = "Shop Spawn";

    private EnemySpawner enemySpawner;
    private Vector2Int currentGridPosition;
    private PlayerInput playerInput;
    private bool isTransitioning;
    private bool transitionStateCaptured;
    private bool playerInputWasEnabled;
    private BoxCollider[] shopColliders;
    private GameObject activeShop;
    private Coroutine pendingShopSpawn;
    private int roomsClearedSinceShop;

    public bool IsInitialized { get; private set; }
    public bool IsTransitioning => isTransitioning;
    public Vector2Int CurrentGridPosition => currentGridPosition;

    private void Awake()
    {
        if (roomGenerator == null)
            roomGenerator = FindFirstObjectByType<RoomGenerator>();

        if (visibleRoom == null)
            visibleRoom = FindFirstObjectByType<Room>();

        enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (PlayerScript.ps != null)
            player = PlayerScript.ps.transform;

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player != null)
        {
            playerInput = player.GetComponent<PlayerInput>();
        }

        if (shopPrefab != null)
            shopColliders = shopPrefab.GetComponents<BoxCollider>();
    }

    private void Start()
    {
        if (PlayerScript.ps != null)
        {
            player = PlayerScript.ps.transform;
            playerInput = player.GetComponent<PlayerInput>();
            CameraScript sceneCamera = FindFirstObjectByType<CameraScript>();
            if (sceneCamera != null)
            {
                PlayerScript.ps.cameraScript = sceneCamera;
                sceneCamera.player = player;
                sceneCamera.SetupOffsets(PlayerScript.ps.offset0);
                sceneCamera.enabled = true;
                if (PlayerScript.ps.healthScript != null)
                    PlayerScript.ps.healthScript.enabled = true;
            }
        }

        if (roomGenerator == null
            || visibleRoom == null
            || player == null
            || playerInput == null)
        {
            Debug.LogError(
                "RoomNavigator requires a RoomGenerator, visible Room, and Player-tagged object with PlayerInput.",
                this);
            enabled = false;
            return;
        }

        ScoreManager.Instance?.BeginFloor(
            SceneManager.GetActiveScene().name == "RoomGen_Floor2" ? 2 : 1, this);
        StartCoroutine(InitializeWhenGenerated());
    }

    public bool TryNavigate(RoomDoors exitDoor)
    {
        if (isTransitioning || FadeTransition.Instance == null)
            return false;

        if (!roomGenerator.TryGetRoom(currentGridPosition, out GeneratedRoomData currentRoom)
            || (currentRoom.ConnectedDoors & exitDoor) == 0)
        {
            return false;
        }

        Vector2Int destinationPosition = currentGridPosition + roomGenerator.GetGridOffset(exitDoor);
        if (!roomGenerator.TryGetRoom(destinationPosition, out GeneratedRoomData destination))
            return false;

        RemoveActiveShop();
        StartCoroutine(Transition(destination));
        return true;
    }

    private IEnumerator InitializeWhenGenerated()
    {
        while (roomGenerator.GeneratedRoomCount == 0)
            yield return null;

        if (roomGenerator.TryGetRoom(Vector2Int.zero, out GeneratedRoomData startRoom))
            ApplyRoom(startRoom);
    }

    private IEnumerator Transition(GeneratedRoomData destination)
    {
        isTransitioning = true;

        FadeTransition fade = FadeTransition.Instance;
        playerInputWasEnabled = playerInput.enabled;
        transitionStateCaptured = true;
        playerInput.enabled = false;

        fade.FadeIn();
        yield return new WaitUntil(() => !fade.IsFading);

        if (destination.IsBossRoom)
        {
            ScoreManager.Instance?.EndFloor(true);
            RestorePlayerState();
            isTransitioning = false;

            if (LevelLoader.instance == null)
            {
                Debug.LogError("The boss transition requires the persistent LevelLoader from the main menu.", this);
                fade.FadeOut();
                yield break;
            }

            LevelLoader.instance.LoadNextLevel();
            yield break;
        }

        ApplyRoom(destination);
        ResetPlayerToRoomCenter();

        fade.FadeOut();
        yield return new WaitUntil(() => !fade.IsFading);

        RestorePlayerState();
        isTransitioning = false;
    }

    private void ApplyRoom(GeneratedRoomData room)
    {
        currentGridPosition = room.GridPosition;
        // The entrance is a safe room, not the first combat encounter.
        if (room.GridPosition == Vector2Int.zero && !room.IsCleared)
            room.MarkCleared();

        visibleRoom.SetDoorState(room.ConnectedDoors, room.ConnectedDoors, room.IsLocked);
        IsInitialized = true;

        if (!room.IsLocked)
            return;

        #region Debug Planned Encounter
#if UNITY_EDITOR
        bool spawnedEncounter = enemySpawner != null
            && enemySpawner.SpawnDebugPlannedRoom(
                room.GridPosition,
                () => ClearRoom(room, true));
#else
        bool spawnedEncounter = enemySpawner != null
            && (room.IsBossRoom
                ? enemySpawner.SpawnForRoom(room.GridPosition, () => ClearRoom(room, true))
                : enemySpawner.SpawnBudgetedForRoom(
                    room.GridPosition,
                    room.Depth,
                    () => ClearRoom(room, true)));
#endif
        #endregion

        if (spawnedEncounter)
        {
            ScoreManager.Instance?.BeginEncounter();
            AudioManager.instance?.SetFloorCombat(true);
            return;
        }

        ClearRoom(room, false);
    }

    private void ClearRoom(GeneratedRoomData room, bool defeatedEncounter)
    {
        if (room.IsCleared)
            return;

        room.MarkCleared();
        AudioManager.instance?.SetFloorCombat(false);

        if (currentGridPosition == room.GridPosition)
            visibleRoom.SetDoorState(room.ConnectedDoors, room.ConnectedDoors, false);

        if (defeatedEncounter && !room.IsBossRoom)
        {
            ScoreManager.Instance?.CompleteRoom();
            if (PlayerScript.ps != null && PlayerScript.ps.buffManager != null)
                PlayerScript.ps.buffManager.RecordRoomClear();
            roomsClearedSinceShop++;
            if (roomsClearedSinceShop >= roomsPerShop)
            {
                roomsClearedSinceShop = 0;
                SpawnShop();
            }
        }
    }

    private void SpawnShop()
    {
        RemoveActiveShop();

        if (shopPrefab == null || shopColliders == null || shopColliders.Length == 0)
        {
            Debug.LogWarning("RoomNavigator needs a shop prefab with its physical and trigger colliders assigned.", this);
            return;
        }

        pendingShopSpawn = StartCoroutine(SpawnShopWhenClear(currentGridPosition));
    }

    private IEnumerator SpawnShopWhenClear(Vector2Int roomPosition)
    {
        // StartCoroutine runs until the first yield before returning its handle.
        yield return null;

        Vector3 shopPosition = visibleRoom.transform.TransformPoint(shopLocalOffset);
        Quaternion shopRotation = visibleRoom.transform.rotation;

        // Both the physical collider and the ShopZone trigger must be clear.
        // Checking collider overlap, rather than the player's pivot, also keeps the
        // shop from appearing while just part of the player is inside its trigger.
        while (currentGridPosition == roomPosition && IsPlayerOverlappingShop(shopPosition, shopRotation))
            yield return null;

        pendingShopSpawn = null;
        if (isTransitioning || currentGridPosition != roomPosition)
            yield break;

        activeShop = Instantiate(shopPrefab, shopPosition, shopRotation);
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFXAtPosition(shopSpawnSfx, shopPosition);
    }

    private bool IsPlayerOverlappingShop(Vector3 shopPosition, Quaternion shopRotation)
    {
        Physics.SyncTransforms();

        Vector3 scale = shopPrefab.transform.localScale;
        foreach (BoxCollider box in shopColliders)
        {
            if (!box.enabled)
                continue;

            Vector3 halfExtents = Vector3.Scale(
                box.size * 0.5f,
                new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
            Collider[] overlaps = Physics.OverlapBox(
                shopPosition + shopRotation * Vector3.Scale(box.center, scale),
                halfExtents,
                shopRotation,
                ~0,
                QueryTriggerInteraction.Collide);

            foreach (Collider overlap in overlaps)
            {
                if (overlap.transform == player || overlap.transform.IsChildOf(player))
                    return true;
            }
        }

        return false;
    }

    private void RemoveActiveShop()
    {
        if (pendingShopSpawn != null)
        {
            StopCoroutine(pendingShopSpawn);
            pendingShopSpawn = null;
        }

        if (activeShop != null)
        {
            UIController controller = UIController.getInstance();
            PG_StoreUI storeUI = controller != null ? controller.storeUiScript : null;
            if (storeUI != null && storeUI.gameObject.activeSelf)
                storeUI.StoreUI(false);

            Destroy(activeShop);
            activeShop = null;
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        RemoveActiveShop();
        RestorePlayerState();
        isTransitioning = false;

        if (FadeTransition.Instance != null)
            FadeTransition.Instance.FadeOut();
    }

    private void RestorePlayerState()
    {
        if (!transitionStateCaptured)
            return;

        if (playerInput != null)
            playerInput.enabled = playerInputWasEnabled;

        transitionStateCaptured = false;
    }

    private void ResetPlayerToRoomCenter()
    {
        Vector3 roomCenter = visibleRoom.transform.position;
        Vector3 playerPosition = player.position;
        player.position = new Vector3(roomCenter.x, playerPosition.y, roomCenter.z);
        Physics.SyncTransforms();
    }
}
