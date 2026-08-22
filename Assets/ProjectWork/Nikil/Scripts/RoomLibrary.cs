using UnityEngine;

[CreateAssetMenu(fileName = "RoomLibrary", menuName = "Room Generation/Room Library")]
public class RoomLibrary : ScriptableObject
{
    [SerializeField] private Room[] roomPrefabs;

    public Room[] RoomPrefabs => roomPrefabs;
}
