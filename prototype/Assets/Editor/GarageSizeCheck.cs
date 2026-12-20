using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GarageSizeCheck
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/PlayableRace.unity");
        SessionState.SetBool("GarageSize",true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    private static void Init()
    {
        if (SessionState.GetBool("GarageSize",false)) EditorApplication.update += Check;
    }

    private static void Check()
    {
        if(!EditorApplication.isPlaying || Time.frameCount<6) return;
        EditorApplication.update-=Check;
        SessionState.SetBool("GarageSize",false);
        try
        {
            var menu=Object.FindFirstObjectByType<RacerSelection>();
            var camera=GameObject.Find("Racer Preview Camera").GetComponent<Camera>();
            var stage=GameObject.Find("Racer Preview Stage").transform;
            var select=typeof(RacerSelection).GetMethod("Select",BindingFlags.Instance|BindingFlags.NonPublic);
            float size=camera.orthographicSize;
            float margin=1f;
            for (int i=0;i<RacerVisualIdentity.Names.Length;i++)
            {
                for (int j=0;j<8;j++)
                {
                    stage.localRotation=Quaternion.Euler(0,j*45,0);
                    select.Invoke(menu,new object[]{i,false});
                    if (menu.SelectedId!=i || camera.orthographicSize!=size)
                        throw new System.Exception("Zoom shifted on racer "+i);
                    foreach(var mesh in stage.GetComponentsInChildren<MeshFilter>())
                    {
                        if(!mesh.GetComponent<Renderer>().enabled) continue;
                        var b=mesh.sharedMesh.bounds;
                        for (int k=0;k<8;k++)
                        {
                            var sign=new Vector3((k&1)==0?-1:1,(k&2)==0?-1:1,(k&4)==0?-1:1);
                            var point=mesh.transform.TransformPoint(b.center+Vector3.Scale(b.extents,sign));
                            var v=camera.WorldToViewportPoint(point);
                            margin=Mathf.Min(margin,Mathf.Min(Mathf.Min(v.x,1-v.x),Mathf.Min(v.y,1-v.y)));
                        }
                    }
                }
            }
            Debug.Log("Garage checked at size "+size+" with minimum margin "+margin);
            if(margin<0) throw new System.Exception("Preview clipping");
            EditorApplication.Exit(0);
        }
        catch(System.Exception ex){ Debug.LogException(ex); EditorApplication.Exit(1); }
    }
}
