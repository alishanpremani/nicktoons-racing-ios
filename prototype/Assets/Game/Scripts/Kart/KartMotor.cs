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
    private float turboDisabledUntil;
    private float spinBounceUntil;
    public bool TurboDisabled => Time.time < turboDisabledUntil;

    public void DisableTurbo(float seconds)
    {
        turboDisabledUntil = Mathf.Max(turboDisabledUntil, Time.time + seconds);
        trackBoostUntil = 0f;
        boostCommand = false;
        CancelDrift();
    }

    // Queue one physical hop. If the kart is on a ramp, wait until its
    // wheels touch down instead of adding a second launch in midair.
    public void BounceDuringSpin(float duration)
    {
        spinBounceUntil = Time.time + duration;
        jumpElapsed = -1f;
    }

    private float trackBoostMultiplier = 1f;
    private bool jumpHeld;
    private float jumpElapsed = -1f;
    private float jumpCooldown;
    private BoostReserve reserve;
    private const float DriftTierSeconds = .6f;
    private const float DriftSpeedFloor = 8f;
    private const float SteeringGrace = .16f;
    private double lastFloorContact = double.NegativeInfinity;
    private float lastBump = -1f;
    private float lastTouchdown = -1f;
    private float touchdownStrength;
    private KartRaceEffects raceEffects;
    // Ignore isolated gaps in mesh contact and the initial spawn drop.
    public bool IsAirborne => !double.IsNegativeInfinity(lastFloorContact) &&
        Time.fixedTimeAsDouble - lastFloorContact > .045;
    public float VerticalSpeed => body ? body.linearVelocity.y : 0f;
    public float SuspensionCompression
    {
        get
        {
            float age = Time.time - lastTouchdown;
            return age < .48f ? touchdownStrength * Mathf.Sin(26f * age) * Mathf.Exp(-7f * age) : 0f;
        }
    }
    private float driftSeconds;
    private float neutralSeconds;
    private float slideDirection;
    private float slideEntrySpeed;
    private float burstDuration;

    public bool IsSliding { get; private set; }
    public float DriftProgress => driftSeconds / (3f * DriftTierSeconds);
    public int DriftLevel => Mathf.Min(3, Mathf.FloorToInt((driftSeconds + .0001f) / DriftTierSeconds));
    public int DriftTurboLevel { get; private set; }
    public float DriftTurboRemaining { get; private set; }
    public float DriftTurboFraction => burstDuration > 0f ? DriftTurboRemaining / burstDuration : 0f;

    public float SpeedMetersPerSecond => body == null ? 0f :
        new Vector2(body.linearVelocity.x, body.linearVelocity.z).magnitude;
    // Moving weapons stay 5 mph faster than this kart's boosted speed ceiling.
    public float ProjectileSpeedMetersPerSecond => MaximumHorizontalSpeed + 2.2352f;
    public float ForwardSpeedMetersPerSecond => body == null ? 0f :
        Vector3.Dot(body.linearVelocity, transform.forward);
    public KartPace Pace { get; set; }
    public float LaunchAcceleration { get; set; } = 1f;
    public bool PineapplePower { get; set; }
    public float PineappleBonus => PineapplePower ? 3f * .44704f : 0f;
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
        jumpHeld = false;
        CancelDrift();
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
    public bool IsBoosting => !TurboDisabled && !IsStunned && throttleCommand > 0.01f &&
        (boostCommand || DriftTurboLevel > 0 || Time.time < trackBoostUntil || (Pace && Pace.SpeedFactor > 1f));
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
        if (stunSeconds > 0f)
        {
            LastHitTime = Time.time;
            CancelDrift();
        }
    }

    public void NotifyItemUsed()
    {
        LastItemUseTime = Time.time;
    }

    public void ApplyTrackBoost(float multiplier, float durationSeconds)
    {
        if (TurboDisabled) return;
        trackBoostMultiplier = Mathf.Max(Time.time < trackBoostUntil ? trackBoostMultiplier : 1f, multiplier);
        trackBoostUntil = Mathf.Max(trackBoostUntil, Time.time + Mathf.Max(0f, durationSeconds));
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        // Keep lightweight boost and landing feedback attached to every racer,
        // including karts reconstructed from an older generated scene.
        raceEffects = GetComponent<KartRaceEffects>();
        if (!raceEffects) raceEffects = gameObject.AddComponent<KartRaceEffects>();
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
        boostCommand = boost && !TurboDisabled;
        reverseCommand = reverse;
    }

    public void SetJumpHeld(bool held)
    {
        bool canJump = held && !IsStunned;
        if (canJump && !jumpHeld && jumpElapsed < 0f && jumpCooldown <= 0f)
            jumpElapsed = 0f;
        jumpHeld = canJump;
    }

    private void OnCollisionEnter(Collision collision) => ResolveContact(collision, true);
    private void OnCollisionStay(Collision collision) => ResolveContact(collision, false);

    private void ResolveContact(Collision collision, bool entering)
    {
        var other = collision.rigidbody;
        if (other && (!entering || !other.TryGetComponent<KartMotor>(out _))) return;
        // Select one lateral contact per manifold. A road seam, projectile,
        // wheel landing or kart touching the roof should never trigger a shove.
        ContactPoint side = default;
        float approach = -1f;
        for (int i = 0; i < collision.contactCount; i++)
        {
            var point = collision.GetContact(i);
            if (point.normal.y > .65f && !other)
            {
                if (IsAirborne && Mathf.Abs(collision.relativeVelocity.y) > 1.5f)
                {
                    lastTouchdown = Time.time;
                    touchdownStrength = Mathf.Clamp01(Mathf.Abs(collision.relativeVelocity.y) / 6f);
                }
                lastFloorContact = Time.fixedTimeAsDouble;
                continue;
            }
            if (Mathf.Abs(point.normal.y) > .28f) continue;
            float speed = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, point.normal));
            if (speed <= approach) continue;
            side = point;
            approach = speed;
        }
        if (approach < 0f || IsFlipping) return;
        Vector3 outward = Vector3.ProjectOnPlane(side.normal, Vector3.up).normalized;
        if (!other && raceEffects && (approach > 3f || SpeedMetersPerSecond > 6f))
            raceEffects.Scrape(side.point, outward, body.linearVelocity);
        if (!entering || approach < 1.5f || Time.time - lastBump < .12f) return;

        // PhysX already removes inward motion. Restore only a fraction of
        // approach speed as separation, weighted by the other kart's mass.
        // Each controller handles its own half, never writing to the other.
        float separation = other ? Mathf.Min(6f, .48f * approach) : Mathf.Min(4.5f, .26f * approach);
        Vector3 relative = other ? body.linearVelocity - other.linearVelocity : body.linearVelocity;
        float rebound = separation - Mathf.Max(0f, Vector3.Dot(relative, outward));
        if (other) rebound *= other.mass / (body.mass + other.mass);
        if (rebound <= 0f) return;
        lastBump = Time.time;
        ClearSlide();
        body.AddForce(outward * rebound, ForceMode.VelocityChange);
    }

    private void ClearSlide()
    {
        IsSliding = false;
        neutralSeconds = driftSeconds = 0f;
    }

    private void CancelDrift()
    {
        ClearSlide();
        DriftTurboLevel = 0;
        DriftTurboRemaining = 0f;
    }

    private void UpdateDrift(float dt, float forward, float speed)
    {
        if (IsStunned || OffTrack || reverseCommand || brakeCommand > .01f ||
            throttleCommand <= .01f || Mathf.Abs(ItemSpinDegreesPerSecond) > 1f)
        {
            CancelDrift();
            return;
        }
        DriftTurboRemaining = Mathf.Max(0f, DriftTurboRemaining - dt);
        if (DriftTurboRemaining == 0f) DriftTurboLevel = 0;
        if (forward < Mathf.Max(DriftSpeedFloor, SlideMinimumSpeed) ||
            Time.fixedTimeAsDouble - lastFloorContact > dt * 1.5)
        {
            ClearSlide();
            return;
        }
        if (!jumpHeld)
        {
            if (!TurboDisabled && DriftLevel > 0)
            {
                DriftTurboLevel = DriftLevel;
                DriftTurboRemaining = burstDuration = .4f + .35f * (DriftLevel - 1);
                if (!reserve) reserve = GetComponent<BoostReserve>();
                if (reserve) reserve.BankDrift(.5f * DriftLevel);
            }
            ClearSlide();
            return;
        }

        float steering = Mathf.Abs(steerCommand);
        if (steering < .25f)
        {
            // Forgive a brief centering of the stick, but do not build charge.
            IsSliding = false;
            neutralSeconds += dt;
            if (neutralSeconds > SteeringGrace) ClearSlide();
            return;
        }
        if (driftSeconds == 0f || Mathf.Sign(steerCommand) != slideDirection)
        {
            CancelDrift();
            slideDirection = Mathf.Sign(steerCommand);
            slideEntrySpeed = speed;
        }
        neutralSeconds = 0f;
        IsSliding = true;
        float rate = Mathf.Lerp(.5f, 1f, Mathf.InverseLerp(.25f, .85f, steering));
        driftSeconds = Mathf.Min(3f * DriftTierSeconds, driftSeconds + dt * rate);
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
        if (Time.time < spinBounceUntil && Time.fixedTimeAsDouble - lastFloorContact <= dt * 1.5 &&
            velocity.y <= .5f)
        {
            spinBounceUntil = 0f;
            // About half a metre of lift at normal kart gravity. The existing
            // gravity, ground collider and landing effects handle the return.
            body.AddForce(Vector3.up * (5.2f - velocity.y), ForceMode.VelocityChange);
        }
        float horizontalSpeed = new Vector2(velocity.x, velocity.z).magnitude;
        float forwardSpeed = Vector3.Dot(velocity, transform.forward);
        float speedFraction = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / Mathf.Max(TopSpeed, 0.01f));
        float turnRate = stunRemaining > 0f ? 0f :
            Mathf.Lerp(TurnRateAtRest, TurnRateAtSpeed, speedFraction) *
            Mathf.Max(0f, ItemSteeringMultiplier);
        bool airborne = IsAirborne;
        if (airborne) turnRate *= .32f;
        UpdateDrift(dt, forwardSpeed, horizontalSpeed);
        bool poweredSpin = IsBoosting && Mathf.Abs(ItemSpinDegreesPerSecond) > 1f && brakeCommand <= .01f;
        float slideBlend = Mathf.SmoothStep(0f, 1f, driftSeconds / .32f);
        if (IsSliding) turnRate *= Mathf.Lerp(1f, SlideTurnMultiplier, slideBlend);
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
            if (Pace) padBoost = Mathf.Max(padBoost, Pace.SpeedFactor);
            float turbo = boostCommand ? BoostSpeedMultiplier :
                Mathf.Lerp(1f, BoostSpeedMultiplier, DriftTurboLevel / 3f);
            // Fruit is an additive 3 mph, never multiplied by shield or turbo.
            float modifiers = Mathf.Max(.1f, ItemTopSpeedMultiplier);
            targetSpeed = (TopSpeed * modifiers * padBoost * turbo +
                PineappleBonus * Mathf.Min(1f, modifiers)) * throttleCommand;
            changeRate = Acceleration * turbo * LaunchAcceleration;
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
        // In a powered spin redirect the existing momentum along the arc
        // instead of losing it to lateral friction on every physics tick.
        Vector3 nextForward = nextRotation * Vector3.forward;
        Vector3 horizontalVelocity;
        if (airborne && Mathf.Abs(ItemSpinDegreesPerSecond) < 1f)
        {
            // Carry momentum from the launch instead of forcing the tyres to
            // grip empty space. Allow a small midair correction at equal speed.
            float yaw = steerCommand * turnRate * reverseSteering * dt * .4f;
            horizontalVelocity = Quaternion.AngleAxis(yaw, Vector3.up) *
                new Vector3(velocity.x, 0f, velocity.z);
        }
        else if (IsSliding)
        {
            // Let the nose turn ahead of the trajectory without adding speed
            // through the lateral component. Grip limits the tail's swing.
            float maxSlip = (1f - SlideGripFraction) * 30f;
            float slip = -steerCommand * slideBlend * maxSlip;
            float retained = Mathf.Lerp(1f, SlideSpeedRetention, slideBlend);
            float cap = Mathf.Min(horizontalSpeed, slideEntrySpeed * retained);
            float speed = Mathf.MoveTowards(horizontalSpeed, Mathf.Min(targetSpeed, cap), changeRate * dt);
            horizontalVelocity = Quaternion.Euler(0f, slip, 0f) * nextForward * speed;
        }
        else
        {
            // Restore grip progressively. A drift exit keeps its sideways
            // momentum until the tyres have pulled the kart back in line.
            if (poweredSpin) forwardSpeed = horizontalSpeed;
            float nextSpeed = Mathf.MoveTowards(forwardSpeed, targetSpeed, changeRate * dt);
            Vector3 lateral = velocity - nextForward * Vector3.Dot(velocity, nextForward) - Vector3.up * velocity.y;
            float grip = LateralGrip * Mathf.Lerp(.12f, 1f, (Time.time - lastBump) / .18f);
            lateral = Vector3.MoveTowards(lateral, Vector3.zero, grip * dt);
            horizontalVelocity = nextForward * nextSpeed + (poweredSpin ? Vector3.zero : lateral);
        }
        horizontalVelocity = Vector3.ClampMagnitude(horizontalVelocity, MaximumHorizontalSpeed);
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
