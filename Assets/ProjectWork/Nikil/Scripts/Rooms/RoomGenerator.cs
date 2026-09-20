using System.Collections.Generic;
using UnityEngine;

public sealed class GeneratedRoomData
{
    public Vector2Int GridPosition { get; }
    public int Depth { get; }
    public RoomDoors Doors { get; }
    public RoomDoors ConnectedDoors { get; private set; }
    public RoomDoors TerminatedDoors { get; private set; }

    public GeneratedRoomData(RoomDoors doors, Vector2Int gridPosition, int depth)
    {
        GridPosition = gridPosition;
        Depth = depth;
        Doors = doors;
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
    [SerializeField] private RoomLayoutLibrary roomLayoutLibrary;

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

        RoomLayout startLayout = roomLayoutLibrary.Layouts[roomLayoutLibrary.StartLayoutIndex];
        GeneratedRoomData generatedStartRoom = new GeneratedRoomData(
            startLayout.Doors,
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

    public void Regenerate()
    {
        generatedRooms.Clear();
        unresolvedConnections.Clear();
        generatedBranchCount = 0;
        Generate();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying)
            return;

        generatedRooms.Clear();
        unresolvedConnections.Clear();
        generatedBranchCount = 0;
    }
#endif

    private void GenerateConnection(RoomConnection connection)
    {
        GeneratedRoomData sourceRoom = connection.SourceRoom;
        RoomDoors requiredDoor = Room.Opposite(connection.SourceDoor);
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
        List<RoomLayout> candidates = GetCandidates(requiredDoor, false);
        return TryPlaceFromCandidates(connection, requiredDoor, targetGridPosition, candidates);
    }

    private bool TryPlaceDeadEnd(
        RoomConnection connection,
        RoomDoors requiredDoor,
        Vector2Int targetGridPosition)
    {
        List<RoomLayout> candidates = GetCandidates(requiredDoor, true);
        return TryPlaceFromCandidates(connection, requiredDoor, targetGridPosition, candidates);
    }

    private bool TryPlaceFromCandidates(
        RoomConnection connection,
        RoomDoors requiredDoor,
        Vector2Int targetGridPosition,
        List<RoomLayout> candidates)
    {
        while (candidates.Count > 0)
        {
            RoomLayout candidate = SelectWeightedCandidate(candidates);
            candidates.Remove(candidate);

            if (!TryPlaceCandidate(
                    candidate,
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
        RoomLayout candidate,
        GeneratedRoomData sourceRoom,
        RoomDoors sourceDoor,
        RoomDoors candidateDoor,
        Vector2Int targetGridPosition,
        out GeneratedRoomData generatedCandidate)
    {
        generatedCandidate = null;

        if (!sourceRoom.HasDoors(sourceDoor)
            || (candidate.Doors & candidateDoor) == 0
            || !IsCompatibleWithOccupiedNeighbours(candidate, targetGridPosition))
            return false;

        generatedCandidate = new GeneratedRoomData(
            candidate.Doors,
            targetGridPosition,
            sourceRoom.Depth + 1);
        return true;
    }

    #endregion

    #region Candidate Selection

    private List<RoomLayout> GetCandidates(RoomDoors requiredDoor, bool deadEndsOnly)
    {
        List<RoomLayout> candidates = new List<RoomLayout>();

        foreach (RoomLayout layout in roomLayoutLibrary.Layouts)
        {
            if ((layout.Doors & requiredDoor) == 0)
                continue;

            bool isDeadEnd = layout.Type == RoomType.DEADEND;

            if (isDeadEnd != deadEndsOnly)
                continue;

            candidates.Add(layout);
        }

        return candidates;
    }

    private RoomLayout SelectWeightedCandidate(List<RoomLayout> candidates)
    {
        float totalWeight = 0f;

        foreach (RoomLayout candidate in candidates)
            totalWeight += Mathf.Max(0f, candidate.SpawnWeight);

        if (totalWeight <= 0f)
            return candidates[Random.Range(0, candidates.Count)];

        float selection = Random.value * totalWeight;

        foreach (RoomLayout candidate in candidates)
        {
            selection -= Mathf.Max(0f, candidate.SpawnWeight);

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
            || Room.Opposite(sourceDoor) != targetDoor)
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

    private bool IsCompatibleWithOccupiedNeighbours(RoomLayout candidate, Vector2Int targetGridPosition)
    {
        foreach (RoomDoors door in DoorDirections)
        {
            Vector2Int neighbourPosition = targetGridPosition + GetGridOffset(door);

            if (!generatedRooms.TryGetValue(neighbourPosition, out GeneratedRoomData neighbour))
                continue;

            RoomDoors neighbourDoor = Room.Opposite(door);
            bool candidateHasDoor = (candidate.Doors & door) != 0;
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

        if (roomLayoutLibrary == null
            || roomLayoutLibrary.Layouts == null
            || roomLayoutLibrary.Layouts.Length == 0)
        {
            Debug.LogError("RoomGenerator requires a RoomLayoutLibrary with room layouts.");
            return false;
        }

        if (roomLayoutLibrary.StartLayoutIndex < 0
            || roomLayoutLibrary.StartLayoutIndex >= roomLayoutLibrary.Layouts.Length)
        {
            Debug.LogError("RoomLayoutLibrary has an invalid starting layout index.");
            return false;
        }

        RoomLayout startLayout = roomLayoutLibrary.Layouts[roomLayoutLibrary.StartLayoutIndex];

        if (startLayout.Doors == RoomDoors.None)
        {
            Debug.LogError("Starting room layout requires at least one door.");
            return false;
        }

        try
        {
            startLayout.Type.ToString();
        }
        catch (System.Exception exception)
        {
            Debug.LogError($"Starting room layout is invalid: {exception.Message}");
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

        HashSet<RoomDoors> uniqueLayouts = new HashSet<RoomDoors>();

        foreach (RoomLayout layout in roomLayoutLibrary.Layouts)
        {
            if (layout.Doors == RoomDoors.None)
            {
                Debug.LogError("RoomLayoutLibrary contains a layout with no doors.");
                return false;
            }

            if (!uniqueLayouts.Add(layout.Doors))
            {
                Debug.LogError($"RoomLayoutLibrary contains duplicate layout '{layout.Doors}'.");
                return false;
            }

            try
            {
                layout.Type.ToString();
            }
            catch (System.Exception exception)
            {
                Debug.LogError($"Room layout '{layout.Doors}' is invalid: {exception.Message}");
                return false;
            }
        }

        foreach (RoomDoors door in DoorDirections)
        {
            bool hasDeadEnd = false;

            foreach (RoomLayout layout in roomLayoutLibrary.Layouts)
            {
                if (layout.Type == RoomType.DEADEND && (layout.Doors & door) != 0)
                {
                    hasDeadEnd = true;
                    break;
                }
            }

            if (!hasDeadEnd)
            {
                Debug.LogError($"RoomLayoutLibrary requires a DeadEnd with a {door} door.");
                return false;
            }
        }

        return true;
    }

    public Vector2Int GetGridOffset(RoomDoors door)
    {
        return door switch
        {
            RoomDoors.North => new Vector2Int(0, 1),
            RoomDoors.South => new Vector2Int(0, -1),
            RoomDoors.East => new Vector2Int(1, 0),
            RoomDoors.West => new Vector2Int(-1, 0),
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
