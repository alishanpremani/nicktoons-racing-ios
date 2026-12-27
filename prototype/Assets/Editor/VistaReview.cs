using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Compare the checked-in scene with its new visual layer at identical positions.
// All writes go to Logs. Run from a fresh batch editor, without saving scenes.
public static class VistaReview
{
    public static void Run()
    {
        string folder=Path.GetFullPath("Logs/Vistas");
        Directory.CreateDirectory(folder);
        int[][] frames={new[]{5,39,41,43,46,57},new[]{4,17,24,51},new[]{5,30,45,54},new[]{4,15,35,50}};
        foreach(string shader in new[]{"Vistas/Painted","Vistas/Road","FaceLids"})
        {
            var s=Resources.Load<Shader>(shader);
            if(!s || ShaderUtil.ShaderHasError(s)) throw new System.Exception("Missing or broken "+shader);
        }
        for(int i=0;i<4;i++)
        {
            EditorSceneManager.OpenScene("Assets/Scenes/"+CupProgression.Scenes[i]+".unity");
            var race=Object.FindFirstObjectByType<RaceDirector>();
            var cam=Camera.main;
            var target=new RenderTexture(1024,576,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            var photo=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);

            var route=race.Racers[0].GetComponent<KartRespawn>();
            var driver=race.Racers[0].transform;
            cam.targetTexture=target;
            for(int pass=0;pass<2;pass++)
            {
                if(pass==1)
                {
                    var v=CourseVistas.Install(race);
                    if(!v || v.transform.childCount<5 || v.GetComponentInChildren<Collider>())
                        throw new System.Exception("Scenery or physics invariant failed on "+i);
                    var counts=new System.Collections.Generic.Dictionary<string,int>();
                    foreach(Transform prop in v.transform) counts[prop.name]=1+(counts.TryGetValue(prop.name,out int n)?n:0);
                    Debug.Log("VISTA "+i+" "+string.Join(", ",counts));
                }
                foreach(int j in frames[i])
                {
                    var m=route.Waypoints[j];
                    var f=Vector3.ProjectOnPlane(m.forward,Vector3.up).normalized;
                    driver.SetPositionAndRotation(m.position+Vector3.up*.28f,m.rotation);
                    cam.transform.SetPositionAndRotation(driver.position-f*6.2f+Vector3.up*3.45f,
                        Quaternion.LookRotation(f*12-Vector3.up*2.3f));
                    cam.Render();
                    RenderTexture.active=target;
                    photo.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                    photo.Apply();
                    File.WriteAllBytes(Path.Combine(folder,$"{i}-{j}-{pass}.jpg"),photo.EncodeToJPG(91));
                    RenderTexture.active=null;
                }
            }
            cam.targetTexture=null;
            Object.DestroyImmediate(photo);
            Object.DestroyImmediate(target);
        }
    }
}
