using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Exports review stills of the generated racer art without changing the playable scene.</summary>
public static class RacerArtPreviewExport
{
    private const int PreviewLayer = 31;

    public static void Export()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/PlayableRace.unity");
        ExportInternal(false);
    }

    /// <summary>Renders current source art without rebuilding a race scene or iOS app.</summary>
    public static void ExportFresh()
    {
        Directory.CreateDirectory("Assets/Game/Generated");
        AssetDatabase.Refresh();
        ExportInternal(true);
    }

    private static void ExportInternal(bool fresh)
    {
        string output = Path.Combine(
            Directory.GetParent(Application.dataPath).Parent.FullName,
            "Docs/Previews/Racers");
        Directory.CreateDirectory(output);

        GameObject stage = new GameObject("Temporary Racer Art Preview");
        stage.transform.position = new Vector3(0f, -10000f, 0f);
        GameObject cameraObject = new GameObject("Temporary Racer Art Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.12f, 0.21f, 0.32f, 1f);
        camera.cullingMask = 1 << PreviewLayer;
        camera.fieldOfView = 40f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 20f;
        camera.enabled = false;
        RenderTexture target = new RenderTexture(768, 768, 24, RenderTextureFormat.ARGB32);
        Texture2D pixels = new Texture2D(768, 768, TextureFormat.RGB24, false);
        camera.targetTexture = target;
        Material paint = null;
        Material rubber = null;
        Material seat = null;
        GameObject lamp = null;

        try
        {
            if (fresh)
            {
                paint = new Material(Shader.Find("Standard"));
                rubber = new Material(Shader.Find("Standard"));
                rubber.color = new Color(0.07f, 0.08f, 0.1f);
                seat = new Material(Shader.Find("Standard"));
                seat.color = new Color(0.18f, 0.21f, 0.27f);
                lamp = new GameObject("Temporary Racer Preview Light");
                Light light = lamp.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.1f;
                lamp.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                Texture2D front = new Texture2D(1536,1536,TextureFormat.RGB24,false);
                Texture2D rear = new Texture2D(1536,1536,TextureFormat.RGB24,false);
                void Tile(Texture2D sheet,int index)
                {
                    var tile = RenderTexture.GetTemporary(384,384,0);
                    Graphics.Blit(target,tile);
                    RenderTexture.active=tile;
                    sheet.ReadPixels(new Rect(0,0,384,384),384*(index%4),384*(3-index/4));
                    RenderTexture.active=null;
                    RenderTexture.ReleaseTemporary(tile);
                }
                for (int i = 0; i < RacerVisualIdentity.Names.Length; i++)
                {
                    GameObject donor = new GameObject("Fresh Preview Donor");
                    donor.transform.SetParent(stage.transform, false);
                    RacerVisualIdentity racer = RacerVisualFactory.Build(
                        donor.transform, i, paint, rubber, seat);
                    SetLayer(racer.VisualRoot);
                    CaptureRacer(camera, target, pixels, stage.transform.position,
                        output, racer);
                    Tile(rear,i);
                    camera.transform.position=stage.transform.position+new Vector3(2.2f,1.55f,3.6f);
                    camera.transform.LookAt(stage.transform.position+Vector3.up*.48f);
                    camera.Render();
                    Tile(front,i);
                    var animator=donor.GetComponent<KartVisualAnimator>();
                    for(int turn=-1;turn<=1;turn++)
                    {
                        animator.PreviewSteering(racer.VisualRoot,turn);
                        if(i!=0) continue;
                        foreach(bool back in new[]{false,true})
                        {
                            camera.transform.position=stage.transform.position+
                                (back?new Vector3(1.25f,1.56f,-.34f):new Vector3(0,.92f,1.82f));
                            camera.transform.LookAt(stage.transform.position+new Vector3(0,.435f,.13f));
                            camera.Render();
                            Tile(back?rear:front,14+turn);
                        }
                    }
                    Object.DestroyImmediate(donor);
                }
                File.WriteAllBytes(Path.Combine(output,"RosterFront.png"),front.EncodeToPNG());
                File.WriteAllBytes(Path.Combine(output,"RosterRear.png"),rear.EncodeToPNG());
                Object.DestroyImmediate(front);
                Object.DestroyImmediate(rear);
                AssetDatabase.SaveAssets();
            }
            else
            {
                RacerVisualIdentity[] racers = Object.FindObjectsByType<RacerVisualIdentity>(
                    FindObjectsInactive.Include, FindObjectsSortMode.None);
                foreach (RacerVisualIdentity racer in racers)
                {
                    if (racer.VisualRoot == null || racer.RacerId < 0 ||
                        racer.RacerId >= RacerVisualIdentity.Names.Length) continue;
                    GameObject model = Object.Instantiate(racer.VisualRoot.gameObject,
                        stage.transform);
                    model.transform.localPosition = Vector3.zero;
                    model.transform.localRotation = Quaternion.identity;
                    SetLayer(model.transform);
                    CaptureRacer(camera, target, pixels, stage.transform.position,
                        output, racer);
                    Object.DestroyImmediate(model);
                }
            }
        }
        finally
        {
            camera.targetTexture = null;
            RenderTexture.active = null;
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(pixels);
            Object.DestroyImmediate(cameraObject);
            Object.DestroyImmediate(stage);
            if (lamp != null) Object.DestroyImmediate(lamp);
            if (paint != null) Object.DestroyImmediate(paint);
            if (rubber != null) Object.DestroyImmediate(rubber);
            if (seat != null) Object.DestroyImmediate(seat);
        }
        Debug.Log("Racer art previews exported to " + output);
    }

    private static void CaptureRacer(Camera camera, RenderTexture target,
        Texture2D pixels, Vector3 stagePosition, string output,
        RacerVisualIdentity racer)
    {
        string safeName = RacerVisualIdentity.Names[racer.RacerId].Replace(' ', '_');
        Capture(camera, target, pixels, stagePosition,
            new Vector3(2.2f, 1.55f, 3.6f),
            Path.Combine(output, safeName + "_front.png"));
        Capture(camera, target, pixels, stagePosition,
            new Vector3(-2.2f, 1.55f, -3.6f),
            Path.Combine(output, safeName + "_rear.png"));
    }

    private static void Capture(Camera camera, RenderTexture target, Texture2D pixels,
        Vector3 stagePosition, Vector3 offset, string path)
    {
        camera.transform.position = stagePosition + offset;
        camera.transform.LookAt(stagePosition + new Vector3(0f, 0.48f, 0f));
        camera.Render();
        RenderTexture.active = target;
        pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        pixels.Apply();
        File.WriteAllBytes(path, pixels.EncodeToPNG());
    }

    private static void SetLayer(Transform root)
    {
        root.gameObject.layer = PreviewLayer;
        for (int i = 0; i < root.childCount; i++)
            SetLayer(root.GetChild(i));
    }
}
