using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class GameplayTests
{
    private GameObject root;
    private CharacterController player;
    private GameObject key;
    private GameObject exit;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        root = new GameObject("SimOps_Test");

        var cameraObject = new GameObject("Test Camera");
        cameraObject.transform.SetParent(root.transform);
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();

        var lightObject = new GameObject("Test Light");
        lightObject.transform.SetParent(root.transform);
        lightObject.AddComponent<Light>().type =
            LightType.Directional;

        root.AddComponent<SimOpsDemo>();

        yield return null;
        yield return null;

        player = root.GetComponentInChildren<CharacterController>();
        key = root.transform.Find("Key").gameObject;
        exit = root.transform.Find("Exit").gameObject;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Object.Destroy(root);
        yield return null;
    }

    private void MovePlayerTo(Vector3 position)
    {
        player.enabled = false;
        player.transform.position =
            new Vector3(position.x, 0.05f, position.z);
        player.enabled = true;

        Physics.SyncTransforms();
    }

    [UnityTest]
    public IEnumerator Simulator_GeneratesRequiredObjects()
    {
        Assert.That(player, Is.Not.Null);
        Assert.That(key.activeSelf, Is.True);
        Assert.That(exit.activeSelf, Is.True);
        Assert.That(root.transform.Find("Floor"), Is.Not.Null);
        Assert.That(root.transform.Find("Obstacle"), Is.Not.Null);

        yield return null;
    }

    [UnityTest]
    public IEnumerator PlayerReachesKey_CollectsKey()
    {
        LogAssert.Expect(LogType.Log, "[SimOps] Key collected");

        MovePlayerTo(key.transform.position);

        yield return null;
        yield return null;

        Assert.That(key.activeSelf, Is.False);
    }

    [UnityTest]
    public IEnumerator ExitRequiresKey_BeforeMissionSucceeds()
    {
        MovePlayerTo(exit.transform.position);

        yield return null;
        yield return null;

        Assert.That(key.activeSelf, Is.True);

        LogAssert.Expect(LogType.Log, "[SimOps] Key collected");

        MovePlayerTo(key.transform.position);

        yield return null;
        yield return null;

        Assert.That(key.activeSelf, Is.False);

        LogAssert.Expect(LogType.Log, "[SimOps] Mission succeeded");

        MovePlayerTo(exit.transform.position);

        yield return null;
        yield return null;
    }

    [UnityTest]
    public IEnumerator Obstacle_BlocksPlayerMovement()
    {
        MovePlayerTo(new Vector3(-2.5f, 0f, 0f));

        player.Move(Vector3.right * 4f);

        Assert.That(player.transform.position.x,
            Is.LessThan(0f));

        yield return null;
    }
}
