using UnityEngine;

/// <summary>Brief impact burst so a landed or shielded coconut is visible at race speed.</summary>
public sealed class CoconutHitEffect : MonoBehaviour
{
    private const int SparkCount = 8;
    private const float Duration = 0.55f;
    private readonly Transform[] sparks = new Transform[SparkCount];
    private Material sparkMaterial;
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
            ? new Color(0.35f, 0.1f, 0f)
            : new Color(0f, 0.3f, 0.4f));
        for (int i = 0; i < SparkCount; i++)
        {
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spark.name = "Impact Spark";
            spark.transform.SetParent(transform, false);
            spark.transform.localScale = Vector3.one * 0.28f;
            spark.GetComponent<Collider>().enabled = false;
            spark.GetComponent<Renderer>().sharedMaterial = sparkMaterial;
            sparks[i] = spark.transform;
        }
    }

    private void Update()
    {
        age += Time.deltaTime;
        float progress = Mathf.Clamp01(age / Duration);
        for (int i = 0; i < sparks.Length; i++)
        {
            if (sparks[i] == null) continue;
            float angle = i * Mathf.PI * 2f / SparkCount;
            float radius = Mathf.Lerp(0.3f, 1.8f, progress);
            sparks[i].localPosition = new Vector3(Mathf.Cos(angle) * radius,
                (i % 2 == 0 ? 1f : -1f) * progress * 0.4f,
                Mathf.Sin(angle) * radius);
            sparks[i].localRotation = Quaternion.Euler(progress * 240f,
                angle * Mathf.Rad2Deg, 0f);
            sparks[i].localScale = Vector3.one * Mathf.Lerp(0.35f, 0.04f, progress);
        }
        if (age >= Duration) Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (sparkMaterial != null) Destroy(sparkMaterial);
    }
}
