using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.Reflection;

public static class TurboPlayCheck
{
    static int frames;
    static float paused;
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/PlayableRace.unity");
        SessionState.SetBool("TurboQA",true);
        EditorApplication.EnterPlaymode();
    }
    [InitializeOnLoadMethod] static void Init()
    {
        if(SessionState.GetBool("TurboQA",false)) EditorApplication.update+=Step;
    }
    static void Require(bool pass,string label)
    {
        if(!pass) throw new System.Exception(label);
        Debug.Log("PASS "+label);
    }
    static void Step()
    {
        if(!EditorApplication.isPlaying || ++frames < 20) return;
        try
        {
            var menu=Object.FindFirstObjectByType<RaceModeMenu>();
            var holder=GameObject.Find("Player Kart").GetComponent<ItemHolder>();
            var pause=Object.FindFirstObjectByType<RacePauseMenu>();
            if(frames==20)
            {
                var view=menu.Selector.PreviewTexture;
                var audio=Object.FindFirstObjectByType<RaceAudio>();
                for(int i=0;i<4;i++) menu.SendMessage("LoadTrackPreview",i);
                Require(audio && view==menu.Selector.PreviewTexture && menu.Director.State==RaceState.Menu,"continuous track preview");
                menu.SendMessage("LoadTrackPreview",0);
                menu.Director.BeginRace(RaceMode.RaceForFun);
                Require(holder.BeginItemShuffle(HeldItemKind.Coconut),"start shuffle");
                pause.Pause();
                paused=Time.time;
            }
            if(frames==32)
            {
                Require(holder.IsShuffling && pause.IsPaused && Mathf.Abs(Time.time-paused)<.001f,"pause during shuffle");
                pause.Resume();
                holder.RecordWeaponImpact(true,true);
                holder.RecordWeaponImpact(false);
                Require(float.IsNegativeInfinity(holder.LastDirectSuccess),"no global or blocked celebration");
                holder.RecordWeaponImpact(true);
                Require(holder.LastDirectSuccess==Time.time,"direct success");
                var motor=holder.GetComponent<KartMotor>();
                var rb=motor.GetComponent<Rigidbody>();
                var baseline=motor.TopSpeed;
                motor.SetCommand(0,1,0,false);
                var recovery=motor.GetComponent<KartRespawn>();
                var start=rb.position;
                var waypoint=recovery.Waypoints[0];
                var recoverTick=typeof(KartRespawn).GetMethod("FixedUpdate",BindingFlags.Instance|BindingFlags.NonPublic);
                var tick=typeof(KartMotor).GetMethod("FixedUpdate",BindingFlags.Instance|BindingFlags.NonPublic);
                typeof(RaceDirector).GetProperty("State").SetValue(menu.Director,RaceState.Racing);
                rb.position=waypoint.position+waypoint.right*(recovery.RoadHalfWidth+2f);
                recoverTick.Invoke(recovery,null);
                Require(motor.OffTrack,"road edge detection");
                rb.linearVelocity=motor.transform.forward*baseline;
                for(int i=0;i<60;i++) tick.Invoke(motor,null);
                Require(Mathf.Abs(motor.ForwardSpeedMetersPerSecond-baseline+4.4704f)<.01f,"10 mph off-track penalty "+baseline+" -> "+motor.ForwardSpeedMetersPerSecond);
                rb.position=start;
                recoverTick.Invoke(recovery,null);
                Require(!motor.OffTrack,"road re-entry");
                for(int i=0;i<60;i++) tick.Invoke(motor,null);
                Require(Mathf.Abs(motor.ForwardSpeedMetersPerSecond-baseline)<.01f,"speed recovery");
                motor.ItemSpinDegreesPerSecond=510;
                rb.linearVelocity=Vector3.zero;
                tick.Invoke(motor,null);
                float normal=motor.SpeedMetersPerSecond;
                rb.linearVelocity=Vector3.zero;
                motor.SetCommand(0,1,0,true);
                tick.Invoke(motor,null);
                Require(motor.SpeedMetersPerSecond>normal*1.5f,"powered spin acceleration");
                motor.ItemSpinDegreesPerSecond=0;
                motor.ApplyTrackBoost(1.3f,2f);
                typeof(RaceDirector).GetProperty("State").SetValue(menu.Director,RaceState.Racing);
            }
            if(frames<60)return;
            Require(!pause.IsPaused && Time.timeScale==1,"resume");
            Require(GameObject.Find("Twin turbo jets")!=null,"boost mesh");
            SessionState.SetBool("TurboQA",false);
            EditorApplication.Exit(0);
        }
        catch(System.Exception e)
        {
            Debug.LogException(e);
            SessionState.SetBool("TurboQA",false);
            EditorApplication.Exit(1);
        }
    }
}
