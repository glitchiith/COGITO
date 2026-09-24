#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class RoomMapDebugExporter
{
    #region Export

    public static void Export(RoomGenerator generator)
    {
        if (generator == null)
            return;

        EnemySpawner enemySpawner = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>();
        enemySpawner?.PrepareDebugRoomPlans(generator.GeneratedMap);

        RoomMapDebugFile mapFile = new RoomMapDebugFile
        {
            generatedAtUtc = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture),
            roomCount = generator.GeneratedRoomCount,
            branchChance = generator.DebugBranchChance
        };

        List<GeneratedRoomData> sortedRooms = new List<GeneratedRoomData>(generator.GeneratedMap.Values);
        sortedRooms.Sort(CompareRooms);

        foreach (GeneratedRoomData room in sortedRooms)
        {
            RoomMapDebugRoom roomEntry = new RoomMapDebugRoom
            {
                x = room.GridPosition.x,
                y = room.GridPosition.y,
                depth = room.Depth,
                branchDepth = room.BranchDepth,
                roomType = Room.GetRoomType(room.Doors).ToString(),
                doors = GetDoorNames(room.Doors),
                connectedDoors = GetDoorNames(room.ConnectedDoors),
                terminatedDoors = GetDoorNames(room.TerminatedDoors),
                terminationChance = generator.DebugTerminationChanceAtDepth(room.Depth),
                layoutWeight = generator.DebugRoomTypeSpawnWeight(Room.GetRoomType(room.Doors)),
                hasDifficultyBudget = enemySpawner != null && !room.IsBossRoom,
                difficultyBudget = enemySpawner != null && !room.IsBossRoom
                    ? enemySpawner.GetDebugRoomBudget(room.Depth)
                    : 0f,
                isBossRoom = room.IsBossRoom,
                isCleared = room.IsCleared,
                isLocked = room.IsLocked
            };

            if (enemySpawner != null
                && enemySpawner.DebugRoomPlans.TryGetValue(room.GridPosition, out List<RoomMapDebugEnemyPlan> plans))
            {
                foreach (RoomMapDebugEnemyPlan plan in plans)
                {
                    roomEntry.enemies.Add(new RoomMapDebugEnemy
                    {
                        name = plan.EnemyName,
                        difficultyScore = plan.DifficultyScore,
                        profileWeight = plan.ProfileWeight,
                        selectionProbability = plan.SelectionProbability,
                        budgetBeforeSelection = plan.BudgetBeforeSelection,
                        isFixedProfileSelection = plan.IsFixedProfileSelection,
                        localPosition = plan.LocalPosition,
                        localRotation = plan.LocalRotation
                    });
                    roomEntry.plannedDifficulty += plan.DifficultyScore;
                }
            }

            if (roomEntry.hasDifficultyBudget)
            {
                roomEntry.remainingDifficultyBudget =
                    roomEntry.difficultyBudget - roomEntry.plannedDifficulty;
            }

            mapFile.totalDifficulty += roomEntry.plannedDifficulty;
            mapFile.totalDifficultyBudget += roomEntry.difficultyBudget;
            mapFile.rooms.Add(roomEntry);
        }

        string outputPath = Path.Combine(
            Application.dataPath,
            "ProjectWork",
            "Nikil",
            "Scripts",
            "Debug",
            "room-map.json");

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, JsonUtility.ToJson(mapFile, true));
            Debug.Log($"Room map debug data written to '{outputPath}'.", generator);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Could not write room map debug data: {exception.Message}", generator);
        }
    }

    private static int CompareRooms(GeneratedRoomData left, GeneratedRoomData right)
    {
        if (left.GridPosition.x != right.GridPosition.x)
            return left.GridPosition.x.CompareTo(right.GridPosition.x);

        return left.GridPosition.y.CompareTo(right.GridPosition.y);
    }

    private static string[] GetDoorNames(RoomDoors doors)
    {
        List<string> names = new List<string>(4);
        if ((doors & RoomDoors.North) != 0) names.Add("North");
        if ((doors & RoomDoors.South) != 0) names.Add("South");
        if ((doors & RoomDoors.East) != 0) names.Add("East");
        if ((doors & RoomDoors.West) != 0) names.Add("West");
        return names.ToArray();
    }

    #endregion

    #region Data Models

    [Serializable]
    private sealed class RoomMapDebugFile
    {
        public int version = 1;
        public string generatedAtUtc;
        public int roomCount;
        public float branchChance;
        public float totalDifficultyBudget;
        public float totalDifficulty;
        public List<RoomMapDebugRoom> rooms = new List<RoomMapDebugRoom>();
    }

    [Serializable]
    private sealed class RoomMapDebugRoom
    {
        public int x;
        public int y;
        public int depth;
        public int branchDepth;
        public string roomType;
        public string[] doors;
        public string[] connectedDoors;
        public string[] terminatedDoors;
        public float terminationChance;
        public float layoutWeight;
        public bool hasDifficultyBudget;
        public float difficultyBudget;
        public float plannedDifficulty;
        public float remainingDifficultyBudget;
        public bool isBossRoom;
        public bool isCleared;
        public bool isLocked;
        public List<RoomMapDebugEnemy> enemies = new List<RoomMapDebugEnemy>();
    }

    [Serializable]
    private sealed class RoomMapDebugEnemy
    {
        public string name;
        public float difficultyScore;
        public float profileWeight;
        public float selectionProbability;
        public float budgetBeforeSelection;
        public bool isFixedProfileSelection;
        public Vector3 localPosition;
        public Quaternion localRotation;
    }

    #endregion
}

public sealed class RoomMapDebugEnemyPlan
{
    #region Data

    public GameObject Prefab { get; }
    public string EnemyName { get; }
    public float DifficultyScore { get; }
    public float ProfileWeight { get; }
    public float SelectionProbability { get; }
    public float BudgetBeforeSelection { get; }
    public bool IsFixedProfileSelection { get; }
    public Vector3 LocalPosition { get; }
    public Quaternion LocalRotation { get; }

    public RoomMapDebugEnemyPlan(
        GameObject prefab,
        float difficultyScore,
        float profileWeight,
        float selectionProbability,
        float budgetBeforeSelection,
        bool isFixedProfileSelection,
        Vector3 localPosition,
        Quaternion localRotation)
    {
        Prefab = prefab;
        EnemyName = prefab != null ? prefab.name : string.Empty;
        DifficultyScore = difficultyScore;
        ProfileWeight = profileWeight;
        SelectionProbability = selectionProbability;
        BudgetBeforeSelection = budgetBeforeSelection;
        IsFixedProfileSelection = isFixedProfileSelection;
        LocalPosition = localPosition;
        LocalRotation = localRotation;
    }

    #endregion
}
#endif
