using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class RoomNavigator : MonoBehaviour
{
    [SerializeField] private RoomGenerator roomGenerator;
    [SerializeField] private Room visibleRoom;
    [SerializeField] private Transform player;
    [SerializeField] private EnemySpawner enemySpawner;

    private Vector2Int currentGridPosition;
    private PlayerInput playerInput;
    private NikilPlayerController playerController;
    private bool isTransitioning;
    private bool transitionStateCaptured;
    private bool playerInputWasEnabled;
    private bool playerControllerWasEnabled;

    public bool IsInitialized { get; private set; }
    public Vector2Int CurrentGridPosition => currentGridPosition;

    private void Awake()
    {
        if (roomGenerator == null)
            roomGenerator = FindFirstObjectByType<RoomGenerator>();

        if (visibleRoom == null)
            visibleRoom = FindFirstObjectByType<Room>();

        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<EnemySpawner>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player != null)
        {
            playerInput = player.GetComponent<PlayerInput>();
            playerController = player.GetComponent<NikilPlayerController>();
        }
    }

    private void Start()
    {
        if (roomGenerator == null
            || visibleRoom == null
            || player == null
            || playerInput == null
            || playerController == null)
        {
            Debug.LogError(
                "RoomNavigator requires a RoomGenerator, visible Room, and Player-tagged object with PlayerInput and NikilPlayerController.",
                this);
            enabled = false;
            return;
        }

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
        playerControllerWasEnabled = playerController.enabled;
        transitionStateCaptured = true;
        playerInput.enabled = false;
        playerController.enabled = false;

        fade.FadeIn();
        yield return new WaitUntil(() => !fade.IsFading);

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
        visibleRoom.SetDoorState(room.Doors, room.ConnectedDoors);
        if (enemySpawner != null)
            enemySpawner.ResetForRoom();
        IsInitialized = true;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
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

        if (playerController != null)
            playerController.enabled = playerControllerWasEnabled;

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
