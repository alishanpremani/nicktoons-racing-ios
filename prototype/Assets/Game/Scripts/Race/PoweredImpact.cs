using UnityEngine;

/// <summary>Effects follow the struck kart, independent of projectile lifetime.</summary>
public sealed class PoweredImpact : MonoBehaviour
{
    private float born, lifetime;
    private Transform cloud;
    private Transform[] motes;
    private Material storm, rain;

    private static PoweredImpact Attach(Transform kart, string label, float seconds)
    {
        var fx = new GameObject(label).AddComponent<PoweredImpact>();
        fx.transform.SetParent(kart, false);
        fx.born = Time.time;
        fx.lifetime = seconds;
        return fx;
    }

    public static void Rain(Transform kart, float seconds)
    {
        var existing = kart.Find("Sting storm");
        if (existing && existing.TryGetComponent<PoweredImpact>(out var active))
        {
            active.born = Time.time;
            return;
        }
        var fx = Attach(kart, "Sting storm", seconds);
        fx.cloud = new GameObject("Nimbus").transform;
        fx.cloud.SetParent(fx.transform, false);
        var shader = Shader.Find("Standard");
        fx.storm = new Material(shader) { color = new Color(.18f,.21f,.4f) };
        fx.storm.EnableKeyword("_EMISSION");
        fx.rain = new Material(shader) { color = new Color(.18f,.76f,1f) };
        fx.rain.EnableKeyword("_EMISSION");
        fx.rain.SetColor("_EmissionColor", new Color(.1f,.52f,.94f));
        for (int i = -2; i <= 2; ++i)
        {
            var puff = Globule(fx.cloud, fx.storm);
            float hump = 1f - Mathf.Abs(i) * .5f;
            puff.localPosition = new Vector3(i * .38f, hump * .2f, .12f * (i % 2));
            puff.localScale = new Vector3(.78f, .49f + .43f * hump, .96f);
        }
        fx.motes = new Transform[14];
        for (int i = 0; i < fx.motes.Length; i++)
        {
            fx.motes[i] = Globule(fx.transform, fx.rain);
            fx.motes[i].localScale = new Vector3(.035f,.28f,.035f);
            fx.motes[i].localRotation = Quaternion.Euler(14f, 0, 0);
        }
    }

    private static Transform Globule(Transform parent, Material material)
    {
        var mesh = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        mesh.transform.SetParent(parent, false);
        var collider = mesh.GetComponent<Collider>();
        collider.enabled = false;
        Destroy(collider);
        var renderer = mesh.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return mesh.transform;
    }

    public static void Foam(Transform kart, float seconds)
    {
        var fx = Attach(kart, "Bubble surge", seconds);
        fx.motes = new Transform[7];
        for (int i = 0; i < fx.motes.Length; i++)
            fx.motes[i] = WeaponVisual.Mount(fx.transform, HeldItemKind.Bubble, .26f + .09f * (i % 3), powered: true);
    }

    private void Update()
    {
        float t = Time.time - born;
        float remaining = lifetime - t;
        if (remaining <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        if (cloud)
        {
            float altitude = 2.45f + .08f * Mathf.Sin(t * 5f);
            cloud.localPosition = Vector3.up * altitude;
            cloud.localScale = Vector3.one * Mathf.Clamp01(Mathf.Min(t,remaining) * 6f);
            float flash = Mathf.Exp(-Mathf.Repeat(t + .46f, 1.33f) * 26f);
            storm.SetColor("_EmissionColor", new Color(.45f,.65f,1f) * flash);
            for (int i = 0; i < motes.Length; i++)
            {
                float fall = Mathf.Repeat(t * 3.7f + i * .39f, 1f);
                motes[i].localPosition = new Vector3(.96f * Mathf.Sin(i * 2.4f),
                    altitude - .21f - fall * 1.96f, .44f * Mathf.Cos(i * 3.7f) - fall * .48f);
            }
        }
        else
        {
            float burst = 1f - Mathf.Clamp01(remaining * 4f);
            for (int i = 0; i < motes.Length; i++)
            {
                if (!motes[i]) continue;
                float a = i * 2f * Mathf.PI / motes.Length + t * 3.8f;
                float r = 1.38f + .16f * Mathf.Sin(t * 5f + i) + .68f * burst;
                motes[i].localPosition = new Vector3(Mathf.Sin(a) * r,
                    .65f + .51f * Mathf.Sin(a * 2f + t) + burst, Mathf.Cos(a) * r);
            }
        }
    }

    private void OnDestroy()
    {
        if (storm) Destroy(storm);
        if (rain) Destroy(rain);
    }
}
