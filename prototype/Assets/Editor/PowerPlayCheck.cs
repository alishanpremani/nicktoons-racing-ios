using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Unity -batchmode -executeMethod PowerPlayCheck.Run (without -quit).
// Isolated lanes and real physics contacts. No scene asset is modified.
public static class PowerPlayCheck
{
    static int frame, previous;
    static ItemHolder nut, jelly, bubble, toast, crumb, spin, flashed, warp, first, second, goo, powder, canA, canB;
    static RearStatusHazard litter, waitingCan, waitingLitter, waitingGoo;
    static RearPowderHazard waitingPowder;
    static ItemHolder waitingDriver;
    static bool failed;

    public static void Run()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SessionState.SetBool("PowerQA", true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Init()
    {
        if (!SessionState.GetBool("PowerQA", false)) return;
        EditorApplication.update += Step;
        Application.logMessageReceived += (text, trace, type) =>
        {
            if (type == LogType.Exception || type == LogType.Error) failed = true;
        };
    }

    static void Check(bool ok, string label)
    {
        if (!ok) throw new System.Exception(label);
        Debug.Log("PASS " + label);
    }

    static ItemHolder Kart(float x, float z, bool full = false)
    {
        var go = new GameObject("QA " + x);
        go.transform.position = new Vector3(x,.45f,z);
        go.AddComponent<BoxCollider>().size = new Vector3(1.4f,.9f,2f);
        go.AddComponent<KartMotor>();
        go.AddComponent<BoostReserve>();
        var holder = go.AddComponent<ItemHolder>();
        if (full) holder.CollectPineapples(10);
        return holder;
    }

    static void Fire(ItemHolder kart, HeldItemKind kind)
    {
        if (!kart.TryCollect(kind)) throw new System.Exception("Cannot collect " + kind);
        kart.UseHeldItem();
        if (kart.HasItem) throw new System.Exception("Cannot use " + kind);
    }

    static ItemHolder Reflect(float x, HeldItemKind kind)
    {
        var shooter = Kart(x, 0, kind != HeldItemKind.Coconut);
        var guard = Kart(x, 12, true);
        Fire(guard, HeldItemKind.Shield);
        Fire(shooter, kind);
        return shooter;
    }

    static Transform Point(float x, float z)
    {
        var t = new GameObject("Route").transform;
        t.position = new Vector3(x,0,z);
        return t;
    }

    static void Group(float x, params ItemHolder[] drivers)
    {
        var race = new GameObject("Test race").AddComponent<RaceDirector>();
        race.enabled = false;
        race.Racers = new RacerProgress[drivers.Length];
        race.Checkpoints = new []{ Point(x, -10), Point(x, 150) };
        race.CheckpointsPerLap = 2;
        typeof(RaceDirector).GetProperty("State").SetValue(race, RaceState.Racing);
        for (int i=0; i<drivers.Length; i++)
        {
            var kart = drivers[i].gameObject;
            var progress = race.Racers[i] = kart.AddComponent<RacerProgress>();
            progress.Director = race;
            progress.RacerIndex = i;
            progress.ResetProgress();
            kart.AddComponent<KartRespawn>().Waypoints = race.Checkpoints;
        }
    }

    static void Begin()
    {
        Time.captureDeltaTime = .02f;
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position = new Vector3(200, -.5f, 40);
        ground.transform.localScale = new Vector3(500,1,220);
        nut = Reflect(0, HeldItemKind.Coconut);
        jelly = Reflect(30, HeldItemKind.Jellyfish);
        bubble = Reflect(60, HeldItemKind.Bubble);
        toast = Reflect(90, HeldItemKind.Crouton);
        crumb = Kart(120, 27.6f);
        Fire(Kart(120,0,true), HeldItemKind.Crouton);
        spin = Kart(150,0);
        var caster = Kart(150,12,true);
        Group(150,caster,spin);
        Fire(caster, HeldItemKind.Stumpy);
        flashed = Kart(180,0);
        var camera = Kart(180,12,true);
        Group(180,camera,flashed);
        flashed.Motor.SetCommand(0,1,0,true);
        Fire(camera, HeldItemKind.CameraFlash);
        flashed.Motor.ApplyTrackBoost(1.4f,5f);
        Check(flashed.Motor.TurboDisabled && !flashed.Motor.IsBoosting, "flash interrupts active boost and rejects pad");
        flashed.Motor.SetCommand(0,0,0,false);
        warp = Kart(210,0,true);
        Group(210,warp,Kart(210,40),Kart(210,80));
        Fire(warp,HeldItemKind.TimeMachine);
        litter = RearStatusHazard.Spawn(Kart(240,3.4f,true), HeldItemKind.GrittyLitter);
        first = Kart(240,0);
        Fire(Kart(241.8f,0),HeldItemKind.Shield);
        Fire(Kart(270,3.4f,true), HeldItemKind.Goooze);
        Kart(270,0);
        goo = Kart(272.7f,0);
        Fire(Kart(300,3.4f,true), HeldItemKind.Powder);
        powder = Kart(300,0);
        Fire(Kart(330,3.4f,true), HeldItemKind.Trashcan);
        canA = Kart(328,0);
        canB = Kart(332,0);
        Fire(Kart(360,0,true), HeldItemKind.Coconut);
        var plain = Kart(390,0);
        Fire(plain, HeldItemKind.Shield);
        plain.CollectPineapples(10);
        Check(plain.ShieldRemaining == 5 && !plain.ReflectsProjectiles,"ordinary shield stays ordinary");
        foreach (string name in new[]{"PrismaticShield","GoldenWake","PowderMist"})
        {
            var shader = Resources.Load<Shader>(name);
            Check(shader && !ShaderUtil.ShaderHasError(shader), name + " shader");
        }
        waitingCan = RearStatusHazard.Spawn(Kart(-10,3.4f), HeldItemKind.Trashcan);
        waitingLitter = RearStatusHazard.Spawn(Kart(-20,3.4f), HeldItemKind.GrittyLitter);
        waitingGoo = RearStatusHazard.Spawn(Kart(-30,3.4f,true), HeldItemKind.Goooze);
        waitingPowder = RearPowderHazard.Spawn(Kart(-40,3.4f,true));
        waitingDriver = Kart(-10,70);
        waitingDriver.BeginItemShuffle(HeldItemKind.Coconut);
        waitingDriver.UseHeldItem();
        Physics.SyncTransforms();
    }

    static void Step()
    {
        if (!EditorApplication.isPlaying || previous == Time.frameCount) return;
        previous = Time.frameCount;
        try
        {
            switch (++frame)
            {
                case 5: Begin(); break;
                case 15:
                    Check(spin.transform.position.y > .62f && spin.Motor.ItemSpinDegreesPerSecond > 0, "Stumpy lifts spinning body");
                    Check(first.ActiveStatus == HeldItemKind.GrittyLitter && litter, "litter survives first hit and shield contact");
                    Check(canA.ActiveStatus == HeldItemKind.Trashcan && canB.ActiveStatus == HeldItemKind.Trashcan,"both trashcans hit");
                    Check(powder.PowderFogRemaining > 3, "powder affects visibility");
                    var trails = Object.FindObjectsByType<TrailRenderer>(FindObjectsSortMode.None);
                    var golden = Resources.Load<Shader>("GoldenWake");
                    Check(System.Array.FindAll(trails, t => t.GetComponent<CoconutProjectile>() &&
                        t.sharedMaterial && t.sharedMaterial.shader == golden).Length == 3, "three golden trails");
                    break;
                case 29:
                    Check(warp.transform.position.z > 40 && warp.transform.position.z < 65,"first time hop");
                    Check(spin.transform.position.y < .53f,"Stumpy lands under gravity");
                    Check(goo.ActiveStatus == HeldItemKind.Goooze,"spread reaches second kart");
                    second = Kart(238.2f,0);
                    break;
                case 43:
                    Check(!litter && second.ActiveStatus == HeldItemKind.GrittyLitter,"litter consumed after second contact");
                    Check(nut.Motor.IsFlipping, "reflected coconut");
                    Check(bubble.Motor.IsStunned && bubble.transform.Find("Bubble surge"), "reflected bubble and foam");
                    Check(jelly.RainRemaining > 4 && jelly.transform.Find("Sting storm") &&
                        Mathf.Approximately(jelly.Motor.ItemTopSpeedMultiplier,.9f),"reflected jelly and storm");
                    break;
                case 66:
                    Check(warp.transform.position.z > 80 && !warp.GetComponent<TimeMachineWarp>(), "second time hop and cleanup");
                    warp.Motor.SetCommand(0,1,0,false);
                    Check(warp.Motor.IsBoosting,"powered exit boost");
                    Check(toast.Motor.IsStunned,"reflected crouton");
                    Check(crumb.Motor.IsStunned,"secondary crumb outside main blast");
                    break;
                case 180:
                    flashed.Motor.SetCommand(0,1,0,true);
                    Check(!flashed.Motor.TurboDisabled && flashed.Motor.IsBoosting && powder.PowderFogRemaining == 0,"turbo and vision restored");
                    break;
                case 300:
                    Check(!jelly.transform.Find("Sting storm") && jelly.RainRemaining == 0,"rain clears");
                    Time.captureDeltaTime = .10f;
                    break;
                case 500:
                    Check(waitingCan && waitingLitter && waitingGoo && waitingPowder, "untriggered traps persist over 25 seconds");
                    Check(waitingDriver.HeldItem == HeldItemKind.Coconut, "fast reveal never auto-fires");
                    var delayed = Kart(-10,0);
                    var late = delayed.GetComponent<Collider>();
                    waitingCan.SendMessage("OnTriggerEnter", late);
                    Check(delayed.ActiveStatus == HeldItemKind.Trashcan, "old trashcan still triggers");
                    End(failed ? 1 : 0);
                    break;
            }
        }
        catch (System.Exception e) { Debug.LogException(e); End(1); }
    }

    static void End(int code)
    {
        SessionState.SetBool("PowerQA",false);
        EditorApplication.update -= Step;
        Time.captureDeltaTime = 0;
        EditorApplication.Exit(code);
    }
}
