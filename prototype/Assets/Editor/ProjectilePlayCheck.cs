using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Run ProjectilePlayCheck.Run in batch mode without -quit. Single temporary
// scene with separate lanes, no garage or device state.
public static class ProjectilePlayCheck
{
    static int step, last;
    static bool failed;
    static CoconutProjectile intercept, longShot;
    static BubbleProjectile bubble, shieldShot;
    static JellyfishProjectile jelly;
    static ItemHolder rival, leader;

    public static void Run()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        SessionState.SetBool("ProjectileQA",true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Init()
    {
        if(!SessionState.GetBool("ProjectileQA",false)) return;
        Application.logMessageReceived += (text,trace,type) =>
        {
            if(type==LogType.Exception || type==LogType.Error) failed=true;
        };
        EditorApplication.update+=Frame;
    }

    static void Check(bool ok,string label)
    {
        if(!ok) throw new System.Exception(label);
        Debug.Log("PASS "+label);
    }

    static ItemHolder Kart(float x,float z=0)
    {
        var go=new GameObject("Test kart");
        go.transform.position=new Vector3(x,.45f,z);
        go.AddComponent<BoxCollider>().size=new Vector3(1.4f,.9f,2f);
        go.AddComponent<KartMotor>();
        go.AddComponent<BoostReserve>();
        return go.AddComponent<ItemHolder>();
    }

    static Transform Mark(float x,float z)
    {
        var marker=new GameObject("Route").transform;
        marker.position=new Vector3(x,0,z);
        return marker;
    }

    static void Begin()
    {
        Time.captureDeltaTime=.02f;
        var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name="Ground";
        ground.transform.position=new Vector3(0,-.5f,0);
        ground.transform.localScale=new Vector3(1000,1,1000);

        var fan=Kart(-180);
        fan.CollectPineapples(10);
        fan.TryCollect(HeldItemKind.Coconut);
        fan.UseHeldItem();
        var shots=Object.FindObjectsByType<CoconutProjectile>(FindObjectsSortMode.None);
        int mask=0;
        foreach(var n in shots)
        {
            Vector3 heading=n.GetComponent<Rigidbody>().linearVelocity.normalized;
            mask|=heading.x<-.05f?1:heading.x>.05f?2:4;
        }
        Check(shots.Length==3 && mask==7,"powered fan includes center, left and right");
        var rolling=Kart(-80);
        rolling.TryCollect(HeldItemKind.Coconut);
        rolling.UseHeldItem();
        var caster=Kart(0);
        caster.TryCollect(HeldItemKind.Coconut);
        caster.UseHeldItem();
        foreach(var n in Object.FindObjectsByType<CoconutProjectile>(FindObjectsSortMode.None))
        {
            if(n.Owner==caster) intercept=n;
            if(n.Owner==rolling) longShot=n;
        }
        BubbleProjectile.Spawn(Kart(0,22),true);
        shieldShot=Object.FindFirstObjectByType<BubbleProjectile>();
        var launcher=Kart(40);
        BubbleProjectile.Spawn(launcher);
        foreach(var b in Object.FindObjectsByType<BubbleProjectile>(FindObjectsSortMode.None))
            if(b.Owner==launcher) bubble=b;
        Check(!shieldShot.CanCollectPickups && longShot.CanCollectPickups &&
            bubble.CanCollectPickups,"only forward shots can collect");

        // The leader is approaching waypoint 0. The next kart is across
        // it and one lap down. A closer kart directly behind must be skipped.
        leader=Kart(100,-5);
        rival=Kart(100,29);
        var tail=Kart(100,-12);
        var race=new GameObject("Test race").AddComponent<RaceDirector>();
        race.enabled=false;
        race.Racers=new RacerProgress[3];
        race.CheckpointsPerLap=2;
        typeof(RaceDirector).GetProperty("State").SetValue(race,RaceState.Racing);
        var path=new[]{ Mark(100,0),Mark(100,120),Mark(200,120),Mark(200,-80),Mark(100,-80) };
        int index=0;
        foreach(var k in new[]{leader,rival,tail})
        {
            var p=race.Racers[index]=k.gameObject.AddComponent<RacerProgress>();
            p.Director=race;
            p.RacerIndex=index++;
            p.ResetProgress();
            var recovery=k.gameObject.AddComponent<KartRespawn>();
            recovery.Waypoints=path;
            recovery.enabled=false;
        }
        Check(race.GetPlace(race.Racers[0])==1,"shooter in first place");
        var token = new GameObject("Turbo pickup");
        token.transform.position = new Vector3(100, .65f, 6);
        token.AddComponent<BoxCollider>().size = Vector3.one * 2;
        token.AddComponent<BoostToken>();
        var gift = new GameObject("Gift");
        gift.transform.position = new Vector3(100, .65f, 15);
        gift.AddComponent<BoxCollider>().size = Vector3.one * 2;
        gift.AddComponent<ItemBox>().Grant = HeldItemKind.Trashcan;
        JellyfishProjectile.Spawn(leader);
        jelly=Object.FindFirstObjectByType<JellyfishProjectile>();
        Physics.SyncTransforms();
    }

    static void Frame()
    {
        if(!EditorApplication.isPlaying || Time.frameCount==last) return;
        last=Time.frameCount;
        try
        {
            ++step;
            if(step==5) Begin();
            if(step==9)
            {
                Check(jelly && jelly.HomingTarget==rival,"physically next racer across lap seam");
                var wake=jelly.GetComponent<TrailRenderer>();
                Check(wake && wake.sharedMaterial && !ShaderUtil.ShaderHasError(wake.sharedMaterial.shader),
                    "electrical wake and shader");
            }
            if(step==44) Check(!intercept && !shieldShot,"opposing projectiles cancel");
            if(step==67) Check(!jelly && rival.JellyStingRemaining>0,"leader can hit a lapped kart");
            if(step==315)
            {
                Check(leader.GetComponent<BoostReserve>().Current == 1f, "live Jellyfish collects a token");
                Check(leader.HeldItem == HeldItemKind.Trashcan, "collected weapon stays held after shuffle");
                Check(bubble && bubble.transform.position.z>100,"unimpeded bubble survives six seconds");
                Check(longShot && longShot.transform.position.z>100,"unimpeded coconut survives six seconds");
                End(failed ? 1 : 0);
            }
        }
        catch(System.Exception ex) { Debug.LogException(ex); End(1); }
    }

    static void End(int code)
    {
        SessionState.SetBool("ProjectileQA",false);
        EditorApplication.update-=Frame;
        Time.captureDeltaTime=0;
        EditorApplication.Exit(code);
    }
}
