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

        try
        {
            RacerVisualIdentity[] racers = Object.FindObjectsByType<RacerVisualIdentity>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (RacerVisualIdentity racer in racers)
            {
                if (racer.VisualRoot == null || racer.RacerId < 0 ||
                    racer.RacerId >= RacerVisualIdentity.Names.Length) continue;
                GameObject model = Object.Instantiate(racer.VisualRoot.gameObject, stage.transform);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                SetLayer(model.transform);
                string safeName = RacerVisualIdentity.Names[racer.RacerId].Replace(' ', '_');
                Capture(camera, target, pixels, stage.transform.position,
                    new Vector3(2.2f, 1.55f, 3.6f),
                    Path.Combine(output, safeName + "_front.png"));
                Capture(camera, target, pixels, stage.transform.position,
                    new Vector3(-2.2f, 1.55f, -3.6f),
                    Path.Combine(output, safeName + "_rear.png"));
                Object.DestroyImmediate(model);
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
        }
        Debug.Log("Racer art previews exported to " + output);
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
