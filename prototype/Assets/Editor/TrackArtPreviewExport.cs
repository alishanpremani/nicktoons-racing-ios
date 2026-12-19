using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Renders chase-view stills of source-built scenery for art review.</summary>
public static class TrackArtPreviewExport
{
    public static void ExportGarage()
    {
        var folder=Path.GetFullPath("../Docs/Previews/Tracks");
        var shots=new[]{new[]{5,39,57},new[]{56},new[]{5,28,52,61},new[]{12,27,40,55}};
        for(int id=0;id<4;id++)
        {
            switch(id)
            {
                case 0: PlayableRaceBootstrap.CreatePlayableRace();break;
                case 1: EditorSceneManager.OpenScene("Assets/Scenes/DamPrix.unity");break;
                case 2: PlayableRaceBootstrap.CreateRancidRaceway();break;
                case 3: PlayableRaceBootstrap.CreateBikiniBottomBlowout();break;
            }
            var camera=Camera.main;
            var target=new RenderTexture(1024,576,24,RenderTextureFormat.ARGB32){antiAliasing=2};
            var pixels=new Texture2D(1024,576,TextureFormat.RGB24,false);
            camera.targetTexture=target;
            foreach(int shot in shots[id])
            {
                string file=Path.Combine(folder,CupProgression.Scenes[id]+shot+".png");
                Capture(camera,target,pixels,shot,file);
                if(shot==shots[id][0])
                {
                    camera.transform.position+=Vector3.up*1.1f;
                    camera.transform.rotation=Quaternion.Euler(4,camera.transform.eulerAngles.y,0);
                    camera.Render();
                    RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,1024,576),0,0);
                    pixels.Apply();
                    File.WriteAllBytes("Assets/Game/Resources/Garage/Track"+id+".png",pixels.EncodeToPNG());
                }
            }
            camera.targetTexture=null;
            RenderTexture.active=null;
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(pixels);
        }
        AssetDatabase.Refresh();
        Debug.Log("Garage previews ready");
    }

    public static void ExportBikiniFresh() => Export(false);
    public static void ExportDamFresh() => Export(true);

    private static void Export(bool dam)
    {
        if (dam) PlayableRaceBootstrap.CreateDamPrix();
        else
        {
        PlayableRaceBootstrap.CreateBikiniBottomBlowout();
        EditorSceneManager.OpenScene("Assets/Scenes/BikiniBottomBlowout.unity");
        }
        string output = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName,
            "Docs/Previews/Tracks");
        Directory.CreateDirectory(output);
        Camera camera = Camera.main;
        if (camera == null) throw new System.InvalidOperationException("Track preview camera missing.");
        RenderTexture target = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
        Texture2D pixels = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        RenderTexture previousTarget = camera.targetTexture;
        try
        {
            camera.targetTexture = target;
            if (dam)
            {
                foreach(int index in new[]{4,14,21,25,30,40,56,62})
                    Capture(camera,target,pixels,index,Path.Combine(output,"Dam"+index+".png"));
                // Swap only the review copy after the playable scene was saved.
                for(int lane=0;lane<4;lane++)
                {
                    var art=GameObject.Find("Gift Row 00 Lane "+lane).transform.Find("Gift Art");
                    Object.DestroyImmediate(art.GetChild(0).gameObject);
                    PlayableRaceBootstrap.InstallPackage(art,(PlayableRaceBootstrap.PackageStyle)Mathf.Min(2,lane));
                }
                Capture(camera,target,pixels,4,Path.Combine(output,"DamChoices.png"));
                AssetDatabase.SaveAssets();
                return;
            }
            Capture(camera, target, pixels, 27, Path.Combine(output, "BikiniCave.png"));
            for (int waypoint = 52; waypoint <= 58; waypoint += 2)
                Capture(camera, target, pixels, waypoint,
                    Path.Combine(output, "BikiniTown" + waypoint + ".png"));
        }
        finally
        {
            camera.targetTexture = previousTarget;
            RenderTexture.active = null;
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(pixels);
        }
        Debug.Log("Bikini track art previews exported to " + output);
    }

    private static void Capture(Camera camera, RenderTexture target, Texture2D pixels,
        int waypointIndex, string path)
    {
        GameObject marker = GameObject.Find("Waypoint " + waypointIndex.ToString("00"));
        if (marker == null) throw new System.InvalidOperationException("Track waypoint missing.");
        Transform waypoint = marker.transform;
        GameObject player = GameObject.Find("Player Kart");
        if (player == null) throw new System.InvalidOperationException("Preview kart missing.");
        player.transform.position = waypoint.position + Vector3.up * 0.28f;
        player.transform.rotation = waypoint.rotation;
        FollowKartCamera follow = camera.GetComponent<FollowKartCamera>();
        float distance = follow != null ? follow.FollowDistance : 5.5f;
        float height = follow != null ? follow.Height : 3.3f;
        var heading=Vector3.ProjectOnPlane(waypoint.forward, Vector3.up).normalized;
        camera.transform.position = player.transform.position - heading * distance +
            Vector3.up * height;
        camera.transform.rotation = Quaternion.LookRotation(
            heading * 12f + Vector3.down * (height - (path.Contains("BikiniTown") || path.Contains("BikiniCave") ? 1.3f : .12f)), Vector3.up);
        float lift = FollowKartCamera.RoadClearance(GameObject.Find("Raceway Road").GetComponent<MeshCollider>(),
            player.transform.position, camera.transform.position);
        camera.transform.position += Vector3.up * lift;
        camera.transform.rotation *= Quaternion.Euler(Mathf.Atan2(lift,distance)*Mathf.Rad2Deg,0,0);
        camera.Render();
        if (Path.GetFileName(path)=="Dam56.png") DamReview.Write(camera);
        RenderTexture.active = target;
        pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        pixels.Apply();
        File.WriteAllBytes(path, pixels.EncodeToPNG());
    }
}
