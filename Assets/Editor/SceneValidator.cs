using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

public class SceneValidator : EditorWindow
{
    private readonly List<string> errors = new List<string>();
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
            ValidateScene();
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

    private void ValidateScene()
    {
        errors.Clear();
        validated = true;

        var roots = SceneManager.GetActiveScene()
            .GetRootGameObjects();

        var demos = roots
            .SelectMany(root =>
                root.GetComponentsInChildren<SimOpsDemo>())
            .Where(demo => demo.isActiveAndEnabled)
            .ToArray();

        if (demos.Length != 1)
        {
            errors.Add(
                "Exactly one active SimOpsDemo is required.");
        }

        if (!roots.SelectMany(root =>
                root.GetComponentsInChildren<Camera>())
            .Any(camera => camera.isActiveAndEnabled
                && camera.CompareTag("MainCamera")))
        {
            errors.Add("Main Camera is missing or disabled.");
        }

        foreach (var demo in demos)
        {
            var obj = new SerializedObject(demo);

            CheckPositive(obj, "missionDuration");
            CheckPositive(obj, "moveSpeed");
        }
    }

    private void CheckPositive(
        SerializedObject obj, string field)
    {
        var property = obj.FindProperty(field);

        if (property == null ||
            property.floatValue <= 0 ||
            float.IsNaN(property.floatValue) ||
            float.IsInfinity(property.floatValue))
        {
            errors.Add(field + " must be a positive finite value.");
        }
    }
}
