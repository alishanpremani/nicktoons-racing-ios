using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

// Run in batch mode without -quit. Physics and pickup checks run in Play Mode.
public static class DriftPlayCheck
{
    static int frame, previous, scene;
    static KartMotor[] motors;
    static ItemHolder driver;
    static PineappleCrate crate;

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/PlayableRace.unity");
        SessionState.SetBool("DriftQA", true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Init()
    {
        if (SessionState.GetBool("DriftQA", false)) EditorApplication.update += Step;
    }

    static void Check(bool ok, string detail)
    {
        if (!ok) throw new System.Exception(detail);
        Debug.Log("PASS " + detail);
    }

    static void CheckPickups()
    {
        foreach (HeldItemKind kind in System.Enum.GetValues(typeof(HeldItemKind)))
        {
            if (kind == HeldItemKind.None) continue;
            Check(Resources.Load<GameObject>("Weapons/Gold/" + kind) &&
                Resources.Load<Texture2D>("ItemIcons/Gold/" + kind), "gold art " + kind);
        }
        Check(driver.TryCollect(HeldItemKind.Coconut), "player can collect a coconut");
        driver.UseHeldItem();
        var shot = System.Array.Find(Object.FindObjectsByType<CoconutProjectile>(FindObjectsSortMode.None),
            c => c.Owner == driver);
        ProjectilePickup.Attach(shot); // Same frame as spawn, before Start.
        var collider = shot.GetComponent<Collider>();
        shot.RearShot = true;
        Check(!ProjectilePickup.Collector(collider), "rear shots cannot collect");
        shot.RearShot = false;
        var reserve = driver.GetComponent<BoostReserve>();
        Object.FindFirstObjectByType<BoostToken>().SendMessage("OnTriggerEnter", collider);
        Check(reserve.LastPickupTime == Time.time, "shot credits turbo");
        crate.SendMessage("OnTriggerEnter", collider);
        Check(!crate.Available && driver.Pineapples == 4, "shot breaks pineapple crate");
        driver.CollectPineapples(10);
        var second = System.Array.Find(Object.FindObjectsByType<PineappleCrate>(FindObjectsSortMode.None),
            c => c.Available);
        second.SendMessage("OnTriggerEnter", driver.GetComponent<Collider>());
        Check(!second.Available && driver.Pineapples == 10, "full kart breaks crate");
        Object.FindFirstObjectByType<ItemBox>().SendMessage("OnTriggerEnter", collider);
        Check(driver.IsShuffling && !driver.TryCollect(HeldItemKind.Coconut), "shot starts one protected shuffle");
        Object.Destroy(shot.gameObject);
    }

    static void Begin()
    {
        Time.captureDeltaTime = .02f;
        var race = Object.FindFirstObjectByType<RaceDirector>();
        foreach (var ai in Object.FindObjectsByType<AIDriver>(FindObjectsSortMode.None)) ai.enabled = false;
        race.BeginRace(RaceMode.RaceForFun);
        typeof(RaceDirector).GetProperty("State").SetValue(race, RaceState.Racing);
        var crates = Object.FindObjectsByType<PineappleCrate>(FindObjectsSortMode.None);
        Check(crates.Length >= 10, CupProgression.Scenes[scene] + " crates " + crates.Length);
        crate = crates[0];
        driver = GameObject.Find("Player Kart").GetComponent<ItemHolder>();
        driver.GetComponent<MobileKartInput>().enabled = false;
        driver.GetComponent<Rigidbody>().position = crate.transform.position;
        if (scene != 0) return;

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.position = new Vector3(0,99.5f,0);
        floor.transform.localScale = new Vector3(600,1,300);
        motors = new KartMotor[8];
        for (int i=0; i<motors.Length; i++)
        {
            var go = new GameObject("QA drift " + i);
            go.transform.position = new Vector3(-220 + i * 60, 100.4f, -40);
            go.AddComponent<BoxCollider>().size = new Vector3(1.4f,.8f,2.2f);
            go.AddComponent<BoostReserve>();
            var m = motors[i] = go.AddComponent<KartMotor>();
            go.AddComponent<ItemHolder>();
            go.GetComponent<Rigidbody>().linearVelocity = Vector3.forward * m.TopSpeed;
            m.SetCommand(i == 3 || i >= 6 ? 0 : 1,1,0,false);
            if (i < 6) m.SetJumpHeld(true);
            if (i == 4) m.OffTrack = true;
            if (i == 7) go.GetComponent<ItemHolder>().CollectPineapples(10);
        }
        Physics.SyncTransforms();
    }

    static void Shots()
    {
        var shooter = motors[7].GetComponent<ItemHolder>();
        Check(shooter.Powered && shooter.TryCollect(HeldItemKind.Coconut), "powered inventory");
        shooter.UseHeldItem();
        Check(Object.FindObjectsByType<CoconutProjectile>(FindObjectsSortMode.None).Length == 3,"coconut spread");
        shooter.TryCollect(HeldItemKind.Bubble);
        shooter.UseHeldItem();
        Check(Object.FindFirstObjectByType<BubbleProjectile>().TrapSeconds == 2.1f, "bubble upgrade");
        var toast = ArcCroutonProjectile.Spawn(shooter);
        var powder = RearPowderHazard.Spawn(shooter);
        var trash = RearStatusHazard.Spawn(shooter,HeldItemKind.Trashcan);
        Check(shooter.TryApplyHit(.3f) && !shooter.Powered && shooter.Pineapples == 7 &&
            !shooter.TryApplyHit(.3f) && shooter.Pineapples == 7, "only accepted damage costs fruit");
        Check(toast.BlastRadius == 10 && powder.SpeedMultiplier == .32f &&
            trash.transform.localScale.x == 1.35f, "fired upgrades survive damage");
    }

    // Run in separate scenes so attacks can't influence later assertions.
    static void WeaponChecks()
    {
        var race = driver.GetComponent<RacerProgress>().Director;
        var victim = race.Racers[1].GetComponent<ItemHolder>();
        var reserve = driver.GetComponent<BoostReserve>();
        float startBoost = reserve.Current;
        driver.CollectPineapples(10);
        victim.CollectPineapples(10);
        if (scene == 1)
        {
            var fuel = victim.GetComponent<BoostReserve>();
            fuel.Add(3f);
            victim.TryCollect(HeldItemKind.Goooze);
            driver.TryCollect(HeldItemKind.TotemMagic);
            driver.UseHeldItem();
            Check(driver.HeldItem == HeldItemKind.Goooze && victim.Pineapples == 7 &&
                reserve.Current == startBoost + 2f && fuel.Current == 1f, $"powered steal {driver.HeldItem}, fruit {victim.Pineapples} boost {reserve.Current}, victim {victim.HeldItem}, state {race.State} last {driver.LastItemResult} stun {driver.Motor.IsStunned}");
            driver.UseHeldItem();
            var goo = Object.FindFirstObjectByType<RearStatusHazard>();
            var litter = RearStatusHazard.Spawn(driver,HeldItemKind.GrittyLitter);
            Check(goo.transform.localScale.z > 1 && litter.transform.localScale.x > 1.7f, "wider hazard footprints");
            JellyfishProjectile.Spawn(driver,true);
            var jelly = Object.FindFirstObjectByType<JellyfishProjectile>();
            Check(jelly.UntargetedLifetime == 12f && jelly.TurnDegreesPerSecond == 330f, "powered jellyfish");
            var last = System.Array.Find(race.Racers, r => race.GetPlace(r) == 8).GetComponent<ItemHolder>();
            last.CollectPineapples(10);
            last.Motor.SetCommand(0,1,0,false);
            Check(last.TryCollect(HeldItemKind.TimeMachine), "warp eligible");
            last.UseHeldItem();
            Check(!last.HasItem && last.GetComponent<TimeMachineWarp>(), "powered warp started");
        }
        else if (scene == 2)
        {
            driver.TryCollect(HeldItemKind.CameraFlash);
            driver.UseHeldItem();
            Check(reserve.Current == startBoost + 2f && Mathf.Approximately(victim.FlashRemaining,3.25f) &&
                victim.Pineapples == 7 && victim.Motor.TurboDisabled && !race.CanDrawFlash(), "flash boost and unchanged blackout");
        }
        else
        {
            driver.TryCollect(HeldItemKind.Stumpy);
            driver.UseHeldItem();
            Check(Mathf.Approximately(victim.StatusRemaining,1.85f) && victim.Pineapples == 7, "powered Stumpy");
        }
    }

    static void Step()
    {
        if (!EditorApplication.isPlaying || previous == Time.frameCount) return;
        previous = Time.frameCount;
        try
        {
            if (++frame == 15) Begin();
            if (frame < 20) return;
            if (frame == 20)
                Check(driver.Pineapples == 2 && !crate.Available,"crate collected once");
            if (scene == 0)
            {
                for (int i=0;i<3;i++)
                {
                    int release = 15 + 30*(i+1)+6;
                    var m = motors[i];
                    if (frame == release)
                    {
                        Check(m.DriftLevel == i+1 && m.SpeedMetersPerSecond < m.TopSpeed &&
                            Mathf.Abs(Vector3.Dot(m.transform.right, m.GetComponent<Rigidbody>().linearVelocity)) > 1,
                            "tier " + (i+1) + " slip speed " + m.SpeedMetersPerSecond + " level " + m.DriftLevel);
                        m.SetJumpHeld(false);
                        m.SetCommand(0,1,0,false);
                    }
                    if (frame == release+3)
                        Check(m.DriftTurboLevel == i+1 && m.IsBoosting &&
                            m.GetComponent<BoostReserve>().Current == .5f*(i+1), "release tier " + (i+1));
                }
                if (frame == 60)
                {
                    Check(motors[5].DriftLevel == 1,"drift before hit");
                    motors[5].ApplyHit(.2f);
                    motors[5].SetJumpHeld(false);
                    float bonus = motors[7].SpeedMetersPerSecond - motors[6].SpeedMetersPerSecond;
                    Check(Mathf.Abs(bonus-1.34112f)<.04f, "pineapple speed bonus " + bonus);
                }
                if (frame == 120)
                {
                    Check(motors[3].DriftProgress == 0 && motors[4].DriftProgress == 0 &&
                        motors[5].GetComponent<BoostReserve>().Current == 0,"no straight, off-road or interrupted bonus");
                    Shots();
                }
                if (frame < 275) return;
                Check(crate.Available && driver.Pineapples == 2, "crate respawns without stationary farming");
                CheckPickups();
                Check(!ShaderUtil.ShaderHasError(Resources.Load<Shader>("TurboWake")), "wake shader");
            }
            else WeaponChecks();
            if (++scene == CupProgression.Scenes.Length) { End(0); return; }
            frame = 0;
            EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/"+CupProgression.Scenes[scene]+".unity",
                new LoadSceneParameters(LoadSceneMode.Single));
        }
        catch (System.Exception e) { Debug.LogException(e); End(1); }
    }

    static void End(int code)
    {
        SessionState.SetBool("DriftQA", false);
        EditorApplication.update -= Step;
        Time.captureDeltaTime = 0f;
        EditorApplication.Exit(code);
    }
}
