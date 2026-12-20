using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Launch in batch mode without -quit. Exit status reports success/failure.
public static class FlipCheck
{
    private static int frames, lastFrame, impactCount;
    private static float start, pausedAt;
    private static Quaternion heading;
    private static ItemHolder target, shield, contact;
    private static RacePauseMenu pause;
    private static KartMotor motor;

    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/PlayableRace.unity");
        SessionState.SetBool("FlipQA", true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Init()
    {
        if (SessionState.GetBool("FlipQA", false)) EditorApplication.update += Step;
    }

    private static void Require(bool pass, string message)
    {
        if (!pass) throw new System.Exception(message);
        Debug.Log("PASS " + message);
    }

    private static void Begin()
    {
        int arcs = 0;
        float lastHeight = 0f;
        for (int i=0; i<=Mathf.RoundToInt(KartMotor.FlipDuration*100f); i++)
        {
            KartMotor.FlipPose(i/100f, out float height, out float pitch);
            if (height > 0f && lastHeight == 0f) arcs++;
            lastHeight = height;
        }
        Require(arcs == 3 && lastHeight == 0f, "one launch and two rebounds");
        Time.captureDeltaTime = .02f;
        var director = Object.FindFirstObjectByType<RaceDirector>();
        director.BeginRace(RaceMode.RaceForFun);
        typeof(RaceDirector).GetProperty("State").SetValue(director, RaceState.Racing);
        pause = Object.FindFirstObjectByType<RacePauseMenu>();
        shield = GameObject.Find("Player Kart").GetComponent<ItemHolder>();
        contact = GameObject.Find("AI Kart 1").GetComponent<ItemHolder>();
        target = GameObject.Find("AI Kart 2").GetComponent<ItemHolder>();
        foreach (var ai in Object.FindObjectsByType<AIDriver>(FindObjectsSortMode.None)) ai.enabled = false;
        shield.GetComponent<MobileKartInput>().enabled = false;
        motor = target.GetComponent<KartMotor>();
        target.GetComponent<KartRaceEffects>().FlipImpact += (source,index) =>
        {
            if (index != impactCount) impactCount = -100;
            else impactCount++;
        };
        heading = target.GetComponent<Rigidbody>().rotation;
        start = Time.time;
        Require(target.TryApplyFlip() && motor.IsFlipping, "direct flip");
        motor.SetCommand(1f, 1f, 0f, true);
        Require(shield.TryCollect(HeldItemKind.Shield), "collect shield");
        shield.UseHeldItem();
        Require(shield.ShieldRemaining > 0 && !shield.TryApplyFlip(), "shield immunity");
        var a = shield.GetComponent<Rigidbody>();
        var b = contact.GetComponent<Rigidbody>();
        a.position += a.rotation * Vector3.forward * 11f;
        b.rotation = a.rotation;
        b.position = a.position + a.rotation * Vector3.right * 1.37f;
        a.linearVelocity = a.rotation * Vector3.right * 3f;
        b.WakeUp();
        a.WakeUp();
        Physics.SyncTransforms();
        for(int i=3;i<5;i++)
        {
            var victim=GameObject.Find("AI Kart "+i).transform;
            var shot=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.transform.position=victim.position-victim.forward*1.42f;
            shot.transform.rotation=victim.rotation;
            var body=shot.AddComponent<Rigidbody>();
            body.useGravity=false;
            body.linearVelocity=victim.forward*5f;
            if (i==3)
            {
                var nut=shot.AddComponent<CoconutProjectile>();
                nut.Owner=shield;
                nut.Speed=5f;
            }
            else
            {
                var jelly=shot.AddComponent<JellyfishProjectile>();
                jelly.Owner=shield;
                jelly.Speed=5f;
            }
        }
    }

    private static void Step()
    {
        if (!EditorApplication.isPlaying || lastFrame==Time.frameCount) return;
        lastFrame=Time.frameCount;
        if (++frames<20) return;
        try
        {
            if (frames == 20) { Begin(); return; }
            if (frames%40==0) Debug.Log("Flip time "+frames+" "+Time.time+" scale "+Time.timeScale);
            if (frames > 400) throw new System.TimeoutException("Flip recovery");
            if (frames==52) Snapshot();
            if (frames == 35)
            {
                Require(contact.GetComponent<KartMotor>().IsFlipping && !shield.GetComponent<KartMotor>().IsFlipping,
                    "shield collision affects only opponent");
                for(int i=3;i<5;i++)
                    Require(GameObject.Find("AI Kart "+i).GetComponent<KartMotor>().IsFlipping,
                        i==3?"coconut collision":"jellyfish collision");
                Require(!target.TryApplyFlip(), "repeat hit cannot restart flip");
                pause.Pause();
                pausedAt = Time.time;
            }
            if (frames == 50)
            {
                Require(motor.IsFlipping && Mathf.Abs(Time.time-pausedAt) < .001f, "paused reaction");
                motor.SetCommand(0f, 0f, 0f, false);
                pause.Resume();
            }
            float age = Time.time - start;
            if (age < KartMotor.FlipDuration - .03f && !motor.IsFlipping) throw new System.Exception("Flip ended early at " + age);
            if (age < KartMotor.FlipDuration + .04f) return;
            Require(impactCount == 3, "three flip sound cues in landing order");
            Require(!motor.IsFlipping && !motor.IsStunned, "control restored after " + KartMotor.FlipDuration + "s");
            Require(Quaternion.Angle(heading, motor.GetComponent<Rigidbody>().rotation) < 1f, "heading preserved");
            Finish(0);
        }
        catch (System.Exception ex) { Debug.LogException(ex); Finish(1); }
    }

    private static void Snapshot()
    {
        var cam=Camera.main;
        var kart=shield.transform;
        var pos=cam.transform.position;
        var rot=cam.transform.rotation;
        cam.transform.position=kart.position-kart.forward*6f-kart.right*2.8f+Vector3.up*2f;
        cam.transform.LookAt(kart.position+kart.right*.94f+Vector3.up*1.3f);
        var prev=cam.targetTexture;
        var active=RenderTexture.active;
        var rt=RenderTexture.GetTemporary(1280,720,24);
        cam.targetTexture=rt;
        cam.Render();
        RenderTexture.active=rt;
        var pix=new Texture2D(1280,720,TextureFormat.RGB24,false);
        pix.ReadPixels(new Rect(0,0,1280,720),0,0);
        pix.Apply();
        System.IO.File.WriteAllBytes("../Docs/Previews/ShieldFlip.png",pix.EncodeToPNG());
        RenderTexture.active=active;
        cam.targetTexture=prev;
        cam.transform.SetPositionAndRotation(pos,rot);
        RenderTexture.ReleaseTemporary(rt);
        Object.Destroy(pix);
    }

    private static void Finish(int code)
    {
        EditorApplication.update -= Step;
        SessionState.SetBool("FlipQA", false);
        Time.captureDeltaTime = 0;
        Time.timeScale = 1;
        EditorApplication.Exit(code);
    }
}
