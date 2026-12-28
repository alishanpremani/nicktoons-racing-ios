using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Editor-only. Invoke a simulation in batch mode without -quit. No scene,
// result or personal best is saved. Physics keeps the project's fixed step.
// The accelerated Update tick makes this a balance sample, not an FPS test.
public static class CombatSimulation
{
    private const string Key = "QA.CombatSimulation";
    private const float Window = 115f;
    private static int frame, lastFrame, track;
    private static bool solo, hard, failed;
    private static RaceDirector race;
    private static Driver[] grid;
    private static float previousFlash, minimumFlashGap, nextRankSample;
    private static int flashes, shots, rankGains, threats, rapidHits, offSamples, samples;

    private sealed class Driver
    {
        public RacerProgress racer;
        public KartMotor motor;
        public ItemHolder items;
        public Rigidbody body;
        public float used = -100f, hit = -100f, stun, longestStun;
        public int place, positionAtThirty;
        public bool danger;
    }

    public static void Run() => Start(false);
    public static void Hard() => Start(false, true);
    public static void Solo() => Start(true);

    private static void Start(bool control, bool strengthTest = false)
    {
        EditorSceneManager.OpenScene("Assets/Scenes/" + CupProgression.Scenes[0] + ".unity");
        SessionState.SetInt(Key, strengthTest ? 3 : control ? 2 : 1);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Init()
    {
        int mode = SessionState.GetInt(Key, 0);
        if (mode == 0) return;
        solo = mode == 2;
        hard = mode == 3;
        EditorApplication.update += Tick;
        Application.logMessageReceived += (message, trace, type) =>
        {
            if (type == LogType.Exception || type == LogType.Error) failed = true;
        };
    }

    private static void Begin()
    {
        Random.InitState(3815 + track);
        Time.captureDeltaTime = .10f;
        Application.targetFrameRate = -1;
        race = Object.FindFirstObjectByType<RaceDirector>();
        if (!race || race.Racers.Length != 8) throw new System.Exception("Invalid grid");
        var player = race.Racers[0];
        player.GetComponent<MobileKartInput>().enabled = false;
        race.BeginRace(solo ? RaceMode.TimeTrial : RaceMode.RaceForFun);
        // Exercise Hard without changing the saved difficulty.
        if (hard)
        {
            typeof(RaceDirector).GetMethod("ConfigurePlayerSpeed",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(race, new object[]{ RaceMode.RaceForFun, 2 });
            if (!race.HardRivals) throw new System.Exception("Difficulty override failed");
        }
        // Use the real player kart and its AI finish pilot. Disable player
        // record writes for this transient test, including time-trial laps.
        player.IsPlayer = false;
        var pilot = player.GetComponent<AIDriver>();
        pilot.ResultsOnly = false;
        pilot.PreferredSpeed = pilot.Motor.TopSpeed;
        grid = new Driver[race.ActiveRacerCount];
        for (int i = 0; i < grid.Length; i++)
        {
            var r = race.Racers[i];
            grid[i] = new Driver {racer=r, items=r.GetComponent<ItemHolder>(),
                body=r.GetComponent<Rigidbody>(), motor=r.GetComponent<KartMotor>()};
        }
        previousFlash = -100f;
        minimumFlashGap = float.PositiveInfinity;
        flashes = shots = rankGains = threats = rapidHits = offSamples = samples = 0;
        nextRankSample = 1f;
    }

    private static void Observe(Driver d, float now, bool rankSample)
    {
        if (d.items.LastUsedItemTime > d.used)
        {
            shots++;
            d.used = d.items.LastUsedItemTime;
            if (d.items.LastUsedItemKind == HeldItemKind.CameraFlash)
            {
                if (flashes++ > 0) minimumFlashGap = Mathf.Min(minimumFlashGap, d.used - previousFlash);
                previousFlash = d.used;
                if (race.CanDrawFlash()) throw new System.Exception("Flash cooldown was not applied");
            }
        }
        if (d.motor.LastHitTime > d.hit)
        {
            if (d.motor.LastHitTime - d.hit < 1.3f) rapidHits++;
            d.hit = d.motor.LastHitTime;
        }
        d.stun = d.motor.IsStunned ? d.stun + Time.deltaTime : 0f;
        d.longestStun = Mathf.Max(d.longestStun, d.stun);
        samples++;
        if (d.motor.OffTrack) offSamples++;
        bool danger = ProjectileThreat.TryFind(d.items, d.body, out var prediction);
        if (danger && (!(prediction.Seconds >= 0 && prediction.Seconds <= 1.35f)
                    || prediction.Seconds < d.items.ShieldRemaining || !(prediction.Radius > 0f)))
            throw new System.Exception("Invalid projectile warning");
        if (danger && !d.danger) threats++;
        d.danger = danger;
        if (!rankSample) return;
        int place = race.GetPlace(d.racer);
        if (d.place > place) rankGains += d.place - place;
        d.place = place;
        if (d.positionAtThirty == 0 && now >= 30f) d.positionAtThirty = place;
    }

    private static void Report()
    {
        int hits = 0, blocks = 0, comebacks = 0, back = 0, oneLap = 0;
        float worst = 0;
        string splits = "";
        foreach (var d in grid)
        {
            hits += d.items.SuccessfulWeaponHits;
            blocks += d.items.BlockedWeaponHits;
            worst = Mathf.Max(worst, d.longestStun);
            if (d.positionAtThirty > 4)
            {
                back++;
                if (race.GetPlace(d.racer) <= 3) comebacks++;
            }
            var r = d.racer;
            if (r.LapsCompleted > 0) oneLap++;
            splits += $" {r.RacerIndex}=";
            if (r.LapsCompleted == 0) splits += "waitingGate" + r.NextCheckpoint;
            for (int j=0; j<r.LapsCompleted; j++)
                splits += (j>0 ? "/" : "") + r.LapTimes[j].ToString("F1") + (r.WarpedLaps[j] ? "*" : "");
        }
        string gap = flashes < 2 ? "n/a" : minimumFlashGap.ToString("F1");
        Debug.Log($"SIM {CupProgression.Scenes[track]} {(solo ? "solo" : "pack")} seconds={race.ElapsedRaceSeconds:F1} lapsBySlot:{splits}");
        Debug.Log($"SIM completedFirst={oneLap}/{grid.Length} uses={shots} hits={hits} blocked={blocks} flashes={flashes} minFlashGap={gap} " +
            $"placeGains1Hz={rankGains} backHalfAt30ToPodium={comebacks}/{back} warningEpisodes={threats} rapidImpacts={rapidHits} longestStun={worst:F1} offRoad={100f * offSamples/samples:F1}%");
        if (oneLap != grid.Length || worst > 3f || minimumFlashGap < 11.9f)
        {
            Debug.LogError("SIM review missing laps, sustained stun or flash spacing");
            failed = true;
        }
    }

    private static void Tick()
    {
        if (!EditorApplication.isPlaying || Time.frameCount == lastFrame) return;
        lastFrame = Time.frameCount;
        try
        {
            if (++frame == 10) Begin();
            if (frame > 1400) throw new System.TimeoutException("Race stalled");
            if (frame < 11 || !race.RaceActive) return;
            float now = race.ElapsedRaceSeconds;
            bool rankSample = now >= nextRankSample;
            if (rankSample) nextRankSample += 1f;
            foreach (var d in grid) Observe(d, now, rankSample);
            if (now < Window && (!solo || grid[0].racer.LapsCompleted == 0)) return;
            Report();
            if (++track >= CupProgression.Scenes.Length) { End(failed ? 1 : 0); return; }
            frame = 0;
            EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/" + CupProgression.Scenes[track] + ".unity",
                new LoadSceneParameters(LoadSceneMode.Single));
        }
        catch (System.Exception ex) { Debug.LogException(ex); End(1); }
    }

    private static void End(int status)
    {
        SessionState.EraseInt(Key);
        EditorApplication.update -= Tick;
        Time.captureDeltaTime = 0;
        EditorApplication.Exit(status);
    }
}
