using UnityEngine;

public sealed class RacerProgress : MonoBehaviour
{
    public RaceDirector Director;
    public int RacerIndex;
    public bool IsPlayer;

    public int LapsCompleted { get; private set; }
    public int NextCheckpoint { get; private set; } = 1;
    public bool Finished { get; private set; }
    public float FinishTime { get; private set; }
    public float LastLapSeconds { get; private set; }
    public float[] LapTimes { get; private set; }
    public float CurrentLapSeconds => Director == null ? 0f :
        Mathf.Max(0f, Director.ElapsedRaceSeconds - lapStartedAt);

    private int lastCheckpoint;
    private float lapStartedAt;

    public void ResetProgress()
    {
        LapsCompleted = 0;
        NextCheckpoint = 1;
        lastCheckpoint = 0;
        Finished = false;
        FinishTime = 0f;
        lapStartedAt = 0f;
        LastLapSeconds = 0f;
        LapTimes = new float[Mathf.Max(1, Director == null ? 3 : Director.TotalLaps)];
    }

    public void PassGate(int index)
    {
        if (Director == null || !Director.RaceActive || Finished) return;
        int checkpointCount = Mathf.Max(2, Director.CheckpointsPerLap);
        if (index != NextCheckpoint) return;

        lastCheckpoint = index;
        NextCheckpoint = (index + 1) % checkpointCount;
        if (index != 0) return;

        float lapSeconds = Director.ElapsedRaceSeconds - lapStartedAt;
        lapStartedAt = Director.ElapsedRaceSeconds;
        LastLapSeconds = lapSeconds;
        if (LapTimes != null && LapsCompleted < LapTimes.Length)
            LapTimes[LapsCompleted] = lapSeconds;
        LapsCompleted++;
        Director.NotifyLapCompleted(this, lapSeconds);
        if (LapsCompleted >= Mathf.Max(1, Director.TotalLaps))
        {
            Finished = true;
            FinishTime = Director.ElapsedRaceSeconds;
            Director.NotifyFinished(this);
        }
    }

    public float GetProgressScore(Transform[] checkpoints, int checkpointCount)
    {
        checkpointCount = Mathf.Max(2, checkpointCount);
        float fraction = 0f;
        if (checkpoints != null && checkpoints.Length >= checkpointCount &&
            checkpoints[lastCheckpoint] != null && checkpoints[NextCheckpoint] != null)
        {
            Vector3 start = checkpoints[lastCheckpoint].position;
            Vector3 end = checkpoints[NextCheckpoint].position;
            Vector3 segment = end - start;
            segment.y = 0f;
            Vector3 displacement = transform.position - start;
            displacement.y = 0f;
            if (segment.sqrMagnitude > 0.01f)
                fraction = Mathf.Clamp01(Vector3.Dot(displacement, segment) / segment.sqrMagnitude);
        }
        return LapsCompleted * checkpointCount + lastCheckpoint + fraction;
    }
}
