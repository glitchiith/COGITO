using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

#region Enums

public enum RoomType
{
    DEADEND,
    CORNER,
    CORRIDOR,
    T_SHAPE,
    JUNCTION,
}

[Flags]
public enum RoomDoors
{
    None = 0,
    North = 1 << 0,
    South = 1 << 1,
    East = 1 << 2,
    West = 1 << 3
}

#endregion

public class Room : MonoBehaviour
{
    #region References

    [Header("References")]
    [SerializeField] private BoxCollider roomCollider;

    [Header("Door Configuration")]
    [SerializeField] private RoomDoors roomDoors = RoomDoors.None;
    private RoomDoors unlockedDoors = RoomDoors.None;

    [Header("Door References")]
    [SerializeField] private Transform northDoor;
    [SerializeField] private Transform southDoor;
    [SerializeField] private Transform eastDoor;
    [SerializeField] private Transform westDoor;

    [Header("Door Block References")]
    [SerializeField] private Transform northDoorBlock;
    [SerializeField] private Transform southDoorBlock;
    [SerializeField] private Transform eastDoorBlock;
    [SerializeField] private Transform westDoorBlock;

    public RoomDoors UnlockedDoors => unlockedDoors;

    #endregion

    #region Door Calculations

    public RoomDoors GetDoors()
    {
        return roomDoors;
    }

    public void SetDoorState(RoomDoors doors, RoomDoors unlocked)
    {
        roomDoors = doors;
        unlockedDoors = unlocked & roomDoors;
        ApplyDoorConfiguration();
    }

    public void ApplyDoorConfiguration()
    {
        if (!Application.isPlaying)
            unlockedDoors = roomDoors;

        SetDoorState(RoomDoors.North, northDoor, northDoorBlock);
        SetDoorState(RoomDoors.South, southDoor, southDoorBlock);
        SetDoorState(RoomDoors.East, eastDoor, eastDoorBlock);
        SetDoorState(RoomDoors.West, westDoor, westDoorBlock);
    }

    private void SetDoorState(RoomDoors door, Transform doorReference, Transform doorBlockReference)
    {
        bool hasDoor = HasDoors(door);
        bool isUnlocked = (unlockedDoors & door) != 0;
        bool isOpen = hasDoor && isUnlocked;

        if (doorReference != null)
        {
            doorReference.gameObject.SetActive(isOpen);

            BoxCollider doorCollider = doorReference.GetComponent<BoxCollider>();
            if (doorCollider != null)
                doorCollider.isTrigger = isOpen;
        }

        if (doorBlockReference != null)
            doorBlockReference.gameObject.SetActive(!isOpen);
    }

    public bool HasDoors(RoomDoors door)
    {
        return (GetDoors() & door) != 0;
    }

    public static RoomDoors Opposite(RoomDoors door)
    {
        return door switch
        {
            RoomDoors.North => RoomDoors.South,
            RoomDoors.South => RoomDoors.North,
            RoomDoors.East => RoomDoors.West,
            RoomDoors.West => RoomDoors.East,
            _ => RoomDoors.None
        };
    }

    #endregion

    #region Room Calculations

    public RoomType GetRoomType()
    {
        return GetRoomType(roomDoors);
    }

    public static RoomType GetRoomType(RoomDoors doors)
    {
        int count = 0;
        if ((doors & RoomDoors.North) != 0) count++;
        if ((doors & RoomDoors.South) != 0) count++;
        if ((doors & RoomDoors.East) != 0) count++;
        if ((doors & RoomDoors.West) != 0) count++;

        return count switch
        {
            1 => RoomType.DEADEND,
            2 => IsStraight(doors) ? RoomType.CORRIDOR : RoomType.CORNER,
            3 => RoomType.T_SHAPE,
            4 => RoomType.JUNCTION,
            _ => throw new SystemException(
                $"Invalid Room, has {count} doors. should have 1-4 doors only."
                )
        };
    }

    public float GetSpawnWeight()
    {
        return GetSpawnWeight(GetRoomType());
    }

    public static float GetSpawnWeight(RoomType roomType)
    {
        return roomType switch
        {
            RoomType.DEADEND => 0.45f,
            RoomType.CORNER => 0.45f,
            RoomType.CORRIDOR => 0.5f,
            RoomType.T_SHAPE => 0.15f,
            RoomType.JUNCTION => 0.1f,
            _ => 0.0f
        };
    }

    private static bool IsStraight(RoomDoors doors)
    {
        return doors == (RoomDoors.North | RoomDoors.South)
        || doors == (RoomDoors.East | RoomDoors.West);
    }

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        unlockedDoors = roomDoors;
        ApplyDoorConfiguration();
    }

#if UNITY_EDITOR
    private bool doorConfigurationApplyScheduled;

    private void OnValidate()
    {
        if (doorConfigurationApplyScheduled)
            return;

        doorConfigurationApplyScheduled = true;
        EditorApplication.delayCall += ApplyDoorConfigurationAfterValidation;
    }

    private void ApplyDoorConfigurationAfterValidation()
    {
        doorConfigurationApplyScheduled = false;

        if (this == null)
            return;

        ApplyDoorConfiguration();
    }
#endif

    #endregion
}
