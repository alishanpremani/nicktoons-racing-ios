using UnityEngine;

/// <summary>Arcade motor shared by human and AI racers. Forward is the kart's local +Z.</summary>
[RequireComponent(typeof(Rigidbody))]
public sealed class KartMotor : MonoBehaviour
{
    [Header("Tuning")]
    [Min(1f)] public float TopSpeed = 18f;
    [Min(0.1f)] public float Acceleration = 8f;
    [Min(0.1f)] public float BrakeDeceleration = 14f;
    [Min(0f)] public float ReverseSpeed = 6f;
    [Min(0f)] public float CoastDeceleration = 4f;
    [Min(0f)] public float LateralGrip = 18f;
    [Min(1f)] public float TurnRateAtRest = 115f;
    [Min(1f)] public float TurnRateAtSpeed = 65f;
    [Min(1f)] public float BoostSpeedMultiplier = 1.35f;

    private Rigidbody body;
    private float steerCommand;
    private float throttleCommand;
    private float brakeCommand;
    private bool boostCommand;
    private float stunRemaining;
    private float trackBoostUntil;
    private float trackBoostMultiplier = 1f;

    public float SpeedMetersPerSecond => body == null ? 0f : body.linearVelocity.magnitude;
    public float ForwardSpeedMetersPerSecond => body == null ? 0f :
        Vector3.Dot(body.linearVelocity, transform.forward);
    public bool IsStunned => stunRemaining > 0f;
    // Read-only signals for the visual animator. Driving remains controlled by
    // the physics commands below; model movement must never write to the body.
    public float SteerInput => steerCommand;
    public float ThrottleInput => throttleCommand;
    public bool IsBoosting => !IsStunned && throttleCommand > 0.01f &&
        (boostCommand || Time.time < trackBoostUntil);
    public float LastHitTime { get; private set; } = -100f;
    public float LastItemUseTime { get; private set; } = -100f;
    public float ItemTopSpeedMultiplier { get; set; } = 1f;
    public float ItemSteeringMultiplier { get; set; } = 1f;
    public float ItemSpinDegreesPerSecond { get; set; }

    public void ApplyHit(float stunSeconds)
    {
        stunRemaining = Mathf.Max(stunRemaining, Mathf.Max(0f, stunSeconds));
        if (stunSeconds > 0f) LastHitTime = Time.time;
    }

    public void NotifyItemUsed()
    {
        LastItemUseTime = Time.time;
    }

    public void ApplyTrackBoost(float multiplier, float durationSeconds)
    {
        trackBoostMultiplier = Mathf.Max(trackBoostMultiplier, Mathf.Max(1f, multiplier));
        trackBoostUntil = Mathf.Max(trackBoostUntil, Time.time + Mathf.Max(0f, durationSeconds));
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 180f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        // The first course is flat. Holding the vertical axis prevents cube-kart
        // collisions from launching racers into the air while driving is tuned.
        body.useGravity = false;
        body.constraints |= RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    /// <summary>Call every physics tick. Steer is -1..1; throttle and brake are 0..1.</summary>
    public void SetCommand(float steer, float throttle, float brake, bool boost)
    {
        steerCommand = Mathf.Clamp(steer, -1f, 1f);
        throttleCommand = Mathf.Clamp01(throttle);
        brakeCommand = Mathf.Clamp01(brake);
        boostCommand = boost;
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        if (stunRemaining > 0f) stunRemaining = Mathf.Max(0f, stunRemaining - dt);
        Vector3 velocity = body.linearVelocity;
        float forwardSpeed = Vector3.Dot(velocity, transform.forward);
        float speedFraction = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / Mathf.Max(TopSpeed, 0.01f));
        float turnRate = stunRemaining > 0f ? 0f :
            Mathf.Lerp(TurnRateAtRest, TurnRateAtSpeed, speedFraction) *
            Mathf.Max(0f, ItemSteeringMultiplier);
        float reverseSteering = forwardSpeed < -0.3f ? -1f : 1f;
        // Wall and kart contacts must not leave a persistent yaw spin. Player
        // steering is the authority for rotation in this arcade controller.
        body.angularVelocity = Vector3.zero;
        Quaternion nextRotation = body.rotation *
            Quaternion.Euler(0f,
                (steerCommand * turnRate * reverseSteering +
                 ItemSpinDegreesPerSecond) * dt, 0f);
        body.MoveRotation(nextRotation);

        float targetSpeed;
        float changeRate;
        if (stunRemaining > 0f)
        {
            targetSpeed = 0f;
            changeRate = BrakeDeceleration;
        }
        else if (brakeCommand > 0.01f)
        {
            targetSpeed = -ReverseSpeed * brakeCommand;
            changeRate = BrakeDeceleration;
        }
        else if (throttleCommand > 0.01f)
        {
            float padBoost = Time.time < trackBoostUntil ? trackBoostMultiplier : 1f;
            targetSpeed = TopSpeed * Mathf.Max(0.1f, ItemTopSpeedMultiplier) * padBoost *
                (boostCommand ? BoostSpeedMultiplier : 1f) * throttleCommand;
            changeRate = Acceleration * (boostCommand ? BoostSpeedMultiplier : 1f);
        }
        else
        {
            targetSpeed = 0f;
            changeRate = CoastDeceleration;
        }

        float nextSpeed = Mathf.MoveTowards(forwardSpeed, targetSpeed, changeRate * dt);
        Vector3 lateralVelocity = velocity - transform.forward * forwardSpeed - Vector3.up * velocity.y;
        lateralVelocity = Vector3.MoveTowards(lateralVelocity, Vector3.zero, LateralGrip * dt);
        Vector3 nextForward = nextRotation * Vector3.forward;
        body.linearVelocity = nextForward * nextSpeed + lateralVelocity;
    }
}
