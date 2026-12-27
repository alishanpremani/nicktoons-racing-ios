using UnityEngine;

/// <summary>
/// Boost, landing and scrape timing for audio and visuals. This never moves the
/// kart or its camera; the motor remains the authority for race physics.
/// </summary>
public sealed class KartRaceEffects : MonoBehaviour
{
    private KartMotor motor;
    private Rigidbody body;
    public float LastImpact { get; private set; } = -100f;
    public float ImpactForce { get; private set; }
    private float previousJumpHeight;
    private const int SparkCount = 8;
    private Vector3[] sparkVelocities;
    private Transform[] sparks;
    private GameObject sparkPool;
    private Material sparkMaterial;
    private float lastScrape = -1f;
    private bool wasBoosting;
    private float previousFlipAge = float.PositiveInfinity;

    // Index zero is the chassis strike, then the two smaller rebounds.
    public event System.Action<KartRaceEffects, int> FlipImpact;
    public float LastLandingTime { get; private set; } = -100f;
    public float LastBoostStartTime { get; private set; } = -100f;

    private void Awake()
    {
        motor = GetComponent<KartMotor>();
        body = GetComponent<Rigidbody>();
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
        if (motor == null || Time.timeScale == 0f) return;
        bool boosting = motor.IsBoosting;
        if (boosting && !wasBoosting)
        {
            LastBoostStartTime = Time.time;
        }
        wasBoosting = boosting;

        float flip = motor.FlipAge;
        if (previousFlipAge < KartMotor.FlipLanding && flip >= KartMotor.FlipLanding) Land(1f, 0);
        if (previousFlipAge < KartMotor.FirstReboundLanding && flip >= KartMotor.FirstReboundLanding) Land(.6f, 1);
        if (previousFlipAge < KartMotor.FlipDuration && flip >= KartMotor.FlipDuration) Land(.3f, 2);
        previousFlipAge = flip;
        float jumpHeight = motor.JumpHeight;
        if (previousJumpHeight > 0.06f && jumpHeight <= 0.002f)
            Land(0.7f);
        previousJumpHeight = jumpHeight;
        AnimateScrape();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (body == null || collision.collider.GetComponentInParent<KartMotor>() != null)
            return;
        if (Time.time - LastImpact < 0.35f ||
            Mathf.Abs(collision.relativeVelocity.y) < 1.8f) return;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y < 0.55f) continue;
            Land(Mathf.Clamp01(Mathf.Abs(collision.relativeVelocity.y) / 6f));
            return;
        }
    }

    private void Land(float strength, int flipIndex = -1)
    {
        // A flip cancels the regular jump, and the last two landings may
        // fall inside the normal collision debounce at low frame rates.
        if (flipIndex < 0)
        {
            if (motor.IsFlipping || Time.time - LastImpact < 0.25f) return;
            LastLandingTime = Time.time;
        }
        else FlipImpact?.Invoke(this, flipIndex);
        LastImpact = Time.time;
        ImpactForce = strength;
    }

    // Pool one short burst per kart, created only on the first wall scrape.
    // World space prevents streaks from following the kart around the bend.
    public void Scrape(Vector3 point, Vector3 normal, Vector3 velocity)
    {
        if (Time.time - lastScrape < .14f) return;
        lastScrape = Time.time;
        if (!sparkPool)
        {
            sparkPool = new GameObject("Wall sparks");
            sparkMaterial = NewEmissive("Hot sparks", Color.white, new Color(2f, .95f, .12f));
            sparks = new Transform[SparkCount];
            sparkVelocities = new Vector3[SparkCount];
            // MeshFilter only. No colliders, lights or particle module needed.
            Mesh mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            for (int i = 0; i < SparkCount; i++)
            {
                var spark = new GameObject("Spark");
                sparks[i] = spark.transform;
                sparks[i].SetParent(sparkPool.transform, false);
                spark.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = spark.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = sparkMaterial;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }
        Vector3 tangent = Vector3.Cross(Vector3.up, normal);
        float along = Vector3.Dot(tangent, velocity);
        sparkPool.transform.position = point + .05f * normal;
        for (int i = 0; i < SparkCount; i++)
        {
            float scatter = Mathf.Sin(2.4f * i + Time.time);
            sparkVelocities[i] = normal * (1.7f + scatter) + Vector3.up * (.7f + (i%4) * .98f) +
                tangent * (3.2f * scatter + along * (.08f + i * .032f));
        }
        sparkPool.SetActive(true);
        AnimateScrape();
    }

    private void AnimateScrape()
    {
        if (!sparkPool || !sparkPool.activeSelf) return;
        float age = Time.time - lastScrape;
        if (age >= .22f) { sparkPool.SetActive(false); return; }
        float life = 1f - age / .22f;
        sparkMaterial.SetColor("_EmissionColor", new Color(2f, .2f + life, .06f));
        for (int i = 0; i < sparks.Length; i++)
        {
            Vector3 velocity = sparkVelocities[i];
            sparks[i].localPosition = velocity * age - Vector3.up * (8f * age * age);
            velocity.y -= 16f * age;
            sparks[i].localRotation = Quaternion.LookRotation(velocity);
            sparks[i].localScale = new Vector3(.036f, .036f, .14f + .032f * velocity.magnitude) * life;
        }
    }

    private void OnDestroy()
    {
        if (sparkPool) Destroy(sparkPool);
        if (sparkMaterial) Destroy(sparkMaterial);
    }
}
