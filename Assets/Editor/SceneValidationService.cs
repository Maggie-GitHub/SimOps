using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneValidationService
{
    public static List<string> Validate(Scene scene)
    {
        var errors = new List<string>();
        var roots = scene.GetRootGameObjects();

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

        bool hasCamera = roots
            .SelectMany(root =>
                root.GetComponentsInChildren<Camera>())
            .Any(camera => camera.isActiveAndEnabled
                && camera.CompareTag("MainCamera"));

        if (!hasCamera)
        {
            errors.Add("Main Camera is missing or disabled.");
        }

        foreach (var demo in demos)
        {
            var obj = new SerializedObject(demo);

            CheckPositive(obj, "missionDuration", errors);
            CheckPositive(obj, "moveSpeed", errors);
        }

        return errors;
    }

    private static void CheckPositive(
        SerializedObject obj,
        string field,
        List<string> errors)
    {
        var property = obj.FindProperty(field);

        if (property == null ||
            property.floatValue <= 0 ||
            float.IsNaN(property.floatValue) ||
            float.IsInfinity(property.floatValue))
        {
            errors.Add(
                field + " must be a positive finite value.");
        }
    }
}
