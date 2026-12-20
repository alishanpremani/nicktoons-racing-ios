using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

public static class TurboReview
{
    public static void Verify()
    {
        PlayableRaceBootstrap.CreateDamPrix();
        TrackArtPreviewExport.ExportGarage();
        for(int i=0;i<13;i++)
            foreach(string suffix in new[]{"_cheer","_hurt"})
                if (!Resources.Load<AudioClip>("Reactions/"+i+suffix)) throw new Exception("Missing audio "+i+suffix);
        foreach (string scene in CupProgression.Scenes)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/"+scene+".unity");
            var pads=UnityEngine.Object.FindObjectsByType<TrackBoostPad>(FindObjectsSortMode.None);
            var pickups=UnityEngine.Object.FindObjectsByType<BoostToken>(FindObjectsSortMode.None);
            if (pads.Length!=5 || pickups.Length==0) throw new Exception(scene);
            foreach(var p in pads) if(p.GetComponentInChildren<Renderer>().sharedMaterial.shader.name!="Kart/Solar Pad") throw new Exception("Pad shader");
            foreach(var p in pickups) if(!p.transform.Find("Token Art").GetComponentInChildren<MeshRenderer>()) throw new Exception("Token");
            Debug.Log("Verified "+scene+" "+pickups.Length+" tokens");
        }
        foreach(string path in new[]{"Assets/Game/Art/SolarPad.shader","Assets/Game/Resources/TurboWake.shader"})
            if(ShaderUtil.ShaderHasError(AssetDatabase.LoadAssetAtPath<Shader>(path))) throw new Exception(path);
        var cam=Camera.main;
        var pad=GameObject.Find("Strong Boost Arrow").transform;
        var kart=GameObject.Find("Player Kart").transform;
        kart.SetPositionAndRotation(pad.position-pad.forward*4+Vector3.up*.28f,pad.rotation);
        var wake=new TurboWake(kart);
        wake.Animate(true,1f,.25f,1.3f);
        cam.transform.position=kart.position+Vector3.up*3.2f-kart.forward*7.7f;
        cam.transform.LookAt(kart.position+kart.forward*1.7f);
        var target=new RenderTexture(1280,720,24);
        cam.targetTexture=target;
        cam.Render();
        RenderTexture.active=target;
        var pix=new Texture2D(1280,720,TextureFormat.RGB24,false);
        pix.ReadPixels(new Rect(0,0,1280,720),0,0);
        pix.Apply();
        File.WriteAllBytes("../Docs/Previews/TurboRun.png",pix.EncodeToPNG());
        RenderTexture.active=null;
        cam.targetTexture=null;
        AssetDatabase.SaveAssets();
    }
}
