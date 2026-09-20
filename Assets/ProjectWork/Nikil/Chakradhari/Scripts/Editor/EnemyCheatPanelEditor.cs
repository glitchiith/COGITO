#if UNITY_EDITOR
namespace Nikil.Chakradhari
{
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[CustomEditor(typeof(EnemyCheatPanel))]
public class EnemyCheatPanelEditor : Editor
{
    EnemyCheatPanel panel;

    void OnEnable()
    {
        panel = (EnemyCheatPanel)target;
        EditorApplication.update += RepaintWhilePlaying;
    }

    void OnDisable()
    {
        EditorApplication.update -= RepaintWhilePlaying;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Enemy Cheat Panel", EditorStyles.boldLabel);

        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (GUILayout.Button("Kill All Scene Enemies", GUILayout.Height(28)))
            {
                panel.KillAllEnemies();
            }

            EditorGUILayout.Space(4);

            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Enter Play Mode to scan and kill spawned enemies.", MessageType.Info);
                return;
            }

            List<MonoBehaviour> enemies = panel.GetSpawnedEnemies();
            EditorGUILayout.LabelField("Spawned Enemies: " + enemies.Count, EditorStyles.boldLabel);

            if (enemies.Count == 0)
            {
                EditorGUILayout.HelpBox("No active enemies found.", MessageType.Info);
                return;
            }

            foreach (MonoBehaviour enemy in enemies)
            {
                if (enemy == null)
                {
                    continue;
                }

                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);
                EditorGUILayout.LabelField(enemy.GetType().Name, GUILayout.Width(140));
                EditorGUILayout.ObjectField(enemy.gameObject, typeof(GameObject), true);

                if (GUILayout.Button("Kill", GUILayout.Width(45)))
                {
                    panel.KillEnemy(enemy);
                    GUIUtility.ExitGUI();
                }

                EditorGUILayout.EndHorizontal();
            }
        }
    }

    void RepaintWhilePlaying()
    {
        if (Application.isPlaying)
        {
            Repaint();
        }
    }
}
}
#endif
