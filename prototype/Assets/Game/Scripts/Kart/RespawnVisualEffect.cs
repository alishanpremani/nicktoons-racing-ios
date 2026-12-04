using UnityEngine;

/// <summary>A short, collision-free arrival spiral shown after a kart is recovered.</summary>
public sealed class RespawnVisualEffect : MonoBehaviour
{
    private const float Lifetime = 0.9f;
    private const int RingPoints = 33;
    private const int SparkCount = 8;

    private readonly LineRenderer[] rings = new LineRenderer[2];
    private readonly Transform[] sparks = new Transform[SparkCount];
    private Material cyanMaterial;
    private Material goldMaterial;
    private Light arrivalLight;
    private float age;
    private bool built;
    private bool isTransient;

    public static void Spawn(Transform kart)
    {
        if (kart == null) return;
        GameObject effect = new GameObject("Respawn Arrival Spiral");
        effect.transform.SetParent(kart, false);
        effect.transform.localPosition = Vector3.zero;
        RespawnVisualEffect visual = effect.AddComponent<RespawnVisualEffect>();
        visual.isTransient = true;
        visual.Play();
    }

    public void Play()
    {
        if (!isTransient)
        {
            Spawn(transform);
            return;
        }
        if (!built) Build();
        age = 0f;
        enabled = true;
        UpdateVisuals(0f);
    }

    private void Build()
    {
        built = true;
        cyanMaterial = MakeGlowMaterial(new Color(0.17f, 0.94f, 1f),
            new Color(0.05f, 0.57f, 0.85f));
        goldMaterial = MakeGlowMaterial(new Color(1f, 0.84f, 0.29f),
            new Color(0.75f, 0.43f, 0.08f));
        for (int i = 0; i < rings.Length; i++)
        {
            GameObject ring = new GameObject(i == 0 ? "Arrival Ring Cyan" : "Arrival Ring Gold");
            ring.transform.SetParent(transform, false);
            LineRenderer line = ring.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = RingPoints;
            line.numCornerVertices = 2;
            line.widthMultiplier = i == 0 ? 0.085f : 0.055f;
            line.sharedMaterial = i == 0 ? cyanMaterial : goldMaterial;
            rings[i] = line;
        }
        for (int i = 0; i < SparkCount; i++)
        {
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spark.name = "Arrival Spark";
            spark.transform.SetParent(transform, false);
            Collider collider = spark.GetComponent<Collider>();
            if (collider != null) collider.enabled = false;
            spark.GetComponent<Renderer>().sharedMaterial = i % 2 == 0
                ? cyanMaterial : goldMaterial;
            sparks[i] = spark.transform;
        }
        arrivalLight = gameObject.AddComponent<Light>();
        arrivalLight.type = LightType.Point;
        arrivalLight.color = new Color(0.25f, 0.86f, 1f);
        arrivalLight.range = 4f;
        arrivalLight.intensity = 0f;
    }

    private static Material MakeGlowMaterial(Color color, Color emission)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emission);
        return material;
    }

    private void Update()
    {
        if (!isTransient) return;
        age += Time.deltaTime;
        UpdateVisuals(Mathf.Clamp01(age / Lifetime));
        if (age >= Lifetime) Destroy(gameObject);
    }

    private void UpdateVisuals(float progress)
    {
        float fade = Mathf.Sin(progress * Mathf.PI);
        for (int ringIndex = 0; ringIndex < rings.Length; ringIndex++)
        {
            LineRenderer ring = rings[ringIndex];
            if (ring == null) continue;
            float radius = Mathf.Lerp(0.2f, ringIndex == 0 ? 1.65f : 1.25f,
                Mathf.Sin(progress * Mathf.PI * 0.5f));
            float height = 0.25f + progress * (ringIndex == 0 ? 1.8f : 1.35f);
            float spin = progress * (ringIndex == 0 ? 5.2f : -4.4f);
            ring.widthMultiplier = (ringIndex == 0 ? 0.085f : 0.055f) * fade;
            for (int point = 0; point < RingPoints; point++)
            {
                float angle = point * Mathf.PI * 2f / RingPoints + spin;
                ring.SetPosition(point, new Vector3(Mathf.Cos(angle) * radius,
                    height + Mathf.Sin(angle * 3f + spin) * 0.08f,
                    Mathf.Sin(angle) * radius));
            }
        }
        for (int i = 0; i < SparkCount; i++)
        {
            Transform spark = sparks[i];
            if (spark == null) continue;
            float angle = i * Mathf.PI * 2f / SparkCount + progress * 2.3f;
            float radius = Mathf.Lerp(0.22f, 1.55f, progress);
            spark.localPosition = new Vector3(Mathf.Cos(angle) * radius,
                0.35f + progress * 1.55f + (i % 3) * 0.13f,
                Mathf.Sin(angle) * radius);
            spark.localRotation = Quaternion.Euler(progress * 260f, i * 47f, progress * 140f);
            spark.localScale = Vector3.one * (0.04f + 0.15f * fade);
        }
        if (arrivalLight != null) arrivalLight.intensity = 1.6f * fade;
    }

    private void OnDestroy()
    {
        if (cyanMaterial != null) Destroy(cyanMaterial);
        if (goldMaterial != null) Destroy(goldMaterial);
    }
}
