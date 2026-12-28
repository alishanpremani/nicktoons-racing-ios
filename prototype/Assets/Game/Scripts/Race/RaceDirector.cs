using UnityEngine;
using UnityEngine.SceneManagement;

public enum RaceMode
{
    RaceForFun,
    TimeTrial,
    Cup
}

public enum RaceState
{
    Menu,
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

    public RaceState State { get; private set; } = RaceState.Menu;
    public RaceMode Mode { get; private set; } = RaceMode.RaceForFun;
    public float CountdownRemaining { get; private set; }
    public float ElapsedRaceSeconds { get; private set; }
    public float BestRaceSeconds { get; private set; }
    public float BestLapSeconds { get; private set; }
    public int PlayerFinishPlace { get; private set; }
    public bool RaceActive => State == RaceState.Racing;
    // Results freeze scoring and controls, while the karts keep circulating.
    public bool RaceMotionActive => State == RaceState.Racing ||
        State == RaceState.Results;
    public int ActiveRacerCount => Mode == RaceMode.TimeTrial ? 1 : Racers == null ? 0 : Racers.Length;
    public int CupRaceNumber => CupProgression.RaceIndex + 1;

    public bool HardRivals { get; private set; }
    private float flashAvailableAt;
    public void RecordFlashUse() => flashAvailableAt = ElapsedRaceSeconds + 12f;

    // Only checked on pickup. A stolen flash moves with its holder.
    public bool CanDrawFlash()
    {
        if (ElapsedRaceSeconds < flashAvailableAt || Mode == RaceMode.TimeTrial) return false;
        if (Racers != null)
            foreach (var racer in Racers)
                if (racer && racer.gameObject.activeInHierarchy &&
                    racer.TryGetComponent<ItemHolder>(out var holder) && holder.HasFlash)
                    return false;
        return true;
    }

    private static bool restartIntoRace;
    private static RaceMode restartMode;

    private void Start()
    {
        Time.timeScale = 1f;
        BestRaceSeconds = PlayerPrefs.GetFloat(BestRaceKey(RaceMode.RaceForFun), 0f);
        BestLapSeconds = 0f;
        if (Racers == null) return;
        for (int i = 0; i < Racers.Length; i++)
        {
            if (Racers[i] == null) continue;
            Racers[i].Director = this;
            Racers[i].RacerIndex = i;
            Racers[i].ResetProgress();
        }
        if (restartIntoRace)
        {
            RaceMode mode = restartMode;
            restartIntoRace = false;
            BeginRace(mode);
        }
    }

    public void BeginRace(RaceMode mode)
    {
        if (State != RaceState.Menu) return;
        Mode = mode;
        TotalLaps = mode == RaceMode.Cup ? CupProgression.CupLaps : CupProgression.MenuLaps;
        BestRaceSeconds = PlayerPrefs.GetFloat(BestRaceKey(mode), 0f);
        BestLapSeconds = mode == RaceMode.TimeTrial
            ? PlayerPrefs.GetFloat(BestLapKey, 0f) : 0f;
        ElapsedRaceSeconds = 0f;
        flashAvailableAt = 0f;
        PlayerFinishPlace = 0;
        CountdownRemaining = Mathf.Max(0f, CountdownSeconds);
        ConfigurePlayerSpeed(mode, mode == RaceMode.Cup
            ? CupProgression.Difficulty : CupProgression.MenuDifficulty);
        if (Racers != null)
        {
            foreach (RacerProgress racer in Racers)
            {
                if (racer == null) continue;
                racer.ResetProgress();
                if (racer.TryGetComponent<RacerVisualIdentity>(out var identity) &&
                    racer.TryGetComponent<KartMotor>(out var motor))
                {
                    RacerTuning.For(identity.RacerId).Apply(motor);
                    if (racer.IsPlayer)
                        KartPaint.Apply(identity.VisualRoot, KartPaint.Load(identity.RacerId));
                }
                if (!racer.TryGetComponent<KartPace>(out _))
                    racer.gameObject.AddComponent<KartPace>();
                if (!racer.IsPlayer)
                    racer.gameObject.SetActive(mode != RaceMode.TimeTrial);
            }
        }
        foreach (ItemBox box in FindObjectsByType<ItemBox>(FindObjectsSortMode.None))
            box.gameObject.SetActive(mode != RaceMode.TimeTrial);
        if (mode != RaceMode.TimeTrial) PineappleCrate.Populate(this);
        TrackSignage.LoadFor(this);
        CourseVistas.Install(this);
        KartSurfaceEffects.Attach(this);
        State = RaceState.Countdown;
    }

    private void ConfigurePlayerSpeed(RaceMode mode, int difficulty)
    {
        if (Racers == null) return;
        KartMotor player = null;
        KartMotor opponent = null;
        foreach (RacerProgress racer in Racers)
        {
            if (racer == null) continue;
            KartMotor motor = racer.GetComponent<KartMotor>();
            if (racer.IsPlayer) player = motor;
            else if (opponent == null) opponent = motor;
        }
        if (player == null || opponent == null) return;
        // Easy is five mph faster, Hard five mph slower; the AI baseline is
        // unchanged. Time Trial uses equal speed for comparable records.
        HardRivals = mode != RaceMode.TimeTrial && difficulty == 2;
        int step = mode == RaceMode.TimeTrial ? 0 :
            difficulty == 0 ? 1 : difficulty == 2 ? -1 : 0;
        const float fiveMilesPerHour = 2.2352f;
        player.TopSpeed = opponent.TopSpeed + step * fiveMilesPerHour;
        player.MaximumHorizontalSpeed = opponent.MaximumHorizontalSpeed +
            step * fiveMilesPerHour;
    }

    public void RestartCurrentRace()
    {
        restartMode = Mode;
        restartIntoRace = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        restartIntoRace = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("PlayableRace");
    }

    public static void LaunchRace(string scene, RaceMode mode)
    {
        restartMode = mode;
        restartIntoRace = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    public void ContinueCup()
    {
        if (Mode != RaceMode.Cup || !CupProgression.ResultRecorded) return;
        if (CupProgression.CupFinished)
        {
            CupProgression.Exit();
            ReturnToMenu();
            return;
        }
        CupProgression.Advance();
        LaunchRace(CupProgression.Scenes[CupProgression.RaceIndex], RaceMode.Cup);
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
            PlayerFinishPlace = GetPlace(racer);
            if (racer.FinishTime > 0f &&
                (BestRaceSeconds <= 0f || racer.FinishTime < BestRaceSeconds))
            {
                BestRaceSeconds = racer.FinishTime;
                PlayerPrefs.SetFloat(BestRaceKey(Mode), BestRaceSeconds);
                PlayerPrefs.Save();
            }
            if (Mode == RaceMode.Cup) CupProgression.Record(this);
            State = RaceState.Results;
        }
    }

    public void NotifyLapCompleted(RacerProgress racer, float lapSeconds)
    {
        if (Mode != RaceMode.TimeTrial || racer == null || !racer.IsPlayer ||
            lapSeconds <= 0f) return;
        if (BestLapSeconds > 0f && lapSeconds >= BestLapSeconds) return;
        BestLapSeconds = lapSeconds;
        PlayerPrefs.SetFloat(BestLapKey, BestLapSeconds);
        PlayerPrefs.Save();
    }

    private string BestRaceKey(RaceMode mode) => RecordKey(mode, TotalLaps, TrackId);
    public static string RecordKey(RaceMode mode, int laps, string trackId) => (mode == RaceMode.TimeTrial
        ? "nicktoons_private.best_time_trial_race." + trackId
        : "nicktoons_private.best_race." + trackId) + ".long1" + (laps == 3 ? "" : "." + laps);
    public static string LapRecordKey(string trackId) => "nicktoons_private.best_time_trial_lap." + trackId + ".long1";
    private string BestLapKey => LapRecordKey(TrackId);

    public int GetPlace(RacerProgress racer)
    {
        if (Mode == RaceMode.TimeTrial) return 1;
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
