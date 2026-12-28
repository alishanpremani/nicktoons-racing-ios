using System.Collections.Generic;
using UnityEngine;

/// <summary>A separate two-fruit pickup, equally available to human and CPU racers.</summary>
[RequireComponent(typeof(BoxCollider))]
public sealed class PineappleCrate : MonoBehaviour
{
    private const int Count = 12;
    private const float Size = 1.48f;
    private const float Respawn = 5f;
    private RaceDirector race;
    public bool Available { get; private set; } = true;
    private Transform art;
    private float phase, readyAt;
    private Material ownedLabel;

    public static void Populate(RaceDirector director)
    {
        if (!director || director.Racers == null ||
            director.GetComponentInChildren<PineappleCrate>()) return;
        Transform[] route = null;
        foreach (var racer in director.Racers)
            if (racer && racer.TryGetComponent<KartRespawn>(out var path) &&
                path.Waypoints != null && path.Waypoints.Length >= Count)
            {
                route = path.Waypoints;
                break;
            }
        if (route == null) return;

        var road = GameObject.Find("Raceway Road")?.GetComponent<MeshCollider>();
        var occupied = new List<Vector3>();
        foreach (var item in FindObjectsByType<ItemBox>(FindObjectsSortMode.None))
            occupied.Add(item.transform.position);
        foreach (var token in FindObjectsByType<BoostToken>(FindObjectsSortMode.None))
            occupied.Add(token.transform.position);
        foreach (var pad in FindObjectsByType<TrackBoostPad>(FindObjectsSortMode.None))
            occupied.Add(pad.transform.position);

        // One stop per sector. Try nearby waypoints before accepting a ramp
        // or an occupied lane. Stay inside the central ten metres of roadway.
        int[] offsets = { 0, 1, -1, 2, -2 };
        float[] lanes = { -3f, 0f, 3f, -5f, 5f };
        Material label = null;
        for (int i = 0; i < Count; i++)
        {
            int center = Mathf.RoundToInt((i + .5f) * route.Length / Count);
            foreach (int offset in offsets)
            {
                int index = center + offset;
                if (index < 2 || index > route.Length - 2 || !route[index]) continue;
                var marker = route[index];
                Vector3 forward = Vector3.ProjectOnPlane(marker.forward, Vector3.up).normalized;
                if (forward.sqrMagnitude < .5f) continue;
                Vector3 right = Vector3.Cross(Vector3.up, forward);
                bool placed = false;
                for (int n = 0; n < lanes.Length; n++)
                {
                    var point = marker.position + right * lanes[(i % 3 + n) % lanes.Length];
                    if (road)
                    {
                        if (!road.Raycast(new Ray(point + Vector3.up * 4f, Vector3.down),
                            out var hit, 8f) || hit.normal.y < .992f) continue;
                        point = hit.point;
                    }
                    point += Vector3.up * 1.02f;
                    bool crowded = false;
                    foreach (var other in occupied)
                        if ((point - other).sqrMagnitude < 25f) { crowded = true; break; }
                    if (crowded) continue;

                    var root = new GameObject("Pineapple crate " + (i + 1));
                    root.transform.SetParent(director.transform, false);
                    root.transform.SetPositionAndRotation(point, Quaternion.LookRotation(forward));
                    var crate = root.AddComponent<PineappleCrate>();
                    // Siblings share one texture and material for this race.
                    if (!label) label = crate.ownedLabel = PaintLabel();
                    crate.Setup(director, label, i * 2.4f);
                    occupied.Add(point);
                    placed = true;
                    break;
                }
                if (placed) break;
            }
        }
    }

    private void Setup(RaceDirector director, Material label, float stagger)
    {
        race = director;
        phase = stagger;
        var trigger = GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(1.68f, 1.9f, 1.68f);
        art = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
        art.name = "Braced pineapple crate";
        art.SetParent(transform, false);
        art.localScale = Vector3.one * Size;
        art.GetComponent<Collider>().enabled = false;
        art.GetComponent<Renderer>().sharedMaterial = label;
    }

    private void Update()
    {
        float now = Time.time;
        if (!Available)
        {
            float remaining = readyAt - now;
            if (remaining > 0f)
            {
                if (art.gameObject.activeSelf)
                {
                    float t = Mathf.Clamp01((Respawn - remaining) / .18f);
                    art.localScale = Vector3.one * (Size * (1f - t) * (1f + 2.7f * t));
                    art.localPosition = Vector3.up * (.56f * t);
                    if (t >= 1f) art.gameObject.SetActive(false);
                }
                return;
            }
            art.gameObject.SetActive(true);
            art.localScale = Vector3.one * Size;
            Available = true;
        }
        float pulse = now * 3.2f + phase;
        art.localPosition = Vector3.up * (.12f * Mathf.Sin(pulse));
        art.localRotation = Quaternion.Euler(0f, 16f * Mathf.Sin(.6f * pulse),
            4f * Mathf.Cos(pulse));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!Available || !race || !race.RaceActive) return;
        var holder = ProjectilePickup.Collector(other);
        if (!holder) return;
        holder.CollectPineapples(2); // Break the wood even at the cap.
        // Keep the trigger live during cooldown. A parked kart must leave
        // and drive back through before it can collect another crate.
        Available = false;
        readyAt = Time.time + Respawn;
        // Reuse the warm radial shard burst. No combat status or damage.
        CoconutHitEffect.Spawn(transform, true);
    }

    // Draw a single mipmapped face for all six sides. Large contrasting
    // shapes keep the crown and diamond rind visible at driving distance.
    private static Material PaintLabel()
    {
        const int side = 128;
        var pixels = new Color32[side * side];
        for (int i = 0; i < pixels.Length; i++)
        {
            float x = (i % side + .5f) / side * 2f - 1f;
            float y = (i / side + .5f) / side * 2f - 1f;
            float u = Mathf.Abs(x), v = Mathf.Abs(y);
            float edge = Mathf.Max(u, v);
            float plank = Mathf.Repeat((y + 1f) * 2.5f, 1f);
            float grain = Mathf.Sin(69f * y + Mathf.Sin(7f * x + 12f * y));
            Color32 color = plank < .07f ? new Color32(72, 30, 20, 255) :
                new Color32(159, (byte)(80f + grain * 10f + plank * 26f), 40, 255);
            float beam = Mathf.Abs(u - v);
            if (beam < .20f || edge > .79f)
                color = edge > .955f || (edge > .79f ? edge < .84f : beam > .15f)
                    ? new Color32(75, 34, 22, 255) : new Color32(236, 156, 72, 255);
            if ((u-.86f)*(u-.86f) + (v-.86f)*(v-.86f) < .005f)
                color = new Color32(58, 41, 35, 255);

            float badge = x*x + y*y;
            if (badge < .62f)
                color = badge > .54f ? new Color32(255, 235, 155, 255) :
                    new Color32(12, 65, 70, 255);
            if (y > .09f && y < .69f)
            {
                float h = (y - .09f) / .6f;
                if (u < .16f * (1f-h) || Mathf.Abs(u - .43f*h) < .14f - .15f*h ||
                    Mathf.Abs(u - .85f*h) < .12f - .21f*h)
                    color = new Color32(131, 251, 73, 255);
            }
            float fruit = x*x + (y+.17f)*(y+.17f)*.77f;
            if (fruit < .16f)
            {
                float groove = Mathf.Min(Mathf.Repeat(x+y, .24f), Mathf.Repeat(x-y, .24f));
                color = groove < .046f || fruit > .137f ?
                    new Color32(235, 121, 5, 255) : new Color32(255, 224, 39, 255);
            }
            pixels[i] = color;
        }
        var image = new Texture2D(side, side, TextureFormat.RGBA32, true)
            { name = "Pineapple freight stamp", wrapMode = TextureWrapMode.Clamp };
        image.SetPixels32(pixels);
        image.Apply(true, true);
        var label = new Material(Shader.Find("Standard")) { mainTexture = image };
        label.SetFloat("_Glossiness", .12f);
        label.EnableKeyword("_EMISSION");
        label.SetTexture("_EmissionMap", image);
        label.SetColor("_EmissionColor", Color.white * .52f);
        return label;
    }

    private void OnDestroy()
    {
        if (!ownedLabel) return;
        Destroy(ownedLabel.mainTexture);
        Destroy(ownedLabel);
    }
}
