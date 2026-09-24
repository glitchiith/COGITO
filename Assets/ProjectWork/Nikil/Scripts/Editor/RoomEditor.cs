using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Room))]
public class RoomEditor : Editor
{
    public override void OnInspectorGUI()
    {
        Room room = (Room)target;

        DrawDefaultInspector();
        RoomDoors doors = room.GetDoors();

        EditorGUILayout.Space(6);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Derived Room Information", EditorStyles.boldLabel);
        EditorGUILayout.Space(2);
        DrawSummaryRow("Doors", doors.ToString());

        if (doors == RoomDoors.None)
        {
            DrawSummaryRow("Room Type", "Invalid: no doors");
        }
        else
        {
            DrawSummaryRow("Room Type", room.GetRoomType().ToString());
            DrawSummaryRow("Default Spawn Weight", room.GetSpawnWeight().ToString("0.###"));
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
