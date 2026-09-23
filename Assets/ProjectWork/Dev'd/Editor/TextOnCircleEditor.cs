#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

// IMPORTANT: this file must live in a folder named "Editor" anywhere in your
// Assets (e.g. Assets/Scripts/Editor/TextOnCircleEditor.cs), or Unity will
// try to include it in builds and fail. The #if UNITY_EDITOR guard above is
// a safety net either way.
[CustomEditor(typeof(TextOnCircle))]
public class TextOnCircleEditor : Editor
{
    void OnSceneGUI()
    {
        var path = (TextOnCircle)target;
        Vector3 origin = path.transform.position;

        Handles.color = new Color(0.3f, 0.8f, 1f, 0.5f);
        Handles.DrawWireDisc(origin, Vector3.forward, path.radius);

        // Drag this to resize the circle
        EditorGUI.BeginChangeCheck();
        Vector3 radiusDir = Quaternion.Euler(0, 0, path.centerAngleDeg) * Vector3.right;
        Vector3 radiusHandlePos = origin + radiusDir * path.radius;
        float rHandleSize = HandleUtility.GetHandleSize(radiusHandlePos) * 0.1f;
        Handles.color = Color.cyan;
        Vector3 newRadiusPos = Handles.FreeMoveHandle(radiusHandlePos, rHandleSize, Vector3.zero, Handles.SphereHandleCap);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(path, "Adjust Circle Radius");
            path.radius = Mathf.Max(1f, Vector3.Distance(origin, newRadiusPos));
        }

        // Drag this around the circle to preview/author the "rest" position
        EditorGUI.BeginChangeCheck();
        Vector3 centerDir = Quaternion.Euler(0, 0, path.centerAngleDeg) * Vector3.right;
        Vector3 centerHandlePos = origin + centerDir * path.radius;
        float cHandleSize = HandleUtility.GetHandleSize(centerHandlePos) * 0.12f;
        Handles.color = Color.yellow;
        Vector3 newCenterPos = Handles.FreeMoveHandle(centerHandlePos, cHandleSize, Vector3.zero, Handles.SphereHandleCap);
        Handles.Label(centerHandlePos + Vector3.up * (cHandleSize * 2f), "rest angle");
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(path, "Adjust Center Angle");
            Vector3 local = newCenterPos - origin;
            path.centerAngleDeg = Mathf.Atan2(local.y, local.x) * Mathf.Rad2Deg;
        }

        if (GUI.changed) path.Apply();
    }
}
#endif
