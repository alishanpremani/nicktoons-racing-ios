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
    private static Rigidbody rearJelly, rampArc;
    private static bool banked;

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
        for (int i=0; i<RacerVisualIdentity.Names.Length; i++)
            foreach (string key in new []{"cheer","hurt"})
            {
                var clip = Resources.Load<AudioClip>($"RecordedVoices/{i}_{key}");
                Require(clip && clip.channels == 1 && clip.length > .2f &&
                    clip.length < 3f, $"reaction {i} {key}");
            }
        CheckRearShotAndRamp();
        Require(Object.FindObjectsByType<PineappleCrate>(FindObjectsSortMode.None).Length >= 10, "fruit crates");
        Require(shield.CollectPineapples(10) && target.CollectPineapples(12) &&
            target.Pineapples == 10 && motor.PineapplePower, "fruit caps at ten");
        Require(target.TryApplyFlip() && motor.IsFlipping, "direct flip");
        Require(!motor.PineapplePower && target.Pineapples == 7, "damage costs three fruit");
        motor.SetCommand(1f, 1f, 0f, true);
        Require(shield.TryCollect(HeldItemKind.Shield), "collect shield");
        shield.UseHeldItem();
        Require(shield.ShieldRemaining == 7.5f && shield.ReflectsProjectiles && !shield.TryApplyFlip() && shield.Powered, "shield immunity");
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
            victim.GetComponent<ItemHolder>().CollectPineapples(10);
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

    private static void CheckRearShotAndRamp()
    {
        // Isolate the wall and free-flying kart above the race scene.
        var launcher = new GameObject("QA launcher");
        launcher.transform.position = Vector3.up * 100f;
        launcher.AddComponent<KartMotor>().enabled = false;
        launcher.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        var items = launcher.AddComponent<ItemHolder>();
        Require(items.TryCollect(HeldItemKind.Jellyfish) && items.CanFireBackward, "jellyfish rear eligibility");
        items.FireBackward();
        Require(!items.HasItem && items.LastUsedItemBackward, "rear shot consumed once");
        rearJelly = GameObject.Find("Ricochet Jellyfish").GetComponent<Rigidbody>();
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = launcher.transform.position + Vector3.back * 18f;
        wall.transform.localScale = new Vector3(8f, 8f, 1f);

        var kart = new GameObject("QA ramp arc");
        kart.transform.position = launcher.transform.position + Vector3.right * 12f;
        kart.AddComponent<KartMotor>();
        rampArc = kart.GetComponent<Rigidbody>();
        rampArc.linearVelocity = Vector3.up * 6f;
        Physics.SyncTransforms();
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
                Require(rearJelly.linearVelocity.z < -30f && Mathf.Abs(rearJelly.position.x) < .01f,
                    "jellyfish straight rear travel");
                Require(contact.GetComponent<KartMotor>().IsFlipping && !shield.GetComponent<KartMotor>().IsFlipping,
                    "shield collision affects only opponent");
                var nut = GameObject.Find("AI Kart 3").GetComponent<ItemHolder>();
                var jelly = GameObject.Find("AI Kart 4").GetComponent<ItemHolder>();
                Require(nut.Motor.IsFlipping && nut.Pineapples == 7, "coconut collision");
                Require(jelly.Motor.IsStunned && !jelly.Motor.IsFlipping &&
                    jelly.JellyStingRemaining > 0 && jelly.Pineapples == 7, "grounded jellyfish skid");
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
            if (!banked && age >= .7f)
            {
                Require(rearJelly.linearVelocity.z > 30f, "jellyfish wall ricochet");
                Require(rampArc.position.y < 98.3f, "kart lands from a 1.7m ramp within 0.7s at 6m/s lift");
                banked = true;
            }
            var player = shield.GetComponent<RacerProgress>();
            var race = player.Director;
            if (race.State != RaceState.Results)
            {
                if (age < KartMotor.FlipDuration - .03f && !motor.IsFlipping)
                    throw new System.Exception("Flip ended early at " + age);
                if (age < KartMotor.FlipDuration + .04f) return;
                Require(!GameObject.Find("AI Kart 4").GetComponent<KartMotor>().IsStunned, "sting recovery");
                Require(impactCount == 3, "three flip sound cues in landing order");
                Require(!motor.IsFlipping && !motor.IsStunned, "control restored after " + KartMotor.FlipDuration + "s");
                Require(Quaternion.Angle(heading, motor.GetComponent<Rigidbody>().rotation) < 1f, "heading preserved");

                var elapsed = typeof(RaceDirector).GetProperty("ElapsedRaceSeconds");
                var a = GameObject.Find("AI Kart 5").GetComponent<ItemHolder>();
                var b = GameObject.Find("AI Kart 6").GetComponent<ItemHolder>();
                Require(a.TryCollect(HeldItemKind.CameraFlash) && !b.TryCollect(HeldItemKind.CameraFlash), "only one flash");
                a.UseHeldItem();
                float now = race.ElapsedRaceSeconds;
                elapsed.SetValue(race, now + 11.95f);
                Require(!a.HasItem && !race.CanDrawFlash(), "flash cooldown");
                elapsed.SetValue(race, now + 12.05f);
                Require(b.BeginItemShuffle(HeldItemKind.CameraFlash) && !race.CanDrawFlash(), "flash returns and shuffle reserves it");
                typeof(RacerProgress).GetProperty("Finished").SetValue(player, true);
                race.NotifyFinished(player);
                start = Time.time;
                return;
            }
            if (age < FollowKartCamera.FinishRevealSeconds + .25f) return;
            var lens = Camera.main;
            var screen = lens.WorldToViewportPoint(player.transform.position + Vector3.up * .75f);
            Require(screen.z > 0 && screen.x > .05f && screen.x < .48f && screen.y > .1f && screen.y < .9f &&
                Vector3.Dot(lens.transform.forward,player.transform.forward) < -.4f, "results framing " + screen);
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
