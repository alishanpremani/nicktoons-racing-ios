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
    public bool[] WarpedLaps { get; private set; }
    public float CurrentLapSeconds => Director == null ? 0f :
        Mathf.Max(0f, Director.ElapsedRaceSeconds - lapStartedAt);

    private int lastCheckpoint;
    private float lapStartedAt;
    private float warpProgressFloor;
    private bool warpProgressFloorActive;

    public void ResetProgress()
    {
        LapsCompleted = 0;
        NextCheckpoint = 1;
        lastCheckpoint = 0;
        Finished = false;
        FinishTime = 0f;
        lapStartedAt = 0f;
        LastLapSeconds = 0f;
        warpProgressFloor = 0f;
        warpProgressFloorActive = false;
        LapTimes = new float[Mathf.Max(1, Director == null ? 3 : Director.TotalLaps)];
        WarpedLaps = new bool[LapTimes.Length];
    }

    public void PassGate(int index)
    {
        if (Director == null || !Director.RaceActive || Finished) return;
        int checkpointCount = Mathf.Max(2, Director.CheckpointsPerLap);
        if (index != NextCheckpoint) return;

        lastCheckpoint = index;
        warpProgressFloorActive = false;
        NextCheckpoint = (index + 1) % checkpointCount;
        if (index != 0) return;

        RecordSplit(false);
        Director.NotifyLapCompleted(this, LastLapSeconds);
        if (LapsCompleted >= Mathf.Max(1, Director.TotalLaps))
        {
            Finished = true;
            FinishTime = Director.ElapsedRaceSeconds;
            Director.NotifyFinished(this);
        }
    }

    private void RecordSplit(bool warped)
    {
        LastLapSeconds = Director.ElapsedRaceSeconds - lapStartedAt;
        lapStartedAt = Director.ElapsedRaceSeconds;
        if (LapTimes != null && LapsCompleted < LapTimes.Length)
        {
            LapTimes[LapsCompleted] = LastLapSeconds;
            WarpedLaps[LapsCompleted] = warped;
        }
        LapsCompleted++;
    }

    // A Time Machine can skip gates, so its destination needs the same lap and
    // checkpoint state as the racer it passed. The score floor stays until
    // the next gate, covering bends where straight-line projection is wrong.
    public void WarpAheadOf(RacerProgress rival, float rivalScore)
    {
        if (rival == null || rival.Finished || Director == null ||
            rival.LapsCompleted < LapsCompleted) return;
        // A warp can cross the line without triggering gate zero. Credit time
        // spent on the interrupted lap, marking any whole laps jumped over.
        // Never submit these artificial crossings as time-trial lap records.
        while (LapsCompleted < rival.LapsCompleted) RecordSplit(true);
        lastCheckpoint = rival.lastCheckpoint;
        NextCheckpoint = rival.NextCheckpoint;
        warpProgressFloor = rivalScore + 0.01f;
        warpProgressFloorActive = true;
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
        float score = LapsCompleted * checkpointCount + lastCheckpoint + fraction;
        return warpProgressFloorActive ?
            Mathf.Max(score, warpProgressFloor) : score;
    }
}
