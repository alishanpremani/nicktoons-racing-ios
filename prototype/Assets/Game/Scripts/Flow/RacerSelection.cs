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
    private Rect previewInteractionRect;
    private bool previewInteractionReady;
    private int draggingFingerId = -1;
    private bool draggingMouse;
    private float lastDragX;
    public int SelectedId { get; private set; }
    public Texture PreviewTexture => previewTexture;
    public string SelectedName => RacerVisualIdentity.Names[
        Mathf.Clamp(SelectedId, 0, RacerVisualIdentity.Names.Length - 1)];

    // IMGUI supplies a top-left-origin rectangle; touch and mouse positions
    // are converted from Unity's bottom-left-origin screen coordinates below.
    public void SetPreviewInteractionRect(Rect rect)
    {
        previewInteractionRect = rect;
        previewInteractionReady = rect.width > 0f && rect.height > 0f;
    }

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
        bool dragEnded = UpdatePreviewDrag();
        if (previewStage != null && previewCamera != null && previewCamera.enabled &&
            draggingFingerId < 0 && !draggingMouse && !dragEnded)
            previewStage.Rotate(0f, 18f * Time.deltaTime, 0f, Space.Self);
    }

    private bool UpdatePreviewDrag()
    {
        if (previewStage == null || previewCamera == null ||
            !previewCamera.enabled || !previewInteractionReady)
        {
            bool wasDragging = draggingFingerId >= 0 || draggingMouse;
            draggingFingerId = -1;
            draggingMouse = false;
            return wasDragging;
        }

        if (Input.touchCount > 0)
        {
            // Ignore Unity's simulated mouse events while a touch is active.
            draggingMouse = false;
            if (draggingFingerId >= 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (touch.fingerId != draggingFingerId) continue;
                    if (touch.phase == TouchPhase.Ended ||
                        touch.phase == TouchPhase.Canceled)
                    {
                        draggingFingerId = -1;
                        return true;
                    }
                    RotateFromDrag(touch.position.x);
                    return false;
                }
                // The touch disappeared without an Ended event.
                draggingFingerId = -1;
                return true;
            }
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase != TouchPhase.Began ||
                    !PreviewContains(touch.position)) continue;
                draggingFingerId = touch.fingerId;
                lastDragX = touch.position.x;
                break;
            }
            return false;
        }

        if (draggingFingerId >= 0)
        {
            draggingFingerId = -1;
            return true;
        }
        if (draggingMouse)
        {
            if (!Input.GetMouseButton(0))
            {
                draggingMouse = false;
                return true;
            }
            RotateFromDrag(Input.mousePosition.x);
            return false;
        }
        if (Input.GetMouseButtonDown(0) && PreviewContains(Input.mousePosition))
        {
            draggingMouse = true;
            lastDragX = Input.mousePosition.x;
        }
        return false;
    }

    private bool PreviewContains(Vector2 screenPosition)
    {
        return previewInteractionRect.Contains(new Vector2(screenPosition.x,
            Screen.height - screenPosition.y));
    }

    private void RotateFromDrag(float pointerX)
    {
        float deltaX = pointerX - lastDragX;
        lastDragX = pointerX;
        // The camera looks toward negative Z, so a negative yaw makes the
        // visible kart follow the finger's horizontal movement on screen.
        previewStage.Rotate(0f,
            -deltaX * 180f / Mathf.Max(1f, previewInteractionRect.width),
            0f, Space.Self);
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
        previewStage.localRotation = Quaternion.Euler(0, -32, 0);
        previewStage.position = new Vector3(0f, -10000f, 0f);
        GameObject cameraObject = new GameObject("Racer Preview Camera");
        previewCamera = cameraObject.AddComponent<Camera>();
        previewCamera.clearFlags = CameraClearFlags.SolidColor;
        previewCamera.backgroundColor = Color.clear;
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
        previewCamera.orthographicSize = Mathf.Max(1.59f,
            Mathf.Max(bounds.extents.y * 1.5f, radius * 1.09f));
        Vector3 target = previewStage.position + Vector3.up * .41f;
        previewCamera.transform.position = target + new Vector3(0f, 1.36f, 5f);
        previewCamera.transform.LookAt(target);
    }

    private static void SetLayerRecursively(Transform root, int layer)
    {
        root.gameObject.layer = layer;
        for (int i = 0; i < root.childCount; i++)
            SetLayerRecursively(root.GetChild(i), layer);
    }
}
