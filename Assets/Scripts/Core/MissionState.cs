namespace SimOps
{
    public enum MissionStatus { Running, Succeeded, Failed }

    // Pure C# domain logic: no Unity dependencies, easy to unit test.
    public sealed class MissionState
    {
        public bool HasKey { get; private set; }
        public float RemainingSeconds { get; private set; }
        public MissionStatus Status { get; private set; } = MissionStatus.Running;

        public MissionState(float durationSeconds)
        {
            if (durationSeconds <= 0) throw new System.ArgumentOutOfRangeException(nameof(durationSeconds));
            RemainingSeconds = durationSeconds;
        }

        public void CollectKey()
        {
            if (Status == MissionStatus.Running) HasKey = true;
        }

        public bool TryExit()
        {
            if (Status != MissionStatus.Running || !HasKey) return false;
            Status = MissionStatus.Succeeded;
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (Status != MissionStatus.Running || deltaSeconds <= 0) return;
            RemainingSeconds = System.Math.Max(0f, RemainingSeconds - deltaSeconds);
            if (RemainingSeconds <= 0f) Status = MissionStatus.Failed;
        }
    }
}
