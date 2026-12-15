using NUnit.Framework;
using SimOps;

public class MissionStateTests
{
    private MissionState mission;

    [SetUp]
    public void SetUp()
    {
        mission = new MissionState(60f);
    }

    [Test]
    public void NewMission_StartsRunning()
    {
        Assert.That(mission.Status, Is.EqualTo(MissionStatus.Running));
        Assert.That(mission.HasKey, Is.False);
        Assert.That(mission.RemainingSeconds, Is.EqualTo(60f));
    }

    [Test]
    public void CollectKey_UpdatesMissionState()
    {
        mission.CollectKey();

        Assert.That(mission.HasKey, Is.True);
    }

    [Test]
    public void ExitWithoutKey_IsRejected()
    {
        Assert.That(mission.TryExit(), Is.False);
        Assert.That(mission.Status, Is.EqualTo(MissionStatus.Running));
    }

    [Test]
    public void ExitWithKey_Succeeds()
    {
        mission.CollectKey();

        Assert.That(mission.TryExit(), Is.True);
        Assert.That(mission.Status, Is.EqualTo(MissionStatus.Succeeded));
    }

    [Test]
    public void Tick_ReducesRemainingTime()
    {
        mission.Tick(10f);

        Assert.That(mission.RemainingSeconds, Is.EqualTo(50f));
    }

    [Test]
    public void Timeout_FailsMission()
    {
        mission.Tick(60f);

        Assert.That(mission.Status, Is.EqualTo(MissionStatus.Failed));
        Assert.That(mission.RemainingSeconds, Is.EqualTo(0f));
    }

    [Test]
    public void CompletedMission_CannotTimeout()
    {
        mission.CollectKey();
        mission.TryExit();
        mission.Tick(100f);

        Assert.That(mission.Status, Is.EqualTo(MissionStatus.Succeeded));
    }

    [Test]
    public void InvalidDuration_ThrowsException()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(
            () => new MissionState(0f)
        );
    }
}
