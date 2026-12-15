using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SceneValidator : EditorWindow
{
    private List<string> errors = new List<string>();
    private bool validated;

    [MenuItem("SimOps/Scene Validator")]
    public static void OpenWindow()
    {
        GetWindow<SceneValidator>("Scene Validator");
    }

    private void OnGUI()
    {
        GUILayout.Label("SimOps Scene Validator",
            EditorStyles.boldLabel);

        GUILayout.Label("Scene: " +
            SceneManager.GetActiveScene().name);

        if (GUILayout.Button("Validate Scene"))
        {
            errors = SceneValidationService.Validate(
                SceneManager.GetActiveScene());

            validated = true;
        }

        if (!validated) return;

        if (errors.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "Validation passed!",
                MessageType.Info);
        }
        else
        {
            foreach (string error in errors)
            {
                EditorGUILayout.HelpBox(
                    error, MessageType.Error);
            }
        }
    }
}
