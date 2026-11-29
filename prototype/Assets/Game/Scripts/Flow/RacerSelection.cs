using UnityEngine;

/// <summary>Swaps only art; all six karts keep the same physics and race roles.</summary>
public sealed class RacerSelection : MonoBehaviour
{
    public RaceDirector Director;
    public RacerVisualIdentity[] Karts;

    private const string SaveKey = "nicktoons_private.selected_racer";
    private const int PreviewLayer = 31;
    private RenderTexture previewTexture;
    private Camera previewCamera;
    private Transform previewStage;
    private GameObject previewKart;
    public int SelectedId { get; private set; }
    public Texture PreviewTexture => previewTexture;
    public string SelectedName => RacerVisualIdentity.Names[
        Mathf.Clamp(SelectedId, 0, RacerVisualIdentity.Names.Length - 1)];

    private void Start()
    {
        if (Director == null) Director = FindFirstObjectByType<RaceDirector>();
        if (Karts == null || Karts.Length == 0)
        {
            if (Director == null || Director.Racers == null) return;
            Karts = new RacerVisualIdentity[Director.Racers.Length];
            for (int i = 0; i < Karts.Length; i++)
                Karts[i] = Director.Racers[i] == null ? null :
                    Director.Racers[i].GetComponent<RacerVisualIdentity>();
        }
        CreatePreviewStage();
        Select(PlayerPrefs.GetInt(SaveKey, 0), false);
    }

    private void Update()
    {
        if (previewCamera != null)
            previewCamera.enabled = Director != null && Director.State == RaceState.Menu;
        if (previewStage != null && previewCamera != null && previewCamera.enabled)
            previewStage.Rotate(0f, 18f * Time.deltaTime, 0f, Space.Self);
    }

    private void OnDestroy()
    {
        if (previewCamera != null) previewCamera.targetTexture = null;
        if (previewStage != null) Destroy(previewStage.gameObject);
        if (previewCamera != null) Destroy(previewCamera.gameObject);
        if (previewTexture != null)
        {
            previewTexture.Release();
            Destroy(previewTexture);
        }
    }

    public void Cycle(int direction)
    {
        if (Director == null || Director.State != RaceState.Menu) return;
        int count = Mathf.Min(RacerVisualIdentity.Names.Length,
            Karts == null ? 0 : Karts.Length);
        if (count <= 0) return;
        Select((SelectedId + direction + count) % count, true);
    }

    private void Select(int id, bool save)
    {
        if (Karts == null || Karts.Length == 0 || Karts[0] == null) return;
        id = Mathf.Clamp(id, 0,
            Mathf.Min(Karts.Length, RacerVisualIdentity.Names.Length) - 1);
        RacerVisualIdentity player = Karts[0];
        if (player.RacerId != id)
        {
            RacerVisualIdentity other = null;
            foreach (RacerVisualIdentity kart in Karts)
            {
                if (kart != null && kart.RacerId == id)
                {
                    other = kart;
                    break;
                }
            }
            if (other == null || other.VisualRoot == null || player.VisualRoot == null) return;
            Transform playerVisual = player.VisualRoot;
            Transform otherVisual = other.VisualRoot;
            playerVisual.SetParent(other.transform, false);
            otherVisual.SetParent(player.transform, false);
            player.VisualRoot = otherVisual;
            other.VisualRoot = playerVisual;
            int oldId = player.RacerId;
            player.RacerId = other.RacerId;
            other.RacerId = oldId;
        }
        SelectedId = id;
        RebuildPreview();
        if (save)
        {
            PlayerPrefs.SetInt(SaveKey, id);
            PlayerPrefs.Save();
        }
    }

    private void CreatePreviewStage()
    {
        previewTexture = new RenderTexture(1024, 1024, 16, RenderTextureFormat.ARGB32)
        {
            name = "Racer Selection Preview",
            antiAliasing = 2
        };
        previewTexture.Create();
        previewStage = new GameObject("Racer Preview Stage").transform;
        previewStage.position = new Vector3(0f, -10000f, 0f);
        GameObject cameraObject = new GameObject("Racer Preview Camera");
        previewCamera = cameraObject.AddComponent<Camera>();
        previewCamera.clearFlags = CameraClearFlags.SolidColor;
        previewCamera.backgroundColor = new Color(0.11f, 0.22f, 0.34f, 1f);
        previewCamera.cullingMask = 1 << PreviewLayer;
        previewCamera.orthographic = true;
        previewCamera.orthographicSize = 1.5f;
        previewCamera.nearClipPlane = 0.1f;
        previewCamera.farClipPlane = 20f;
        previewCamera.targetTexture = previewTexture;
        cameraObject.transform.position = previewStage.position + new Vector3(0f, 0.7f, 5f);
        cameraObject.transform.LookAt(previewStage.position + Vector3.up * 0.35f);
        // The preview uses the scene's directional light. No extra light or
        // physics is created for the display model.
    }

    private void RebuildPreview()
    {
        if (previewStage == null || Karts == null || Karts.Length == 0 ||
            Karts[0] == null || Karts[0].VisualRoot == null) return;
        if (previewKart != null)
        {
            previewKart.SetActive(false);
            Destroy(previewKart);
        }
        previewKart = Instantiate(Karts[0].VisualRoot.gameObject, previewStage);
        previewKart.name = "Preview " + SelectedName;
        previewKart.transform.localPosition = Vector3.zero;
        previewKart.transform.localRotation = Quaternion.identity;
        SetLayerRecursively(previewKart.transform, PreviewLayer);
        FramePreview();
    }

    private void FramePreview()
    {
        if (previewKart == null || previewCamera == null) return;
        Renderer[] renderers = previewKart.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        float radius = Mathf.Max(bounds.extents.x, bounds.extents.z);
        previewCamera.orthographicSize = Mathf.Max(1.35f,
            Mathf.Max(bounds.extents.y * 1.55f, radius * 1.45f));
        Vector3 target = bounds.center;
        previewCamera.transform.position = target + new Vector3(0f, 0.6f, 5f);
        previewCamera.transform.LookAt(target);
    }

    private static void SetLayerRecursively(Transform root, int layer)
    {
        root.gameObject.layer = layer;
        for (int i = 0; i < root.childCount; i++)
            SetLayerRecursively(root.GetChild(i), layer);
    }
}
