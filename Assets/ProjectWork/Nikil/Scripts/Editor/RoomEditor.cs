using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Room))]
public class RoomEditor : Editor
{
    private static readonly RoomDoors[] DoorDirections =
    {
        RoomDoors.North,
        RoomDoors.South,
        RoomDoors.East,
        RoomDoors.West
    };

    public override void OnInspectorGUI()
    {
        Room room = (Room)target;

        DrawDefaultInspector();
        room.ApplyDoorConfiguration();
        RoomDoors doors = room.GetDoors();

        EditorGUILayout.Space(6);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Derived Room Information", EditorStyles.boldLabel);
        EditorGUILayout.Space(2);
        DrawSummaryRow("Doors", doors.ToString());

        try
        {
            DrawSummaryRow("Room Type", room.GetRoomType().ToString());
            DrawSummaryRow("Spawn Weight", room.GetSpawnWeight().ToString("0.###"));
        }
        catch (System.Exception exception)
        {
            EditorGUILayout.HelpBox(exception.Message, MessageType.Error);
        }

        try
        {
            DrawSummaryRow("Collider Size (Local)", room.GetRoomSize().ToString());
        }
        catch (System.Exception exception)
        {
            EditorGUILayout.HelpBox(exception.Message, MessageType.Error);
        }
        EditorGUILayout.EndVertical();

        if (doors == RoomDoors.None)
            return;

        EditorGUILayout.Space(4);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Door Positions (Local)", EditorStyles.boldLabel);
        EditorGUILayout.Space(2);

        foreach (RoomDoors door in DoorDirections)
        {
            if ((doors & door) == 0)
                continue;

            try
            {
                EditorGUI.BeginDisabledGroup(true);
                EditorGUILayout.Vector3Field(door.ToString(), room.GetDoorPosition(door));
                EditorGUI.EndDisabledGroup();
            }
            catch (System.Exception exception)
            {
                EditorGUILayout.HelpBox(exception.Message, MessageType.Error);
            }
        }

        EditorGUILayout.EndVertical();
    }

    private static void DrawSummaryRow(string label, string value)
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField(label, EditorStyles.miniBoldLabel, GUILayout.Width(150));
        EditorGUILayout.LabelField(value, EditorStyles.label);
        EditorGUILayout.EndHorizontal();
    }
}
