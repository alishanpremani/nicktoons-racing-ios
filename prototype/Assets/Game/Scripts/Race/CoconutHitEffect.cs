using UnityEngine;

/// <summary>Warm hit shards or a cool shield burst, readable at race speed.</summary>
public sealed class CoconutHitEffect : MonoBehaviour
{
    private const int SparkCount = 10;
    private const float Duration = 0.48f;
    private static Mesh shardMesh;
    private readonly Transform[] sparks = new Transform[SparkCount];
    private Material sparkMaterial;
    private Transform flashCore;
    private float age;

    public static void Spawn(Transform kart, bool successful)
    {
        GameObject effect = new GameObject(successful ? "Coconut Hit" : "Coconut Blocked");
        effect.transform.position = kart.position + Vector3.up * 0.45f;
        CoconutHitEffect burst = effect.AddComponent<CoconutHitEffect>();
        burst.Build(successful);
    }

    private void Build(bool successful)
    {
        sparkMaterial = new Material(Shader.Find("Standard"));
        sparkMaterial.color = successful
            ? new Color(1f, 0.47f, 0.08f)
            : new Color(0.08f, 0.9f, 1f);
        sparkMaterial.EnableKeyword("_EMISSION");
        sparkMaterial.SetColor("_EmissionColor", successful
            ? new Color(0.66f, 0.19f, 0.02f)
            : new Color(0.06f, 0.50f, 0.68f));
        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.name = successful ? "Impact Flash" : "Shield Flash";
        core.transform.SetParent(transform, false);
        core.GetComponent<Collider>().enabled = false;
        core.GetComponent<Renderer>().sharedMaterial = sparkMaterial;
        flashCore = core.transform;
        if (shardMesh == null) shardMesh = MakeShardMesh();
        for (int i = 0; i < SparkCount; i++)
        {
            GameObject spark = new GameObject("Impact Shard");
            spark.transform.SetParent(transform, false);
            spark.AddComponent<MeshFilter>().sharedMesh = shardMesh;
            spark.AddComponent<MeshRenderer>().sharedMaterial = sparkMaterial;
            sparks[i] = spark.transform;
        }
    }

    private static Mesh MakeShardMesh()
    {
        Mesh mesh = new Mesh { name = "Impact Octahedron" };
        mesh.vertices = new[]
        {
            new Vector3(0f, 0.38f, 0f), new Vector3(0f, -0.38f, 0f),
            new Vector3(0.16f, 0f, 0f), new Vector3(0f, 0f, 0.16f),
            new Vector3(-0.16f, 0f, 0f), new Vector3(0f, 0f, -0.16f)
        };
        mesh.triangles = new[]
        {
            0, 2, 3, 0, 3, 4, 0, 4, 5, 0, 5, 2,
            1, 3, 2, 1, 4, 3, 1, 5, 4, 1, 2, 5
        };
        mesh.RecalculateNormals();
        return mesh;
    }

    private void Update()
    {
        age += Time.deltaTime;
        float progress = Mathf.Clamp01(age / Duration);
        flashCore.localScale = Vector3.one *
            (0.56f * Mathf.Exp(-progress * 10f));
        for (int i = 0; i < sparks.Length; i++)
        {
            if (sparks[i] == null) continue;
            float angle = i * Mathf.PI * 2f / SparkCount;
            float radius = Mathf.Lerp(0.15f, 1.55f, progress);
            sparks[i].localPosition = new Vector3(Mathf.Cos(angle) * radius,
                (i % 2 == 0 ? 1f : -1f) * progress * 0.5f,
                Mathf.Sin(angle) * radius);
            sparks[i].localRotation = Quaternion.Euler(progress * 340f,
                angle * Mathf.Rad2Deg, i * 29f + progress * 240f);
            sparks[i].localScale = Vector3.one *
                Mathf.Lerp(i % 3 == 0 ? 1.15f : 0.86f, 0.06f, progress);
        }
        if (age >= Duration) Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (sparkMaterial != null) Destroy(sparkMaterial);
    }
}
