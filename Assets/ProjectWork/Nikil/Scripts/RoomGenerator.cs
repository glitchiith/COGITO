using System.Collections.Generic;
using UnityEngine;

public sealed class GeneratedRoomData
{
    public Room RoomPrefab { get; }
    public Vector2Int GridPosition { get; }
    public int Depth { get; }
    public RoomDoors Doors { get; }
    public RoomType RoomType { get; }
    public RoomDoors ConnectedDoors { get; private set; }
    public RoomDoors TerminatedDoors { get; private set; }

    public GeneratedRoomData(Room roomPrefab, Vector2Int gridPosition, int depth)
    {
        RoomPrefab = roomPrefab;
        GridPosition = gridPosition;
        Depth = depth;
        Doors = roomPrefab.GetDoors();
        RoomType = roomPrefab.GetRoomType();
    }

    public bool HasDoors(RoomDoors door)
    {
        return (Doors & door) != 0;
    }

    internal void MarkConnected(RoomDoors door)
    {
        ConnectedDoors |= door;
    }

    internal void MarkTerminated(RoomDoors door)
    {
        TerminatedDoors |= door;
    }
}

public class RoomGenerator : MonoBehaviour
{
    #region Configuration

    [Header("References")]
    [SerializeField] private RoomLibrary roomLibrary;
    [SerializeField] private Room startRoomPrefab;

    [Header("Generation")]
    [SerializeField] private bool generateOnStart = true;
    [SerializeField, Min(1)] private int minTotalRooms = 6;
    [SerializeField, Min(1)] private int maxTotalRooms = 18;
    [SerializeField, Min(0)] private int minBranches = 0;
    [SerializeField, Min(0)] private int maxBranches = 6;
    [SerializeField] private int maxDepth = 8;
    [SerializeField, Range(0f, 1f)] private float branchChance = 0.2f;
    [SerializeField] private AnimationCurve terminationChanceByDepth = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(1f, 0.05f),
        new Keyframe(2f, 0.1f),
        new Keyframe(3f, 0.15f),
        new Keyframe(4f, 0.2f),
        new Keyframe(5f, 0.3f),
        new Keyframe(6f, 0.4f),
        new Keyframe(7f, 0.6f),
        new Keyframe(8f, 1f)
    );

    [Header("Grid Direction")]
    [SerializeField] private Vector2Int northGridOffset = new Vector2Int(0, 1);
    [SerializeField] private Vector2Int southGridOffset = new Vector2Int(0, -1);
    [SerializeField] private Vector2Int eastGridOffset = new Vector2Int(1, 0);
    [SerializeField] private Vector2Int westGridOffset = new Vector2Int(-1, 0);

    #endregion

    #region Runtime State

    private static readonly RoomDoors[] DoorDirections =
    {
        RoomDoors.North,
        RoomDoors.South,
        RoomDoors.East,
        RoomDoors.West
    };

    private readonly Dictionary<Vector2Int, GeneratedRoomData> generatedRooms = new Dictionary<Vector2Int, GeneratedRoomData>();
    private readonly List<RoomConnection> unresolvedConnections = new List<RoomConnection>();
    private int generatedBranchCount;

    private sealed class RoomConnection
    {
        public GeneratedRoomData SourceRoom;
        public RoomDoors SourceDoor;
        public bool IsBranch;
    }

    public IReadOnlyDictionary<Vector2Int, GeneratedRoomData> GeneratedMap => generatedRooms;
    public int GeneratedRoomCount => generatedRooms.Count;

    public bool TryGetRoom(Vector2Int gridPosition, out GeneratedRoomData room)
    {
        return generatedRooms.TryGetValue(gridPosition, out room);
    }

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        if (generateOnStart)
            Generate();
    }

    #endregion

    #region Generation

    public void Generate()
    {
        if (!ValidateConfiguration())
            return;

        if (generatedRooms.Count > 0)
        {
            Debug.LogWarning("RoomGenerator has already generated a level.");
            return;
        }

        GeneratedRoomData generatedStartRoom = new GeneratedRoomData(
            startRoomPrefab,
            Vector2Int.zero,
            0);

        generatedRooms.Add(generatedStartRoom.GridPosition, generatedStartRoom);

        EnqueueOutgoingConnections(generatedStartRoom, RoomDoors.None);

        while (unresolvedConnections.Count > 0)
        {
            int connectionIndex = FindNextConnectionIndex();
            RoomConnection connection = unresolvedConnections[connectionIndex];
            unresolvedConnections.RemoveAt(connectionIndex);

            if (!IsConnectionAvailable(connection))
                continue;

            GenerateConnection(connection);
        }

        if (generatedRooms.Count < minTotalRooms)
        {
            Debug.LogWarning($"RoomGenerator could only generate {generatedRooms.Count} of the requested minimum {minTotalRooms} rooms.");
        }

        if (generatedBranchCount < minBranches)
        {
            Debug.LogWarning($"RoomGenerator could only generate {generatedBranchCount} of the requested minimum {minBranches} branches.");
        }
    }

    private void GenerateConnection(RoomConnection connection)
    {
        GeneratedRoomData sourceRoom = connection.SourceRoom;
        RoomDoors requiredDoor = sourceRoom.RoomPrefab.Opposite(connection.SourceDoor);
        Vector2Int targetGridPosition = sourceRoom.GridPosition + GetGridOffset(connection.SourceDoor);

        if (connection.IsBranch && generatedBranchCount >= maxBranches)
        {
            TerminateConnection(connection);
            return;
        }

        if (generatedRooms.TryGetValue(targetGridPosition, out GeneratedRoomData targetRoom))
        {
            if (!TryConnectRooms(sourceRoom, connection.SourceDoor, targetRoom, requiredDoor))
                TerminateConnection(connection);
            else if (connection.IsBranch)
                generatedBranchCount++;

            return;
        }

        if (generatedRooms.Count >= maxTotalRooms || sourceRoom.Depth >= maxDepth)
        {
            TerminateConnection(connection);
            return;
        }

        if (generatedRooms.Count >= minTotalRooms && ShouldTerminate(sourceRoom.Depth))
        {
            if (!TryPlaceDeadEnd(connection, requiredDoor, targetGridPosition))
                TerminateConnection(connection);

            return;
        }

        if (TryPlaceNormalRoom(connection, requiredDoor, targetGridPosition))
            return;

        if (!TryPlaceDeadEnd(connection, requiredDoor, targetGridPosition))
            TerminateConnection(connection);
    }

    private bool TryPlaceNormalRoom(
        RoomConnection connection,
        RoomDoors requiredDoor,
        Vector2Int targetGridPosition)
    {
        List<Room> candidates = GetCandidates(requiredDoor, false);
        return TryPlaceFromCandidates(connection, requiredDoor, targetGridPosition, candidates);
    }

    private bool TryPlaceDeadEnd(
        RoomConnection connection,
        RoomDoors requiredDoor,
        Vector2Int targetGridPosition)
    {
        List<Room> candidates = GetCandidates(requiredDoor, true);
        return TryPlaceFromCandidates(connection, requiredDoor, targetGridPosition, candidates);
    }

    private bool TryPlaceFromCandidates(
        RoomConnection connection,
        RoomDoors requiredDoor,
        Vector2Int targetGridPosition,
        List<Room> candidates)
    {
        while (candidates.Count > 0)
        {
            Room candidatePrefab = SelectWeightedCandidate(candidates);
            candidates.Remove(candidatePrefab);

            if (!TryPlaceCandidate(
                    candidatePrefab,
                    connection.SourceRoom,
                    connection.SourceDoor,
                    requiredDoor,
                    targetGridPosition,
                    out GeneratedRoomData generatedCandidate))
            {
                continue;
            }

            generatedCandidate.MarkConnected(requiredDoor);
            generatedRooms.Add(targetGridPosition, generatedCandidate);

            if (connection.IsBranch)
                generatedBranchCount++;

            connection.SourceRoom.MarkConnected(connection.SourceDoor);

            EnqueueOutgoingConnections(generatedCandidate, requiredDoor);

            return true;
        }

        return false;
    }

    #endregion

    #region Placement

    private bool TryPlaceCandidate(
        Room candidatePrefab,
        GeneratedRoomData sourceRoom,
        RoomDoors sourceDoor,
        RoomDoors candidateDoor,
        Vector2Int targetGridPosition,
        out GeneratedRoomData generatedCandidate)
    {
        generatedCandidate = null;

        if (candidatePrefab == null
            || !sourceRoom.HasDoors(sourceDoor)
            || !candidatePrefab.HasDoors(candidateDoor)
            || !IsCompatibleWithOccupiedNeighbours(candidatePrefab, targetGridPosition))
            return false;

        generatedCandidate = new GeneratedRoomData(
            candidatePrefab,
            targetGridPosition,
            sourceRoom.Depth + 1);
        return true;
    }

    #endregion

    #region Candidate Selection

    private List<Room> GetCandidates(RoomDoors requiredDoor, bool deadEndsOnly)
    {
        List<Room> candidates = new List<Room>();

        foreach (Room roomPrefab in roomLibrary.RoomPrefabs)
        {
            if (roomPrefab == null || !roomPrefab.HasDoors(requiredDoor))
                continue;

            bool isDeadEnd = roomPrefab.GetRoomType() == RoomType.DEADEND;

            if (isDeadEnd != deadEndsOnly)
                continue;

            candidates.Add(roomPrefab);
        }

        return candidates;
    }

    private Room SelectWeightedCandidate(List<Room> candidates)
    {
        float totalWeight = 0f;

        foreach (Room candidate in candidates)
            totalWeight += Mathf.Max(0f, candidate.GetSpawnWeight());

        if (totalWeight <= 0f)
            return candidates[Random.Range(0, candidates.Count)];

        float selection = Random.value * totalWeight;

        foreach (Room candidate in candidates)
        {
            selection -= Mathf.Max(0f, candidate.GetSpawnWeight());

            if (selection <= 0f)
                return candidate;
        }

        return candidates[candidates.Count - 1];
    }

    #endregion

    #region Runtime State Helpers

    private int FindNextConnectionIndex()
    {
        for (int index = 0; index < unresolvedConnections.Count; index++)
        {
            if (!unresolvedConnections[index].IsBranch)
                return index;
        }

        return 0;
    }

    private void EnqueueOutgoingConnections(
        GeneratedRoomData room,
        RoomDoors incomingDoor)
    {
        List<RoomDoors> outgoingDoors = new List<RoomDoors>();

        foreach (RoomDoors door in GetIndividualDoors(room.Doors))
        {
            if (door != incomingDoor)
                outgoingDoors.Add(door);
        }

        if (outgoingDoors.Count == 0)
            return;

        int continuationIndex = Random.Range(0, outgoingDoors.Count);

        for (int index = 0; index < outgoingDoors.Count; index++)
        {
            RoomDoors door = outgoingDoors[index];

            if (index == continuationIndex)
            {
                unresolvedConnections.Add(new RoomConnection
                {
                    SourceRoom = room,
                    SourceDoor = door,
                    IsBranch = false
                });
            }
            else if (ShouldCreateBranch())
            {
                unresolvedConnections.Add(new RoomConnection
                {
                    SourceRoom = room,
                    SourceDoor = door,
                    IsBranch = true
                });
            }
            else
            {
                room.MarkTerminated(door);
            }
        }
    }

    private bool ShouldCreateBranch()
    {
        int pendingBranches = CountPendingBranches();

        if (generatedBranchCount + pendingBranches >= maxBranches)
            return false;

        if (generatedBranchCount + pendingBranches < minBranches)
            return true;

        return Random.value < branchChance;
    }

    private int CountPendingBranches()
    {
        int count = 0;

        foreach (RoomConnection connection in unresolvedConnections)
        {
            if (connection.IsBranch)
                count++;
        }

        return count;
    }

    private bool IsConnectionAvailable(RoomConnection connection)
    {
        RoomDoors door = connection.SourceDoor;
        return connection.SourceRoom.HasDoors(door)
            && (connection.SourceRoom.ConnectedDoors & door) == 0
            && (connection.SourceRoom.TerminatedDoors & door) == 0;
    }

    private void TerminateConnection(RoomConnection connection)
    {
        connection.SourceRoom.MarkTerminated(connection.SourceDoor);
    }

    private bool TryConnectRooms(
        GeneratedRoomData sourceRoom,
        RoomDoors sourceDoor,
        GeneratedRoomData targetRoom,
        RoomDoors targetDoor)
    {
        if (!sourceRoom.HasDoors(sourceDoor)
            || !targetRoom.HasDoors(targetDoor)
            || (sourceRoom.ConnectedDoors & sourceDoor) != 0
            || (sourceRoom.TerminatedDoors & sourceDoor) != 0
            || (targetRoom.ConnectedDoors & targetDoor) != 0
            || (targetRoom.TerminatedDoors & targetDoor) != 0
            || sourceRoom.RoomPrefab.Opposite(sourceDoor) != targetDoor)
        {
            return false;
        }

        sourceRoom.MarkConnected(sourceDoor);
        targetRoom.MarkConnected(targetDoor);
        return true;
    }

    private bool ShouldTerminate(int depth)
    {
        if (terminationChanceByDepth == null)
            return false;

        return Random.value < Mathf.Clamp01(terminationChanceByDepth.Evaluate(depth));
    }

    #endregion

    #region Placement Helpers

    private bool IsCompatibleWithOccupiedNeighbours(Room candidate, Vector2Int targetGridPosition)
    {
        foreach (RoomDoors door in DoorDirections)
        {
            Vector2Int neighbourPosition = targetGridPosition + GetGridOffset(door);

            if (!generatedRooms.TryGetValue(neighbourPosition, out GeneratedRoomData neighbour))
                continue;

            RoomDoors neighbourDoor = candidate.Opposite(door);
            bool candidateHasDoor = candidate.HasDoors(door);
            bool neighbourHasDoor = neighbour.HasDoors(neighbourDoor);

            if (candidateHasDoor != neighbourHasDoor)
                return false;

            if (candidateHasDoor
                && ((neighbour.ConnectedDoors | neighbour.TerminatedDoors) & neighbourDoor) != 0)
            {
                return false;
            }
        }

        return true;
    }

    #endregion

    #region Configuration Helpers

    private bool ValidateConfiguration()
    {
        branchChance = Mathf.Clamp01(branchChance);

        if (roomLibrary == null || roomLibrary.RoomPrefabs == null || roomLibrary.RoomPrefabs.Length == 0)
        {
            Debug.LogError("RoomGenerator requires a RoomLibrary with room prefabs.");
            return false;
        }

        if (startRoomPrefab == null)
        {
            Debug.LogError("RoomGenerator requires a starting room prefab.");
            return false;
        }

        if (startRoomPrefab.GetDoors() == RoomDoors.None)
        {
            Debug.LogError($"Starting room prefab '{startRoomPrefab.name}' requires at least one door.");
            return false;
        }

        try
        {
            startRoomPrefab.GetRoomType();
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"Starting room prefab '{startRoomPrefab.name}' is invalid: {exception.Message}");
            return false;
        }

        minTotalRooms = Mathf.Max(1, minTotalRooms);
        maxTotalRooms = Mathf.Max(1, maxTotalRooms);
        minBranches = Mathf.Max(0, minBranches);
        maxBranches = Mathf.Max(0, maxBranches);

        if (minTotalRooms > maxTotalRooms || minBranches > maxBranches || maxDepth < 0)
        {
            Debug.LogError("RoomGenerator requires minimum limits not to exceed their maximums, and maxDepth must be non-negative.");
            return false;
        }

        HashSet<Room> uniquePrefabs = new HashSet<Room>();

        foreach (Room roomPrefab in roomLibrary.RoomPrefabs)
        {
            if (roomPrefab == null)
            {
                Debug.LogError("RoomLibrary contains a null room prefab.");
                return false;
            }

            if (!uniquePrefabs.Add(roomPrefab))
            {
                Debug.LogError($"RoomLibrary contains duplicate room prefab '{roomPrefab.name}'.");
                return false;
            }

            if (roomPrefab.GetDoors() == RoomDoors.None)
            {
                Debug.LogError($"Room prefab '{roomPrefab.name}' requires at least one door.");
                return false;
            }

            try
            {
                roomPrefab.GetRoomType();
            }
            catch (System.Exception exception)
            {
                Debug.LogError($"Room prefab '{roomPrefab.name}' is invalid: {exception.Message}");
                return false;
            }
        }

        foreach (RoomDoors door in DoorDirections)
        {
            bool hasDeadEnd = false;

            foreach (Room roomPrefab in roomLibrary.RoomPrefabs)
            {
                if (roomPrefab.GetRoomType() == RoomType.DEADEND && roomPrefab.HasDoors(door))
                {
                    hasDeadEnd = true;
                    break;
                }
            }

            if (!hasDeadEnd)
            {
                Debug.LogError($"RoomLibrary requires a DeadEnd with a {door} door.");
                return false;
            }
        }

        return true;
    }

    public Vector2Int GetGridOffset(RoomDoors door)
    {
        return door switch
        {
            RoomDoors.North => northGridOffset,
            RoomDoors.South => southGridOffset,
            RoomDoors.East => eastGridOffset,
            RoomDoors.West => westGridOffset,
            _ => Vector2Int.zero
        };
    }

    private static IEnumerable<RoomDoors> GetIndividualDoors(RoomDoors doors)
    {
        foreach (RoomDoors door in DoorDirections)
        {
            if ((doors & door) != 0)
                yield return door;
        }
    }

    #endregion
}
