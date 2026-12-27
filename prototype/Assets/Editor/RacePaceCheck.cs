using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Play Mode only. No export, scene saves or changes to the player's garage.
public static class RacePaceCheck
{
    static int frame, previous;
    static RaceDirector race;
    static KartPace leader, chase, starter;
    static ItemHolder damaged, collector;
    static int armed, drifts, drafts, fruit, moves;
    static bool failed;

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/PlayableRace.unity");
        SessionState.SetBool("RacePaceQA",true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Init()
    {
        if (!SessionState.GetBool("RacePaceQA",false)) return;
        EditorApplication.update += Step;
        Application.logMessageReceived += (text,trace,type) =>
        {
            if (type == LogType.Exception || type == LogType.Error) failed = true;
        };
    }

    static void Check(bool ok, string label)
    {
        if (!ok) throw new System.Exception(label);
        Debug.Log("PASS " + label);
    }

    static KartPace Make(float x, float z, RaceDirector director)
    {
        var kart = new GameObject("Test kart");
        kart.transform.position = new Vector3(x,100.45f,z);
        kart.AddComponent<BoxCollider>().size = new Vector3(1.4f,.9f,2f);
        kart.AddComponent<KartMotor>();
        kart.AddComponent<BoostReserve>();
        kart.AddComponent<ItemHolder>();
        kart.AddComponent<RacerProgress>().Director = director;
        return kart.AddComponent<KartPace>();
    }

    static void Begin()
    {
        Time.captureDeltaTime = .02f;
        race = Object.FindFirstObjectByType<RaceDirector>();
        Object.FindFirstObjectByType<MobileKartInput>().enabled = false;
        race.BeginRace(RaceMode.RaceForFun);
        foreach (var r in race.Racers)
        {
            var id = r.GetComponent<RacerVisualIdentity>();
            Check(r.GetComponent<KartPace>() && r.GetComponent<Rigidbody>().mass == RacerTuning.For(id.RacerId).MassKg,
                "profile applied on kart " + r.RacerIndex);
        }
        var local = ScriptableObject.CreateInstance<TrackSignage>();
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var sign = new TrackSignage.Placement { artwork = cube.GetComponent<MeshFilter>().sharedMesh,
            finish = cube.GetComponent<Renderer>().sharedMaterial, scale = 1f };
        var overhead = sign;
        overhead.offset = Vector3.up * 9f;
        local.signs = new []{sign,overhead};
        var signs = new GameObject("Sign test");
        Check(local.Place(signs.transform,race.Racers[0].GetComponent<KartRespawn>()) == 1 &&
            !signs.GetComponentInChildren<Collider>(), "sign allows overhead art and rejects on-road intrusion");
        Object.Destroy(signs);
        Object.Destroy(cube);
        Object.Destroy(local);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.transform.position = new Vector3(0,99.5f,50);
        floor.transform.localScale = new Vector3(200,1,300);
        var lane = new GameObject("Test race").AddComponent<RaceDirector>();
        lane.enabled = false;
        leader = Make(0,8,lane);
        chase = Make(0,0,lane);
        starter = Make(20,0,lane);
        lane.Racers = new[]{leader.GetComponent<RacerProgress>(),chase.GetComponent<RacerProgress>(),starter.GetComponent<RacerProgress>()};
        typeof(RaceDirector).GetProperty("State").SetValue(lane,RaceState.Countdown);
        var remaining = typeof(RaceDirector).GetProperty("CountdownRemaining");
        remaining.SetValue(lane,1f);
        chase.TapBoost();
        Check(!chase.Armed,"early launch rejected");
        remaining.SetValue(lane,.3f);
        starter.TapBoost();
        Check(starter.Armed,"fresh tap on gold arms launch");
        typeof(RaceDirector).GetProperty("State").SetValue(lane,RaceState.Racing);
        foreach (var r in lane.Racers) r.GetComponent<KartMotor>().SetCommand(0,1,0,false);
        damaged = Make(45,0,lane).GetComponent<ItemHolder>();
        collector = Make(45,-15,lane).GetComponent<ItemHolder>();
        damaged.CollectPineapples(2);
        damaged.TryApplyHit(.2f);
        Check(damaged.Pineapples == 0 && Object.FindObjectsByType<ScatteredPineapple>(FindObjectsSortMode.None).Length == 2,
            "only actual loss is scattered");
        var shot = Make(65,0,lane).GetComponent<ItemHolder>();
        var victim = Make(65,20,lane);
        shot.TryCollect(HeldItemKind.Coconut);
        shot.UseHeldItem();
        Check(ProjectileThreat.TryFind(victim.GetComponent<ItemHolder>(),victim.GetComponent<Rigidbody>(),out var threat) &&
              threat.Kind == HeldItemKind.Coconut && threat.Direction.z < 0f, "incoming rear bearing");
        Check(!ProjectileThreat.TryFind(shot,shot.GetComponent<Rigidbody>(),out _),"no launcher's false alarm");
        victim.GetComponent<ItemHolder>().TryCollect(HeldItemKind.Shield);
        victim.GetComponent<ItemHolder>().UseHeldItem();
        Check(!ProjectileThreat.TryFind(victim.GetComponent<ItemHolder>(),victim.GetComponent<Rigidbody>(),out _),"safe shield hides warning");
        Physics.SyncTransforms();
    }

    static void Step()
    {
        if (!EditorApplication.isPlaying || previous == Time.frameCount) return;
        previous = Time.frameCount;
        try
        {
            frame++;
            if (frame == 10) Begin();
            if (frame == 16)
            {
                var batch = Object.FindFirstObjectByType<KartSurfaceEffects>();
                Check(batch && batch.GetComponent<MeshFilter>().sharedMesh.vertexCount > 0,
                    "wheel contact mesh populated");
                var vista = Object.FindFirstObjectByType<CourseVistas>();
                Check(vista && vista.transform.Find("Sunwheel"), "coast rides installed");
                int engines = 0;
                foreach (var source in Object.FindFirstObjectByType<RaceAudio>().GetComponents<AudioSource>())
                    if (source.clip && source.clip.name.StartsWith("Kart engine ")) engines++;
                Check(engines == race.Racers.Length, "engine bank bound to roster");
                Camera.main.GetComponent<FollowKartCamera>().LookBehind = true;
            }
            if (frame == 17 || frame == 18)
            {
                var rig = Camera.main.GetComponent<FollowKartCamera>();
                float facing = Vector3.Dot(rig.Target.forward,rig.transform.forward);
                Check(frame == 17 ? facing < -.9f : facing > .9f, "instant camera cut " + frame);
                rig.LookBehind = false;
            }
            if (frame == 40)
            {
                Check(starter.Launching && starter.GetComponent<KartMotor>().SpeedMetersPerSecond >
                    leader.GetComponent<KartMotor>().SpeedMetersPerSecond + 3f,"launch accelerates from rest");
                var drop = Object.FindFirstObjectByType<ScatteredPineapple>();
                Check(drop && drop.CanCollect(collector) && !drop.CanCollect(damaged),"only a rival can recover fruit");
                collector.GetComponent<Rigidbody>().position = drop.transform.position;
            }
            if (frame == 50)
                Check(collector.Pineapples == 1,"one fruit collected once");
            if (frame == 82)
            {
                Check(chase.DraftBurst && !leader.DraftBurst,"close aligned follower earns draft boost");
                Check(!starter.Launching && starter.GetComponent<KartMotor>().LaunchAcceleration == 1f,"launch expires");
                chase.GetComponent<KartMotor>().DisableTurbo(1f);
                Check(!chase.DraftBurst,"flash cancels draft");
            }
            if (frame == 119) Time.captureDeltaTime = .08f;
            if (frame == 219)
            {
                bool expired = true;
                foreach (var fruitDrop in Object.FindObjectsByType<ScatteredPineapple>(FindObjectsSortMode.None))
                    if (fruitDrop.transform.position.y >= 90f) expired = false;
                Check(expired,"unclaimed fruit expires");
            }
            if (frame > 120 && race.RaceActive)
            {
                foreach (var r in race.Racers)
                {
                    if (r.IsPlayer) continue;
                    var m = r.GetComponent<KartMotor>();
                    if (m.Pace.Launching) armed |= 1 << r.RacerIndex;
                    if (m.Pace.DraftBurst) drafts |= 1 << r.RacerIndex;
                    if (m.IsSliding) drifts |= 1 << r.RacerIndex;
                    if (r.GetComponent<ItemHolder>().Pineapples > 0) fruit |= 1 << r.RacerIndex;
                    if (r.NextCheckpoint != 1 || r.LapsCompleted > 0) moves |= 1 << r.RacerIndex;
                }
                if (race.ElapsedRaceSeconds > 45f)
                {
                    Debug.Log($"AI masks launch={armed} drift={drifts} draft={drafts} fruit={fruit} progress={moves}");
                    Check(armed != 0 && moves == 254,"all rivals advance and some launch");
                    Check(drifts != 0 && fruit != 0,"AI drift and pickup observed");
                    End(failed ? 1 : 0);
                }
            }
            if (frame > 1200) throw new System.TimeoutException();
        }
        catch(System.Exception e) {Debug.LogException(e); End(1);}
    }

    static void End(int code)
    {
        SessionState.SetBool("RacePaceQA",false);
        EditorApplication.update -= Step;
        Time.captureDeltaTime = 0f;
        EditorApplication.Exit(code);
    }
}
