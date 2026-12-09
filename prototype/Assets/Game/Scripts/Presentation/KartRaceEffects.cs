using UnityEngine;

/// <summary>
/// Small pooled world effects for boost onset and landing. This never moves the
/// kart or its camera; the motor remains the authority for race physics.
/// </summary>
public sealed class KartRaceEffects : MonoBehaviour
{
    private const float BoostBurstSeconds = 0.34f;
    private const float DustSeconds = 0.52f;

    private KartMotor motor;
    private Rigidbody body;
    private Material boostMaterial;
    private Material dustMaterial;
    private Transform[] boostSparks;
    private Transform[] dustPuffs;
    private GameObject dustRoot;
    private float boostAge = BoostBurstSeconds;
    private float dustAge = DustSeconds;
    private float previousJumpHeight;
    private bool wasBoosting;

    public float LastLandingTime { get; private set; } = -100f;
    public float LastBoostStartTime { get; private set; } = -100f;

    private void Awake()
    {
        motor = GetComponent<KartMotor>();
        body = GetComponent<Rigidbody>();
        boostMaterial = NewEmissive("Boost Burst Amber",
            new Color(1f, 0.66f, 0.14f), new Color(0.70f, 0.26f, 0.01f));
        dustMaterial = NewEmissive("Landing Dust Warm",
            new Color(0.90f, 0.81f, 0.62f), new Color(0.08f, 0.05f, 0.02f));

        boostSparks = new Transform[4];
        for (int i = 0; i < boostSparks.Length; i++)
        {
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spark.name = "Boost Ignition Spark";
            spark.transform.SetParent(transform, false);
            spark.GetComponent<Collider>().enabled = false;
            spark.GetComponent<Renderer>().sharedMaterial = boostMaterial;
            spark.transform.localScale = Vector3.zero;
            boostSparks[i] = spark.transform;
        }

        dustRoot = new GameObject("Landing Dust Pool");
        dustPuffs = new Transform[6];
        for (int i = 0; i < dustPuffs.Length; i++)
        {
            GameObject puff = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            puff.name = "Landing Dust Puff";
            puff.transform.SetParent(dustRoot.transform, false);
            puff.GetComponent<Collider>().enabled = false;
            puff.GetComponent<Renderer>().sharedMaterial = dustMaterial;
            dustPuffs[i] = puff.transform;
        }
        dustRoot.SetActive(false);
    }

    private static Material NewEmissive(string name, Color color, Color emission)
    {
        Material material = new Material(Shader.Find("Standard")) { name = name };
        material.color = color;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emission);
        return material;
    }

    private void Update()
    {
        if (motor == null) return;
        bool boosting = motor.IsBoosting;
        if (boosting && !wasBoosting)
        {
            boostAge = 0f;
            LastBoostStartTime = Time.time;
        }
        wasBoosting = boosting;
        boostAge = Mathf.Min(BoostBurstSeconds, boostAge + Time.deltaTime);
        float burst = 1f - boostAge / BoostBurstSeconds;
        for (int i = 0; i < boostSparks.Length; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float lane = i < 2 ? 0f : 0.22f;
            boostSparks[i].localPosition = new Vector3(side * (0.43f + lane),
                0.22f + (i < 2 ? 0f : 0.12f),
                -1.00f - (1f - burst) * (1.0f + lane));
            boostSparks[i].localScale = new Vector3(0.12f, 0.12f,
                0.75f + burst * 0.60f) * Mathf.Sin(burst * Mathf.PI);
        }

        float jumpHeight = motor.JumpHeight;
        if (previousJumpHeight > 0.06f && jumpHeight <= 0.002f)
            Land(0.7f);
        previousJumpHeight = jumpHeight;
        AnimateDust();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (body == null || collision.collider.GetComponentInParent<KartMotor>() != null)
            return;
        if (Time.time - LastLandingTime < 0.35f ||
            Mathf.Abs(collision.relativeVelocity.y) < 1.8f) return;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y < 0.55f) continue;
            Land(Mathf.Clamp01(Mathf.Abs(collision.relativeVelocity.y) / 6f));
            return;
        }
    }

    private void Land(float strength)
    {
        if (Time.time - LastLandingTime < 0.25f) return;
        LastLandingTime = Time.time;
        dustAge = 0f;
        dustRoot.transform.position = transform.position - Vector3.up * 0.29f;
        dustRoot.SetActive(true);
        float radius = Mathf.Lerp(0.64f, 1.0f, strength);
        for (int i = 0; i < dustPuffs.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / dustPuffs.Length;
            dustPuffs[i].localPosition = new Vector3(Mathf.Cos(angle) * radius,
                0.02f, Mathf.Sin(angle) * radius);
        }
    }

    private void AnimateDust()
    {
        if (dustAge >= DustSeconds) return;
        dustAge = Mathf.Min(DustSeconds, dustAge + Time.deltaTime);
        float progress = dustAge / DustSeconds;
        for (int i = 0; i < dustPuffs.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / dustPuffs.Length;
            dustPuffs[i].localPosition = new Vector3(
                Mathf.Cos(angle) * Mathf.Lerp(0.64f, 2.1f, progress),
                0.04f + progress * 0.22f,
                Mathf.Sin(angle) * Mathf.Lerp(0.64f, 2.1f, progress));
            float size = Mathf.Sin(progress * Mathf.PI) * 0.35f;
            dustPuffs[i].localScale = new Vector3(size * 1.4f,
                size * 0.32f, size);
        }
        if (dustAge >= DustSeconds) dustRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (dustRoot != null) Destroy(dustRoot);
        if (boostMaterial != null) Destroy(boostMaterial);
        if (dustMaterial != null) Destroy(dustMaterial);
    }
}
