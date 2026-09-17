using System;
using UnityEngine;

[Serializable]
public struct RoomLayout
{
    [SerializeField] private RoomDoors doors;

    public RoomDoors Doors => doors;
    public RoomType Type => Room.GetRoomType(doors);
    public float SpawnWeight => Room.GetSpawnWeight(Type);
}
