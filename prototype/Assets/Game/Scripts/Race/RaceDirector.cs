using UnityEngine;

public enum RaceState
{
    Countdown,
    Racing,
    Results
}

public sealed class RaceDirector : MonoBehaviour
{
    public RacerProgress[] Racers;
    public Transform[] Checkpoints;
    public int CheckpointsPerLap = 8;
    public int TotalLaps = 3;
    public float CountdownSeconds = 3f;
    public string TrackId = "graybox_oval_v1";

    public RaceState State { get; private set; } = RaceState.Countdown;
    public float CountdownRemaining { get; private set; }
    public float ElapsedRaceSeconds { get; private set; }
    public float BestRaceSeconds { get; private set; }
    public bool RaceActive => State == RaceState.Racing;

    private void Start()
    {
        BestRaceSeconds = PlayerPrefs.GetFloat(BestTimeKey, 0f);
        CountdownRemaining = Mathf.Max(0f, CountdownSeconds);
        if (Racers == null) return;
        for (int i = 0; i < Racers.Length; i++)
        {
            if (Racers[i] == null) continue;
            Racers[i].Director = this;
            Racers[i].RacerIndex = i;
            Racers[i].ResetProgress();
        }
    }

    private void Update()
    {
        if (State == RaceState.Countdown)
        {
            CountdownRemaining -= Time.deltaTime;
            if (CountdownRemaining <= 0f)
            {
                CountdownRemaining = 0f;
                State = RaceState.Racing;
            }
        }
        else if (State == RaceState.Racing)
        {
            ElapsedRaceSeconds += Time.deltaTime;
        }
    }

    public void NotifyFinished(RacerProgress racer)
    {
        if (racer != null && racer.IsPlayer)
        {
            if (racer.FinishTime > 0f &&
                (BestRaceSeconds <= 0f || racer.FinishTime < BestRaceSeconds))
            {
                BestRaceSeconds = racer.FinishTime;
                PlayerPrefs.SetFloat(BestTimeKey, BestRaceSeconds);
                PlayerPrefs.Save();
            }
            State = RaceState.Results;
        }
    }

    private string BestTimeKey => "nicktoons_private.best_race." + TrackId;

    public int GetPlace(RacerProgress racer)
    {
        if (racer == null || Racers == null) return 0;
        int place = 1;
        foreach (RacerProgress other in Racers)
        {
            if (other == null || other == racer) continue;
            if (IsAhead(other, racer)) place++;
        }
        return place;
    }

    private bool IsAhead(RacerProgress a, RacerProgress b)
    {
        if (a.Finished && b.Finished)
            return a.FinishTime < b.FinishTime ||
                   (Mathf.Approximately(a.FinishTime, b.FinishTime) && a.RacerIndex < b.RacerIndex);
        if (a.Finished != b.Finished) return a.Finished;

        float aProgress = a.GetProgressScore(Checkpoints, CheckpointsPerLap);
        float bProgress = b.GetProgressScore(Checkpoints, CheckpointsPerLap);
        if (Mathf.Abs(aProgress - bProgress) > 0.001f) return aProgress > bProgress;
        return a.RacerIndex < b.RacerIndex;
    }
}
