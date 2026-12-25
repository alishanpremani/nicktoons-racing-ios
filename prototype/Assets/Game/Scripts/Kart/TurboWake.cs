using UnityEngine;
using UnityEngine.Rendering;

/// <summary>One draw per boosting kart. Vertex animation keeps the curved flames,
/// ignition flare and staggered embers together without spawning particles.</summary>
public sealed class TurboWake
{
    private readonly MeshRenderer renderer;
    private readonly Mesh mesh;
    private readonly Material material;
    private readonly MaterialPropertyBlock uniforms = new MaterialPropertyBlock();
    private static readonly int Drive = Shader.PropertyToID("_Drive");
    private static readonly int Drift = Shader.PropertyToID("_Drift");
    private float age;
    private bool fired;

    public TurboWake(Transform kart)
    {
        var node = new GameObject("Twin turbo jets");
        node.transform.SetParent(kart, false);
        mesh = BuildGeometry();
        node.AddComponent<MeshFilter>().sharedMesh = mesh;
        renderer = node.AddComponent<MeshRenderer>();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        material = new Material(Resources.Load<Shader>("TurboWake"));
        renderer.sharedMaterial = material;
        renderer.enabled = false;
    }

    public void Animate(bool active, float weight, float steer, float clock, int slideTier = 0, int burstTier = 0)
    {
        if (!renderer) return;
        if (active && !fired) age = 0f;
        fired = active;
        if (weight < .015f && slideTier == 0)
        {
            if (renderer.enabled) renderer.enabled = false;
            return;
        }
        renderer.enabled = true;
        float burst = Mathf.Clamp01(1f - age / .33f);
        uniforms.SetVector(Drive, new Vector4(weight, steer, clock, burst));
        uniforms.SetVector(Drift, new Vector4(slideTier, burstTier, 0, 0));
        renderer.SetPropertyBlock(uniforms);
        age += Time.deltaTime;
    }

    public void Hide()
    {
        if (renderer) renderer.enabled = false;
        fired = false;
    }

    public void Dispose()
    {
        Object.Destroy(material);
        Object.Destroy(mesh);
    }

    private static Mesh BuildGeometry()
    {
        // UV.x is distance down the jet. UV.y spans its width.
        // UV2.x encodes horizontal jet, vertical jet, halo, embers (3–10) or tyre sparks (11–19).
        const int sections = 12, embers = 8, sparks = 9;
        var positions = new Vector3[4 * (2 * (sections + 1) + 2 * (1 + embers + sparks))];
        var uv = new Vector2[positions.Length];
        var data = new Vector2[positions.Length];
        var faces = new int[12 * (sections * 2 + 1 + embers + sparks)];
        int v = 0, t = 0;
        for (int side = -1; side <= 1; side += 2)
        for (int part = 0; part < 3 + embers + sparks; part++)
        {
            int count = part < 2 ? sections : 1;
            for (int j = 0; j <= count; j++)
            {
                for (int edge = -1; edge <= 1; edge += 2)
                {
                    // Rear exhaust throat centres in ReefRoadster local space.
                    positions[v] = new Vector3(side * .3f, -.214f, -1.31f);
                    uv[v] = new Vector2((float)j / count, edge);
                    data[v++] = new Vector2(part, side);
                }
                if (j == 0) continue;
                faces[t++] = v-4; faces[t++] = v-3; faces[t++] = v-2;
                faces[t++] = v-2; faces[t++] = v-3; faces[t++] = v-1;
            }
        }
        return new Mesh
        {
            name = "Twin turbo ribbons",
            vertices = positions, uv = uv, uv2 = data, triangles = faces,
            bounds = new Bounds(new Vector3(0, 0, -3f), new Vector3(5f, 3f, 5f))
        };
    }
}
