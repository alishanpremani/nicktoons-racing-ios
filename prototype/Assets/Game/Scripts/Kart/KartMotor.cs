using UnityEngine;

/// <summary>Arcade motor shared by human and AI racers. Forward is the kart's local +Z.</summary>
[RequireComponent(typeof(Rigidbody))]
public sealed class KartMotor : MonoBehaviour
{
    [Header("Tuning")]
    [Min(1f)] public float TopSpeed = 22.47f;
    [Min(1f)] public float MaximumHorizontalSpeed = 33.528f; // 75 mph
    [Min(0.1f)] public float Acceleration = 26f;
    [Min(0f)] public float AdditionalGravity = 7.2f; // 17.01 m/s² at rest
    [Min(0.1f)] public float BrakeDeceleration = 14f;
    [Min(0f)] public float ReverseSpeed = 6f;
    [Min(0f)] public float CoastDeceleration = 4f;
    [Min(0f)] public float LateralGrip = 52f;
    [Min(1f)] public float TurnRateAtRest = 115f;
    [Min(1f)] public float TurnRateAtSpeed = 75f;
    [Min(1f)] public float BoostSpeedMultiplier = 1.35f;
    [Header("Jump and slide")]
    [Min(0.1f)] public float JumpDurationSeconds = 0.35f;
    [Min(0f)] public float JumpCooldownSeconds = 0.25f;
    [Min(0f)] public float JumpVisualHeightMeters = 0.42f;
    [Range(0f, 1f)] public float SlideGripFraction = 0.35f;
    [Range(0f, 1f)] public float SlideSpeedRetention = 0.92f;
    [Min(1f)] public float SlideTurnMultiplier = 1.22f;
    [Min(0f)] public float SlideMinimumSpeed = 3f;

    private Rigidbody body;
    private PhysicsMaterial roadContactMaterial;
    private float steerCommand;
    private float throttleCommand;
    private float brakeCommand;
    private bool reverseCommand;
    private bool boostCommand;
    private float stunRemaining;
    private float trackBoostUntil;
    private float trackBoostMultiplier = 1f;
    private bool jumpHeld;
    private float jumpElapsed = -1f;
    private float jumpCooldown;
    private bool wasSliding;
    private float slideEntrySpeed;

    public float SpeedMetersPerSecond => body == null ? 0f :
        new Vector2(body.linearVelocity.x, body.linearVelocity.z).magnitude;
    // Moving weapons stay 5 mph faster than this kart's boosted speed ceiling.
    public float ProjectileSpeedMetersPerSecond => MaximumHorizontalSpeed + 2.2352f;
    public float ForwardSpeedMetersPerSecond => body == null ? 0f :
        Vector3.Dot(body.linearVelocity, transform.forward);
    public bool OffTrack { get; set; }
    private const float OffTrackPenalty = 10f * .44704f;
    public const float FlipDuration = 1.22f;
    public const float FlipLanding = .60f;
    public const float FirstReboundLanding = .96f;
    private double flipStart = double.NegativeInfinity;
    private Quaternion flipHeading;
    private bool releaseHeading;
    private bool yawWasFrozen;
    public float FlipAge => (float)(Time.timeAsDouble - flipStart);
    public bool IsFlipping => FlipAge < FlipDuration;
    public bool IsStunned => IsFlipping || stunRemaining > 0f;

    public void BeginFlip()
    {
        if (IsFlipping) return;
        flipStart = Time.timeAsDouble;
        LastHitTime = Time.time;
        flipHeading = body.rotation;
        yawWasFrozen = (body.constraints & RigidbodyConstraints.FreezeRotationY) != 0;
        body.constraints |= RigidbodyConstraints.FreezeRotationY;
        body.angularVelocity = Vector3.zero;
        releaseHeading = true;
        jumpElapsed = -1f;
        jumpHeld = wasSliding = false;
        Vector3 velocity = body.linearVelocity;
        body.linearVelocity = new Vector3(velocity.x * .22f, velocity.y, velocity.z * .22f);
    }

    // Three ballistic arcs with the same gravity and progressively less energy.
    // The model tumbles independently of the road-contact body and camera.
    public static void FlipPose(float age, out float height, out float pitch)
    {
        float t = Mathf.Clamp(age, 0f, FlipDuration);
        float start = t < FlipLanding ? 0f : t < FirstReboundLanding ? FlipLanding : FirstReboundLanding;
        float end = t < FlipLanding ? FlipLanding : t < FirstReboundLanding ? FirstReboundLanding : FlipDuration;
        height = 20f * (t - start) * (end - t);
        float phase = (t - start) / (end - start);
        pitch = start == 0f ? -360f * phase :
            (start == FlipLanding ? 14f : -7f) * Mathf.Sin(phase * Mathf.PI);
    }
    // Read-only signals for the visual animator. Driving remains controlled by
    // the physics commands below; model movement must never write to the body.
    public float SteerInput => steerCommand;
    public float ThrottleInput => throttleCommand;
    public bool IsBoosting => !IsStunned && throttleCommand > 0.01f &&
        (boostCommand || Time.time < trackBoostUntil);
    public bool IsSliding => jumpHeld && !IsStunned &&
        Mathf.Abs(steerCommand) > 0.15f &&
        Mathf.Abs(ForwardSpeedMetersPerSecond) >= SlideMinimumSpeed;
    // Flat courses keep the Rigidbody grounded. Only the visual mesh hops.
    public float JumpHeight => jumpElapsed < 0f ? 0f :
        Mathf.Sin(Mathf.Clamp01(jumpElapsed / Mathf.Max(0.1f, JumpDurationSeconds)) *
                  Mathf.PI) * JumpVisualHeightMeters;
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
        // Keep lightweight boost and landing feedback attached to every racer,
        // including karts reconstructed from an older generated scene.
        if (GetComponent<KartRaceEffects>() == null)
            gameObject.AddComponent<KartRaceEffects>();
        body.mass = 180f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        // Course ramps use real vertical momentum; keep only the pitch/roll
        // constraints so the arcade steering stays readable in the air.
        body.useGravity = true;
        body.constraints &= ~RigidbodyConstraints.FreezePositionY;
        body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        // Gravity made the default road/kart friction cancel much of the
        // scripted drive acceleration. The motor already supplies grip, so
        // contact friction should not act as an extra brake on flat roads or
        // ramp approaches.
        Collider kartCollider = GetComponent<Collider>();
        if (kartCollider != null)
        {
            roadContactMaterial = new PhysicsMaterial("Kart Road Contact");
            roadContactMaterial.dynamicFriction = 0f;
            roadContactMaterial.staticFriction = 0f;
            roadContactMaterial.frictionCombine = PhysicsMaterialCombine.Minimum;
            roadContactMaterial.bounciness = 0f;
            kartCollider.material = roadContactMaterial;
        }
    }

    /// <summary>Call every physics tick. Steer is -1..1; throttle and brake are 0..1.</summary>
    public void SetCommand(float steer, float throttle, float brake, bool boost,
        bool reverse = false)
    {
        steerCommand = Mathf.Clamp(steer, -1f, 1f);
        throttleCommand = Mathf.Clamp01(throttle);
        brakeCommand = Mathf.Clamp01(brake);
        boostCommand = boost;
        reverseCommand = reverse;
    }

    public void SetJumpHeld(bool held)
    {
        bool canJump = held && !IsStunned;
        if (canJump && !jumpHeld && jumpElapsed < 0f && jumpCooldown <= 0f)
            jumpElapsed = 0f;
        jumpHeld = canJump;
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        if (stunRemaining > 0f) stunRemaining = Mathf.Max(0f, stunRemaining - dt);
        if (jumpCooldown > 0f) jumpCooldown = Mathf.Max(0f, jumpCooldown - dt);
        if (jumpElapsed >= 0f)
        {
            jumpElapsed += dt;
            if (jumpElapsed >= Mathf.Max(0.1f, JumpDurationSeconds))
            {
                jumpElapsed = -1f;
                jumpCooldown = JumpCooldownSeconds;
            }
        }
        Vector3 velocity = body.linearVelocity;
        if (releaseHeading)
        {
            body.rotation = flipHeading;
            body.angularVelocity = Vector3.zero;
            if (IsFlipping)
            {
                Vector3 drift = Vector3.MoveTowards(new Vector3(velocity.x, 0f, velocity.z),
                    Vector3.zero, BrakeDeceleration * dt);
                body.linearVelocity = drift + Vector3.up * velocity.y;
                body.AddForce(Vector3.down * AdditionalGravity, ForceMode.Acceleration);
                return;
            }
            if (!yawWasFrozen) body.constraints &= ~RigidbodyConstraints.FreezeRotationY;
            releaseHeading = false;
        }
        float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
        float forwardSpeed = Vector3.Dot(velocity, transform.forward);
        float speedFraction = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / Mathf.Max(TopSpeed, 0.01f));
        float turnRate = stunRemaining > 0f ? 0f :
            Mathf.Lerp(TurnRateAtRest, TurnRateAtSpeed, speedFraction) *
            Mathf.Max(0f, ItemSteeringMultiplier);
        bool poweredSpin = IsBoosting && Mathf.Abs(ItemSpinDegreesPerSecond) > 1f && brakeCommand <= .01f;
        bool sliding = IsSliding && !poweredSpin;
        if (sliding && !wasSliding) slideEntrySpeed = horizontalSpeed;
        wasSliding = sliding;
        if (sliding) turnRate *= SlideTurnMultiplier;
        float reverseSteering = forwardSpeed < -0.3f ? -1f : 1f;
        // Wall and kart contacts must not leave a persistent yaw spin. Player
        // steering is the authority for rotation in this arcade controller.
        body.angularVelocity = Vector3.zero;
        Quaternion nextRotation = body.rotation *
            Quaternion.Euler(0f,
                (steerCommand * turnRate * reverseSteering +
                 ItemSpinDegreesPerSecond * (poweredSpin ? .82f : 1f)) * dt, 0f);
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
            targetSpeed = reverseCommand ? -ReverseSpeed * brakeCommand : 0f;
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

        targetSpeed = Mathf.Clamp(targetSpeed, -MaximumHorizontalSpeed, MaximumHorizontalSpeed);
        if (poweredSpin) changeRate *= 1.65f;
        if (OffTrack && targetSpeed > 0f)
            targetSpeed = Mathf.Max(targetSpeed * .5f, targetSpeed - OffTrackPenalty);
        if (sliding && targetSpeed > 0f)
            targetSpeed = Mathf.Min(targetSpeed,
                slideEntrySpeed * SlideSpeedRetention);
        // In a powered spin redirect the existing momentum along the arc
        // instead of losing it to lateral friction on every physics tick.
        if (poweredSpin) forwardSpeed = Mathf.Max(0f, horizontalSpeed);
        float nextSpeed = Mathf.MoveTowards(forwardSpeed, targetSpeed, changeRate * dt);
        Vector3 nextForward = nextRotation * Vector3.forward;
        // Keep a portion of momentum along the previous heading when turning.
        // Measuring sideways velocity against the new heading makes the held
        // jump button produce a real, wider slide instead of only a visual lean.
        Vector3 lateralVelocity = velocity - nextForward *
            Vector3.Dot(velocity, nextForward) - Vector3.up * velocity.y;
        lateralVelocity = Vector3.MoveTowards(lateralVelocity, Vector3.zero,
            LateralGrip * (sliding ? SlideGripFraction : 1f) * dt);
        // A slide trades speed for rotation. Sideways momentum must not make
        // its total horizontal speed rise while the button is held.
        if (poweredSpin) lateralVelocity = Vector3.zero;
        float horizontalLimit = sliding
            ? Mathf.Min(MaximumHorizontalSpeed, horizontalSpeed)
            : MaximumHorizontalSpeed;
        Vector3 horizontalVelocity = Vector3.ClampMagnitude(
            nextForward * nextSpeed + lateralVelocity, horizontalLimit);
        body.linearVelocity = horizontalVelocity + Vector3.up * velocity.y;
        // Shorten physical ramp arcs, with a stronger pull through the descent.
        // Fade near zero vertical speed to leave flat-road contact unchanged.
        // The visual jump and weapon flips retain their own timings.
        float pull = velocity.y > 0f ? 7f : 18f;
        float rampGravity = pull * Mathf.Clamp01(Mathf.Abs(velocity.y) / 0.5f);
        body.AddForce(Vector3.down * (AdditionalGravity + rampGravity), ForceMode.Acceleration);
    }

    private void OnDestroy()
    {
        if (roadContactMaterial != null) Destroy(roadContactMaterial);
    }
}
