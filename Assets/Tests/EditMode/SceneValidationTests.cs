using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneValidationTests
{
    private Scene testScene;
    private SimOpsDemo demo;
    private Camera camera;

    [SetUp]
    public void SetUp()
    {
        testScene = EditorSceneManager.NewPreviewScene();

        var cameraObject = new GameObject("Main Camera");
        SceneManager.MoveGameObjectToScene(
            cameraObject, testScene);

        cameraObject.tag = "MainCamera";
        camera = cameraObject.AddComponent<Camera>();

        var simulator = new GameObject("SimOps");
        SceneManager.MoveGameObjectToScene(
            simulator, testScene);

        demo = simulator.AddComponent<SimOpsDemo>();

        SetField("missionDuration", 60f);
        SetField("moveSpeed", 5f);
    }

    [TearDown]
    public void TearDown()
    {
        if (testScene.IsValid())
        {
            EditorSceneManager.ClosePreviewScene(testScene);
        }
    }

    private void SetField(string field, float value)
    {
        var serialized = new SerializedObject(demo);
        serialized.FindProperty(field).floatValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    [Test]
    public void ValidScene_ReturnsNoErrors()
    {
        Assert.That(
            SceneValidationService.Validate(testScene),
            Is.Empty);
    }

    [Test]
    public void MissingCamera_ReturnsError()
    {
        Object.DestroyImmediate(camera.gameObject);

        Assert.That(
            SceneValidationService.Validate(testScene),
            Is.EqualTo(new[] {
                "Main Camera is missing or disabled."
            }));
    }

    [Test]
    public void MissingSimulator_ReturnsError()
    {
        Object.DestroyImmediate(demo.gameObject);

        Assert.That(
            SceneValidationService.Validate(testScene),
            Is.EqualTo(new[] {
                "Exactly one active SimOpsDemo is required."
            }));
    }

    [Test]
    public void DuplicateSimulators_ReturnsError()
    {
        Object.Instantiate(demo.gameObject, testScene);

        Assert.That(
            SceneValidationService.Validate(testScene),
            Does.Contain(
                "Exactly one active SimOpsDemo is required."));
    }

    [Test]
    public void DisabledSimulator_ReturnsError()
    {
        demo.gameObject.SetActive(false);

        Assert.That(
            SceneValidationService.Validate(testScene),
            Is.EqualTo(new[] {
                "Exactly one active SimOpsDemo is required."
            }));
    }

    [Test]
    public void DisabledCamera_ReturnsError()
    {
        camera.enabled = false;

        Assert.That(
            SceneValidationService.Validate(testScene),
            Is.EqualTo(new[] {
                "Main Camera is missing or disabled."
            }));
    }

    [Test]
    public void ZeroDuration_ReturnsError()
    {
        SetField("missionDuration", 0f);

        Assert.That(
            SceneValidationService.Validate(testScene),
            Is.EqualTo(new[] {
                "missionDuration must be a positive finite value."
            }));
    }

    [Test]
    public void NegativeSpeed_ReturnsError()
    {
        SetField("moveSpeed", -1f);

        Assert.That(
            SceneValidationService.Validate(testScene),
            Is.EqualTo(new[] {
                "moveSpeed must be a positive finite value."
            }));
    }

    [Test]
    public void MultipleInvalidValues_ReturnTwoErrors()
    {
        SetField("missionDuration", 0f);
        SetField("moveSpeed", -1f);

        var errors = SceneValidationService.Validate(testScene);

        Assert.That(errors.Count, Is.EqualTo(2));
        Assert.That(errors, Does.Contain(
            "missionDuration must be a positive finite value."));
        Assert.That(errors, Does.Contain(
            "moveSpeed must be a positive finite value."));
    }
}
