using UnityEngine;

/// <summary>
/// Boost audio timing and pooled landing effects. This never moves the
/// kart or its camera; the motor remains the authority for race physics.
/// </summary>
public sealed class KartRaceEffects : MonoBehaviour
{
    private const float DustSeconds = 0.52f;

    private KartMotor motor;
    private Rigidbody body;
    private Material dustMaterial;
    private Transform[] dustPuffs;
    private GameObject dustRoot;
    private float dustAge = DustSeconds;
    private float previousJumpHeight;
    private bool wasBoosting;
    private float previousFlipAge = float.PositiveInfinity;

    // Index zero is the chassis strike, then the two smaller rebounds.
    public event System.Action<KartRaceEffects, int> FlipImpact;
    private float lastContact = -100f;
    public float LastLandingTime { get; private set; } = -100f;
    public float LastBoostStartTime { get; private set; } = -100f;

    private void Awake()
    {
        motor = GetComponent<KartMotor>();
        body = GetComponent<Rigidbody>();
        dustMaterial = NewEmissive("Landing Dust Warm",
            new Color(0.90f, 0.81f, 0.62f), new Color(0.08f, 0.05f, 0.02f));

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
        AnimateDust();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (body == null || collision.collider.GetComponentInParent<KartMotor>() != null)
            return;
        if (Time.time - lastContact < 0.35f ||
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
            if (motor.IsFlipping || Time.time - lastContact < 0.25f) return;
            LastLandingTime = Time.time;
        }
        else FlipImpact?.Invoke(this, flipIndex);
        lastContact = Time.time;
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
        if (dustMaterial != null) Destroy(dustMaterial);
    }
}
