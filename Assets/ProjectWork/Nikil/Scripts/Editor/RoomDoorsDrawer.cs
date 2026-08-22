using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(RoomDoors))]
public class RoomDoorsDrawer : PropertyDrawer
{
    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        property.isExpanded = EditorGUI.Foldout(
            new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight),
            property.isExpanded,
            label,
            true
        );

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;

            RoomDoors value = (RoomDoors)property.intValue;

            DrawToggle(ref value, RoomDoors.North, "North", position, 1);
            DrawToggle(ref value, RoomDoors.East,  "East",  position, 2);
            DrawToggle(ref value, RoomDoors.South, "South", position, 3);
            DrawToggle(ref value, RoomDoors.West,  "West",  position, 4);

            property.intValue = (int)value;

            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    private void DrawToggle(
        ref RoomDoors value,
        RoomDoors door,
        string name,
        Rect position,
        int line)
    {
        Rect rect = new Rect(
            position.x,
            position.y + line * EditorGUIUtility.singleLineHeight,
            position.width,
            EditorGUIUtility.singleLineHeight
        );

        bool enabled = (value & door) != 0;

        bool newEnabled = EditorGUI.ToggleLeft(rect, name, enabled);

        if (newEnabled)
            value |= door;
        else
            value &= ~door;
    }

    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label)
    {
        if (!property.isExpanded)
            return EditorGUIUtility.singleLineHeight;

        return EditorGUIUtility.singleLineHeight * 5;
    }
}