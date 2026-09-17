using UnityEngine;

[CreateAssetMenu(fileName = "RoomLayoutLibrary", menuName = "Room Generation/Room Layout Library")]
public sealed class RoomLayoutLibrary : ScriptableObject
{
    [SerializeField] private RoomLayout[] layouts;
    [SerializeField] private int startLayoutIndex;

    public RoomLayout[] Layouts => layouts;
    public int StartLayoutIndex => startLayoutIndex;
}
