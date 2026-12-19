using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Animates only the mesh hierarchy. KartMotor remains the sole authority for
/// speed, heading and collisions. It also follows racer art swapped in the menu.
/// </summary>
public sealed class KartVisualAnimator : MonoBehaviour
{
    private const float WheelRadius = 0.23f;
    private const float HitDuration = 0.7f;
    private const float ItemDuration = 0.38f;
    [Range(0f, 0.05f)] public float RunningVibrationMeters = 0.018f;

    private KartMotor motor;
    private ItemHolder itemHolder;
    private RacerProgress progress;
    private RacerVisualIdentity identity;
    private Transform visual;
    private Transform driver;
    private Transform[] wheels;
    private Transform steeringWheel;
    private Quaternion steeringWheelRestRotation;
    private Accent[] accents = new Accent[0];
    private Quaternion[] wheelRestRotations;
    private Vector3[] wheelRestPositions;
    private Vector3 visualRestPosition;
    private Quaternion visualRestRotation;
    private Vector3 driverRestPosition;
    private Quaternion driverRestRotation;
    private Vector3 driverRestScale;
    private float wheelAngle;
    private float vibrationPhase;
    private float visualSteer;
    private float visualSpeedRatio;
    private float visualBoost;
    private float accelerationLean;
    private float previousSpeed;
    private float previousJumpHeight;
    private float landingCompression;
    private bool motionInitialized;
    private Transform effectsRoot;
    private Transform[] boostFlames;
    private Transform[] boostStreaks;
    private Transform itemFlash;
    private Transform[] itemRays;
    private Transform[] itemPuffs;
    private Transform[] finishSparkles;
    private Transform[] sadDrops;
    private Transform[] hazardParticles;
    private Transform[] driftPuffs;
    private Material boostMaterial;
    private Material boostCoreMaterial;
    private Material boostSparkMaterial;
    private Mesh boostFlameMesh;
    private Material flashMaterial;
    private Material finishGoldMaterial;
    private Material sadBlueMaterial;
    private Material hazardMaterial;
    private Material driftMaterial;
    private float finishStartedAt = -1f;
    private int recordedFinishPlace;

    private struct Accent
    {
        public Transform Part;
        public Vector3 RestPosition;
        public Quaternion RestRotation;
        public Vector3 RestScale;
        public float Reach;
        public float Side;
        public float Phase;
        public byte Motion; // 1: soft detail, 2: arm/hand, 3: paired head
    }

    private void Awake()
    {
        // Stagger the six karts so their engine vibration does not synchronize.
        vibrationPhase = Mathf.Abs(GetInstanceID() % 97) * 0.19f;
        motor = GetComponent<KartMotor>();
        itemHolder = GetComponent<ItemHolder>();
        progress = GetComponent<RacerProgress>();
        identity = GetComponent<RacerVisualIdentity>();
    }

    private void LateUpdate()
    {
        // RacerVisualFactory creates art before the bootstrap adds the motor,
        // progress and rigidbody. Resolve them after scene assembly so this
        // visual-only component cannot create duplicate physics components.
        if (motor == null) motor = GetComponent<KartMotor>();
        if (itemHolder == null) itemHolder = GetComponent<ItemHolder>();
        if (progress == null) progress = GetComponent<RacerProgress>();
        if (identity == null) identity = GetComponent<RacerVisualIdentity>();
        if (motor == null || identity == null || identity.VisualRoot == null)
            return;
        if (visual != identity.VisualRoot) BindVisual(identity.VisualRoot);
        if (visual == null) return;

        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        float speed = motor.ForwardSpeedMetersPerSecond;
        float speedRatio = Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(1f, motor.TopSpeed));
        float steer = motor.SteerInput;
        if (!motionInitialized)
        {
            previousSpeed = speed;
            visualSpeedRatio = speedRatio;
            motionInitialized = true;
        }
        // Touch steering changes instantly for the motor. Ease only the art so
        // the chassis, driver and wheels do not snap between two poses.
        float steeringResponse = 1f - Mathf.Exp(-dt * 10f);
        float suspensionResponse = 1f - Mathf.Exp(-dt * 7f);
        visualSteer = Mathf.Lerp(visualSteer, steer, steeringResponse);
        visualSpeedRatio = Mathf.Lerp(visualSpeedRatio, speedRatio,
            suspensionResponse);
        visualBoost = Mathf.Lerp(visualBoost, motor.IsBoosting ? 1f : 0f,
            1f - Mathf.Exp(-dt * 12f));
        float acceleration = dt > 0.001f ? (speed - previousSpeed) / dt : 0f;
        previousSpeed = speed;
        accelerationLean = Mathf.Lerp(accelerationLean,
            Mathf.Clamp(acceleration / 18f, -1f, 1f),
            1f - Mathf.Exp(-dt * 5f));
        float slideWeight = motor.IsSliding ? visualSpeedRatio : 0f;
        bool racing = progress != null && progress.Director != null &&
            progress.Director.RaceMotionActive;
        bool finished = progress != null && progress.Finished;
        float clock = Time.time;
        bool rankedPlayerFinish = finished && progress.IsPlayer &&
            progress.Director != null && progress.Director.Mode != RaceMode.TimeTrial;
        if (rankedPlayerFinish && finishStartedAt < 0f)
        {
            finishStartedAt = clock;
            recordedFinishPlace = progress.Director.PlayerFinishPlace > 0
                ? progress.Director.PlayerFinishPlace : progress.Director.GetPlace(progress);
        }
        else if (!finished)
        {
            finishStartedAt = -1f;
            recordedFinishPlace = 0;
        }
        float finishAge = finishStartedAt < 0f ? 0f : clock - finishStartedAt;
        float finishBlend = rankedPlayerFinish ? Mathf.Clamp01(finishAge / 0.28f) : 0f;
        bool podium = rankedPlayerFinish && recordedFinishPlace <= 3;
        bool disappointed = rankedPlayerFinish && recordedFinishPlace >= 4;
        float celebration = podium ? Mathf.Sin(finishAge * 9f) * finishBlend : 0f;
        float disappointment = disappointed ? finishBlend : 0f;
        float hitAge = clock - motor.LastHitTime;
        float itemAge = clock - motor.LastItemUseTime;
        float hitWeight = motor.LastHitTime > 0f && hitAge >= 0f && hitAge < HitDuration
            ? 1f - hitAge / HitDuration : 0f;
        float itemWeight = motor.LastItemUseTime > 0f && itemAge >= 0f && itemAge < ItemDuration
            ? Mathf.Sin(itemAge / ItemDuration * Mathf.PI) : 0f;
        HeldItemKind lastItem = itemHolder != null ? itemHolder.LastUsedItemKind : HeldItemKind.None;
        HeldItemKind hazard = itemHolder == null ? HeldItemKind.None : itemHolder.ActiveStatus;
        float hazardRemaining = itemHolder == null ? 0f : itemHolder.StatusRemaining;
        if (hazard == HeldItemKind.None && itemHolder != null &&
            itemHolder.SlowRemaining > 0f)
        {
            hazard = HeldItemKind.Powder;
            hazardRemaining = itemHolder.SlowRemaining;
        }
        bool placedHazard = IsRearHazard(hazard) && hazardRemaining > 0f;
        float hazardWeight = placedHazard ? Mathf.Clamp01(hazardRemaining / 0.38f) : 0f;

        wheelAngle = Mathf.Repeat(wheelAngle + speed / WheelRadius * Mathf.Rad2Deg * dt, 360f);
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] == null) continue;
            bool front = wheelRestPositions[i].z > 0f;
            float frontSteer = front ? visualSteer * 21f : 0f;
            wheels[i].localRotation = Quaternion.Euler(0f, frontSteer, 0f) *
                wheelRestRotations[i] * Quaternion.Euler(0f, wheelAngle, 0f);
            // The four tires react a little out of phase. This creates an
            // axle/suspension read without moving any colliders or the motor.
            float roadPulse = racing && speedRatio > 0.03f ?
                Mathf.Sin(clock * (17f + visualSpeedRatio * 13f) +
                    (front ? 0f : 1.45f) + (wheelRestPositions[i].x < 0f ? 0f : 0.7f)) *
                visualSpeedRatio * 0.022f : 0f;
            float skid = placedHazard && hazard == HeldItemKind.GrittyLitter ?
                Mathf.Sin(clock * 25f + i * 1.9f) * 0.045f * hazardWeight : 0f;
            wheels[i].localPosition = wheelRestPositions[i] +
                Vector3.up * (roadPulse - landingCompression * 0.024f) +
                Vector3.right * skid;
        }

        float bounce = racing ? Mathf.Sin(clock * (13f + speedRatio * 7f)) *
            (0.006f + speedRatio * 0.018f) : 0f;
        // The chassis and driver can shake while moving without touching the
        // Rigidbody or camera. Two close frequencies avoid a mechanical loop.
        float vibrationStrength = racing ? Mathf.SmoothStep(0f, 1f, visualSpeedRatio) *
            (1f + visualBoost * 0.2f) : 0f;
        float vibrationVertical = Mathf.Sin(clock * (24f + visualSpeedRatio * 8f) +
            vibrationPhase) * 0.65f +
            Mathf.Sin(clock * (36f + visualSpeedRatio * 12f) + vibrationPhase * 1.7f) * 0.35f;
        float vibrationLateral = Mathf.Sin(clock * (21f + visualSpeedRatio * 8f) +
            vibrationPhase * 2.1f);
        float vibration = RunningVibrationMeters * vibrationStrength;
        float jumpHeight = motor.JumpHeight;
        if (previousJumpHeight > 0.03f && jumpHeight <= 0.002f)
            landingCompression = 1f;
        previousJumpHeight = jumpHeight;
        landingCompression *= Mathf.Exp(-dt * 11f);
        float boostLift = visualBoost * 0.065f;
        UpdateEffects(visualBoost, itemAge, lastItem, clock);
        UpdateDriftEffects(racing && motor.IsSliding, clock);
        UpdateHazardEffects(hazard, hazardWeight, clock);
        UpdateFinishEffects(podium, disappointed, finishAge);
        float hitShake = hitWeight * Mathf.Sin(hitAge * 41f) * 8f;
        float hazardRoll = hazard == HeldItemKind.Trashcan ?
            Mathf.Sin(clock * 18f) * 4.8f * hazardWeight :
            hazard == HeldItemKind.GrittyLitter ?
                Mathf.Sin(clock * 13f) * 6.5f * hazardWeight :
            hazard == HeldItemKind.Goooze ?
                Mathf.Sin(clock * 8f) * 3.6f * hazardWeight :
            hazard == HeldItemKind.Powder ?
                Mathf.Sin(clock * 20f) * 2.8f * hazardWeight : 0f;
        float hazardBounce = hazard == HeldItemKind.Trashcan ?
            Mathf.Abs(Mathf.Sin(clock * 13f)) * 0.07f * hazardWeight :
            hazard == HeldItemKind.Goooze ?
                Mathf.Sin(clock * 7f) * 0.045f * hazardWeight : 0f;
        visual.localPosition = visualRestPosition +
            new Vector3(vibrationLateral * vibration * 0.65f,
                bounce + boostLift + jumpHeight - landingCompression * 0.045f +
                Mathf.Abs(celebration) * 0.07f - disappointment * 0.025f +
                vibrationVertical * vibration + hazardBounce, 0f);
        visual.localRotation = visualRestRotation * Quaternion.Euler(
            -visualSpeedRatio * 1.5f - visualBoost * 3.5f +
            accelerationLean * 1.6f + landingCompression * 2.5f +
            disappointment * 2f - Mathf.Abs(celebration) * 2f +
            vibrationVertical * vibrationStrength * 0.55f +
            (hazard == HeldItemKind.Trashcan ? 4.5f * hazardWeight : 0f),
            0f, -visualSteer * visualSpeedRatio * (3.5f + slideWeight * 7f) + hitShake +
            vibrationLateral * vibrationStrength * 0.65f + hazardRoll +
            (motor.IsSliding ? -visualSteer * 3.5f : 0f));

        if (driver == null) return;
        bool firedBackward = itemHolder != null && itemHolder.LastUsedItemBackward;
        // Each item gets a different whole-driver gesture. These blockout
        // characters have no rigged arms yet, so the driver body carries the
        // readable release motion without changing kart physics.
        float firingPitch = lastItem == HeldItemKind.Coconut ? -31f :
            lastItem == HeldItemKind.Bubble ? 15f :
            lastItem == HeldItemKind.Jellyfish ? -10f :
            lastItem == HeldItemKind.Crouton ? -25f :
            IsRearHazard(lastItem) ? 27f :
            lastItem == HeldItemKind.CameraFlash || lastItem == HeldItemKind.Stumpy
                ? -22f : -9f;
        float firingYaw = lastItem == HeldItemKind.Jellyfish ? -28f :
            IsRearHazard(lastItem) ? 34f :
            lastItem == HeldItemKind.Shield ? 0f : 10f;
        float firingRoll = lastItem == HeldItemKind.Coconut ? 10f :
            lastItem == HeldItemKind.Bubble ? -8f :
            lastItem == HeldItemKind.Jellyfish ? 19f :
            IsRearHazard(lastItem) ? -17f : 0f;
        if (firedBackward && (lastItem == HeldItemKind.Coconut ||
                              lastItem == HeldItemKind.Bubble))
            firingYaw = 105f;
        float itemBob = lastItem == HeldItemKind.Jellyfish ||
            lastItem == HeldItemKind.Stumpy ? 0.14f :
            lastItem == HeldItemKind.Shield ? 0.18f :
            IsRearHazard(lastItem) ? -0.05f : 0.07f;
        driver.localPosition = driverRestPosition +
            new Vector3(-visualSteer * visualSpeedRatio * 0.045f,
                bounce * 0.7f + Mathf.Abs(celebration) * 0.16f -
                disappointment * 0.14f + itemWeight * itemBob +
                vibrationVertical * vibration * 0.3f -
                landingCompression * 0.045f,
                accelerationLean * 0.025f);
        driver.localRotation = driverRestRotation * Quaternion.Euler(
            itemWeight * firingPitch - visualBoost * 3f -
            accelerationLean * 3f + landingCompression * 4f +
            (podium ? -13f * finishBlend - celebration * 7f : 0f) +
            disappointment * 26f +
            (hazard == HeldItemKind.Trashcan ? 13f * hazardWeight :
             hazard == HeldItemKind.Powder ? 8f * hazardWeight : 0f) +
            vibrationVertical * vibrationStrength * 0.5f,
            itemWeight * firingYaw + (podium ? celebration * 7f : 0f),
            -visualSteer * visualSpeedRatio * (10f + slideWeight * 8f) +
            itemWeight * firingRoll + hitShake * 1.1f + hazardRoll * 1.3f +
            (podium ? celebration * 14f : 0f) +
            (disappointed ? Mathf.Sin(finishAge * 2.5f) * 2f : 0f));
        // Tiny squash and recovery make landings and impacts visible without
        // changing the silhouette so much that character details detach.
        float squash = landingCompression * 0.035f + hitWeight * 0.018f;
        driver.localScale = Vector3.Scale(driverRestScale,
            new Vector3(1f + squash * 0.55f, 1f - squash,
                1f + squash * 0.3f));
        PoseSteering(visualSteer);
        UpdateAccents(clock, visualSpeedRatio, visualSteer, hitWeight,
            itemWeight, celebration, disappointment);
    }

    private void PoseSteering(float input)
    {
        if (steeringWheel != null)
            steeringWheel.localRotation = steeringWheelRestRotation *
                Quaternion.Euler(0f, 0f, -input * 42f);
    }

#if UNITY_EDITOR
    public void PreviewSteering(Transform root, float input)
    {
        driver = root.Find("Driver Visual");
        if (!steeringWheel)
        {
            steeringWheel = root.Find("Kart Visual/Steering Wheel Rim");
            steeringWheelRestRotation = steeringWheel.localRotation;
            driverRestPosition = driver.localPosition;
            driverRestRotation = driver.localRotation;
            driverRestScale = driver.localScale;
            BindAccents();
        }
        PoseSteering(input);
        UpdateAccents(0,1,input,0,0,0,0);
        int count = 0;
        foreach (var grip in accents)
        {
            if (grip.Motion != 4) continue;
            var palm = grip.Part.Find("Palm anchor");
            var expected = steeringWheel.TransformPoint(Vector3.right * (.25f * grip.Side));
            if (Vector3.Distance(palm.position, expected) > .003f)
                throw new System.InvalidOperationException("Grip outside steering rim");
            count++;
        }
        if (count != 2) throw new System.InvalidOperationException("Expected two wheel grips");
    }
#endif

    private void BindVisual(Transform root)
    {
        RestoreVisual();
        if (effectsRoot != null) Destroy(effectsRoot.gameObject);
        visual = root;
        visualRestPosition = root.localPosition;
        visualRestRotation = root.localRotation;
        visualSteer = 0f;
        visualBoost = 0f;
        accelerationLean = 0f;
        landingCompression = 0f;
        previousJumpHeight = 0f;
        motionInitialized = false;
        driver = root.Find("Driver Visual");
        if (driver != null)
        {
            driverRestPosition = driver.localPosition;
            driverRestRotation = driver.localRotation;
            driverRestScale = driver.localScale;
        }
        BindAccents();
        Transform kart = root.Find("Kart Visual");
        if (kart == null)
        {
            wheels = new Transform[0];
            wheelRestRotations = new Quaternion[0];
            wheelRestPositions = new Vector3[0];
            steeringWheel = null;
            return;
        }
        steeringWheel = kart.Find("Steering Wheel Rim");
        if (steeringWheel != null)
            steeringWheelRestRotation = steeringWheel.localRotation;
        Transform[] descendants = kart.GetComponentsInChildren<Transform>(true);
        int count = 0;
        foreach (Transform part in descendants)
            if (part.name == "Wheel") count++;
        wheels = new Transform[count];
        wheelRestRotations = new Quaternion[count];
        wheelRestPositions = new Vector3[count];
        int index = 0;
        foreach (Transform part in descendants)
        {
            if (part.name != "Wheel") continue;
            wheels[index] = part;
            wheelRestRotations[index] = part.localRotation;
            wheelRestPositions[index] = part.localPosition;
            index++;
        }
        wheelAngle = 0f;
        CreateEffects(root);
    }

    private void BindAccents()
    {
        if (driver == null)
        {
            accents = new Accent[0];
            return;
        }
        List<Accent> found = new List<Accent>();
        foreach (Transform part in driver.GetComponentsInChildren<Transform>(true))
        {
            if (part.parent != driver && (part.name.Contains("Arm") || part.name.Contains("Hand"))) continue;
            byte motion = AccentMotion(part.name);
            if (motion == 0) continue;
            found.Add(new Accent
            {
                Part = part,
                RestPosition = part.localPosition,
                RestScale = part.localScale,
                Reach = motion == 4 ? part.Find("Palm anchor").localPosition.z : 0f,
                RestRotation = part.localRotation,
                Side = part.localPosition.x < -0.02f ? -1f :
                    part.localPosition.x > 0.02f ? 1f : 0f,
                Phase = found.Count * 1.29f + Mathf.Abs(GetInstanceID() % 11) * 0.37f,
                Motion = motion
            });
        }
        accents = found.ToArray();
    }

    private static byte AccentMotion(string name)
    {
        if (name == "Wheel reach") return 4;
        if (name.Contains("Pigtail") || name.Contains("Hair Wing") ||
            name.Contains("Cat Ear") || name.Contains("Beaver Ear") ||
            name.Contains("Broad Beaver Tail") || name.Contains("Ickis Huge Pointed Ear") ||
            name.Contains("Tall Pointed Star Tip") || name.Contains("Small Hair Wisp"))
            return 1;
        if (name.Contains("Arm") || name.Contains("Hand") ||
            name.Contains("Sleeve") || name.Contains("Shoulder") ||
            name.Contains("Stimpy Paw"))
            return 2;
        if (name == "Beaver Head" || name == "Cat Head" ||
            name == "Dog Head")
            return 3;
        return 0;
    }

    private void UpdateAccents(float clock, float speedRatio, float steer,
        float hitWeight, float itemWeight, float celebration,
        float disappointment)
    {
        for (int i = 0; i < accents.Length; i++)
        {
            Accent accent = accents[i];
            if (accent.Part == null) continue;
            float phase = clock * (6f + speedRatio * 3f) + accent.Phase;
            float side = accent.Side == 0f ? (i % 2 == 0 ? -1f : 1f) : accent.Side;
            if (accent.Motion == 4 && steeringWheel != null)
            {
                Vector3 target = driver.InverseTransformPoint(steeringWheel.TransformPoint(
                    Vector3.right * (side * .25f))) - accent.RestPosition;
                Vector3 rest = accent.RestRotation * Vector3.forward;
                float lift = Mathf.Max(itemWeight, Mathf.Abs(celebration));
                var aim = Quaternion.FromToRotation(rest, target) * accent.RestRotation;
                accent.Part.localRotation = Quaternion.Euler(-lift*25f,0,side*lift*18f) * aim;
                accent.Part.localScale = new Vector3(1,1,target.magnitude / accent.Reach);
            }
            else if (accent.Motion == 1)
            {
                float sway = Mathf.Sin(phase) * (1.5f + speedRatio * 5f) -
                    steer * speedRatio * 3.5f +
                    Mathf.Sin(clock * 36f + accent.Phase) * hitWeight * 8f;
                accent.Part.localRotation = accent.RestRotation *
                    Quaternion.Euler(0f, 0f, side * sway);
                accent.Part.localPosition = accent.RestPosition +
                    Vector3.up * Mathf.Sin(phase) * speedRatio * 0.013f;
            }
            else if (accent.Motion == 2)
            {
                float gesture = itemWeight * 21f +
                    Mathf.Abs(celebration) * 23f - disappointment * 7f;
                Quaternion motion = Quaternion.Euler(-itemWeight * 6f, 0f,
                    side * (gesture + steer * speedRatio * 4f));
                // Arms, sleeves, hands and shoulder caps are separate meshes.
                // Rotate their rest offsets around one shoulder point so a
                // firing or finish gesture keeps the visual joints together.
                Vector3 shoulder = new Vector3(side * 0.34f, 0.42f, -0.31f);
                accent.Part.localRotation = motion * accent.RestRotation;
                accent.Part.localPosition = shoulder +
                    motion * (accent.RestPosition - shoulder) +
                    Vector3.up * (itemWeight * 0.04f +
                        Mathf.Abs(celebration) * 0.065f);
            }
            else
            {
                accent.Part.localRotation = accent.RestRotation *
                    Quaternion.Euler(0f, side * steer * speedRatio * 3f,
                        Mathf.Sin(phase * 0.8f) * 2.2f +
                        Mathf.Sin(clock * 34f + accent.Phase) * hitWeight * 6f);
                accent.Part.localPosition = accent.RestPosition +
                    Vector3.up * Mathf.Sin(phase) * (0.006f + speedRatio * 0.016f);
            }
        }
    }

    private void CreateEffects(Transform root)
    {
        effectsRoot = new GameObject("Kart Visual Effects").transform;
        effectsRoot.SetParent(root, false);
        if (boostFlameMesh == null) boostFlameMesh = CreateFlameMesh();
        if (boostMaterial == null)
            boostMaterial = EmissiveMaterial(new Color(1f, 0.48f, 0.08f),
                new Color(1f, 0.25f, 0.015f));
        if (boostCoreMaterial == null)
            boostCoreMaterial = EmissiveMaterial(new Color(1f, 0.96f, 0.57f),
                new Color(1f, 0.78f, 0.25f));
        if (boostSparkMaterial == null)
            boostSparkMaterial = EmissiveMaterial(new Color(1f, 0.76f, 0.29f),
                new Color(0.85f, 0.38f, 0.06f));
        if (flashMaterial == null)
        {
            flashMaterial = new Material(Shader.Find("Standard"));
            flashMaterial.EnableKeyword("_EMISSION");
        }
        if (finishGoldMaterial == null)
        {
            finishGoldMaterial = new Material(Shader.Find("Standard"));
            finishGoldMaterial.color = new Color(1f, 0.78f, 0.16f);
            finishGoldMaterial.EnableKeyword("_EMISSION");
            finishGoldMaterial.SetColor("_EmissionColor", new Color(0.8f, 0.43f, 0.04f));
        }
        if (sadBlueMaterial == null)
        {
            sadBlueMaterial = new Material(Shader.Find("Standard"));
            sadBlueMaterial.color = new Color(0.32f, 0.68f, 0.97f);
            sadBlueMaterial.EnableKeyword("_EMISSION");
            sadBlueMaterial.SetColor("_EmissionColor", new Color(0.07f, 0.22f, 0.38f));
        }
        if (hazardMaterial == null)
        {
            hazardMaterial = new Material(Shader.Find("Standard"));
            hazardMaterial.EnableKeyword("_EMISSION");
        }
        if (driftMaterial == null)
        {
            driftMaterial = new Material(Shader.Find("Standard"));
            driftMaterial.color = new Color(0.78f, 0.86f, 0.88f, 0.72f);
        }
        // The reference has bright, tapering exhaust plumes rather than blue
        // exhaust balls. Keep the geometry small and shared across all parts.
        boostFlames = new Transform[4];
        boostStreaks = new Transform[4];
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? -0.52f : 0.52f;
            boostFlames[side * 2] = FlameEffect("Turbo Flame",
                new Vector3(x, -0.04f, -1.14f), boostMaterial);
            boostFlames[side * 2 + 1] = FlameEffect("Turbo Flame Core",
                new Vector3(x, -0.04f, -1.16f), boostCoreMaterial);
            for (int streak = 0; streak < 2; streak++)
                boostStreaks[side * 2 + streak] = FlameEffect(
                    "Turbo Spark", new Vector3(x, 0f, -1.7f), boostSparkMaterial);
        }
        itemFlash = Effect(PrimitiveType.Sphere, "Item Release Flash",
            new Vector3(0f, 0.40f, 1.32f), flashMaterial);
        itemRays = new Transform[4];
        itemPuffs = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            itemRays[i] = Effect(PrimitiveType.Cube, "Item Release Ray",
                Vector3.zero, flashMaterial);
            itemPuffs[i] = Effect(PrimitiveType.Sphere, "Item Release Puff",
                Vector3.zero, flashMaterial);
        }
        finishSparkles = new Transform[6];
        sadDrops = new Transform[3];
        for (int i = 0; i < finishSparkles.Length; i++)
            finishSparkles[i] = Effect(PrimitiveType.Cube, "Podium Sparkle",
                Vector3.zero, finishGoldMaterial);
        for (int i = 0; i < sadDrops.Length; i++)
            sadDrops[i] = Effect(PrimitiveType.Sphere, "Disappointed Drop",
                Vector3.zero, sadBlueMaterial);
        hazardParticles = new Transform[6];
        for (int i = 0; i < hazardParticles.Length; i++)
            hazardParticles[i] = Effect(PrimitiveType.Cube,
                "Placed Hazard Hit Particle", Vector3.zero, hazardMaterial);
        driftPuffs = new Transform[4];
        for (int i = 0; i < driftPuffs.Length; i++)
            driftPuffs[i] = Effect(PrimitiveType.Sphere, "Drift Tire Smoke",
                Vector3.zero, driftMaterial);
        HideEffects();
    }

    private Transform Effect(PrimitiveType type, string name, Vector3 position,
        Material material)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(effectsRoot, false);
        part.transform.localPosition = position;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) collider.enabled = false;
        part.GetComponent<Renderer>().sharedMaterial = material;
        return part.transform;
    }

    private Transform FlameEffect(string name, Vector3 position, Material material)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(effectsRoot, false);
        part.transform.localPosition = position;
        part.AddComponent<MeshFilter>().sharedMesh = boostFlameMesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
        return part.transform;
    }

    private static Material EmissiveMaterial(Color color, Color emission)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emission);
        return material;
    }

    private static Mesh CreateFlameMesh()
    {
        // Seven small rings give a rounded nozzle and an irregular pointed
        // tail. The same 56-vertex mesh is reused by every flame and spark.
        const int sides = 8;
        float[] depth = { 0f, -0.18f, -0.38f, -0.62f, -0.9f, -1.20f, -1.43f };
        float[] radius = { 0.09f, 0.16f, 0.18f, 0.14f, 0.105f, 0.055f, 0.004f };
        Vector3[] vertices = new Vector3[sides * depth.Length];
        int[] triangles = new int[sides * (depth.Length - 1) * 6];
        for (int ring = 0; ring < depth.Length; ring++)
        {
            for (int side = 0; side < sides; side++)
            {
                float angle = side * Mathf.PI * 2f / sides;
                float r = radius[ring] * (side % 2 == 0 ? 1f : 0.94f);
                vertices[ring * sides + side] = new Vector3(
                    Mathf.Cos(angle) * r, Mathf.Sin(angle) * r, depth[ring]);
            }
        }
        int triangle = 0;
        for (int ring = 0; ring < depth.Length - 1; ring++)
        {
            for (int side = 0; side < sides; side++)
            {
                int next = (side + 1) % sides;
                int near = ring * sides + side;
                int nearNext = ring * sides + next;
                int far = (ring + 1) * sides + side;
                int farNext = (ring + 1) * sides + next;
                triangles[triangle++] = near;
                triangles[triangle++] = far;
                triangles[triangle++] = nearNext;
                triangles[triangle++] = nearNext;
                triangles[triangle++] = far;
                triangles[triangle++] = farNext;
            }
        }
        Mesh mesh = new Mesh { name = "Turbo tapered flame" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private void UpdateEffects(float boostWeight, float itemAge,
        HeldItemKind item, float clock)
    {
        if (boostFlames == null || boostStreaks == null || itemFlash == null) return;
        bool showBoost = boostWeight > 0.02f;
        for (int i = 0; i < boostFlames.Length; i++)
        {
            boostFlames[i].gameObject.SetActive(showBoost);
            if (showBoost)
            {
                bool core = (i & 1) == 1;
                int side = i / 2;
                float pulse = 0.84f + 0.16f * Mathf.Sin(clock * 31f + side * 2.1f);
                float width = (core ? 0.58f : 1.15f) * boostWeight;
                float length = (core ? 0.78f : 1.06f) *
                    (0.85f + pulse * 0.35f) * boostWeight;
                boostFlames[i].localScale = new Vector3(width, width, length);
            }
        }
        for (int i = 0; i < boostStreaks.Length; i++)
        {
            boostStreaks[i].gameObject.SetActive(showBoost);
            if (showBoost)
            {
                float travel = Mathf.Repeat(clock * 3.8f + i * 0.29f, 1f);
                int side = i / 2;
                float x = side == 0 ? -0.52f : 0.52f;
                boostStreaks[i].localPosition = new Vector3(
                    x + (side == 0 ? -1f : 1f) * (0.08f + travel * 0.17f),
                    -0.03f + (i & 1) * 0.11f + travel * 0.08f,
                    -1.48f - travel * 1.25f);
                float fade = (1f - travel) * boostWeight;
                boostStreaks[i].localScale = new Vector3(0.22f * fade,
                    0.22f * fade, 0.42f + 0.47f * fade);
            }
        }

        // An item is spawned at the activation frame, so the release flash
        // starts at age zero rather than peaking halfway through the pose.
        bool showFlash = itemAge >= 0f && itemAge < 0.26f &&
            item != HeldItemKind.None;
        itemFlash.gameObject.SetActive(showFlash);
        if (!showFlash)
        {
            foreach (Transform ray in itemRays) ray.gameObject.SetActive(false);
            foreach (Transform puff in itemPuffs) puff.gameObject.SetActive(false);
            return;
        }
        float release = 1f - itemAge / 0.26f;
        bool backward = itemHolder != null && itemHolder.LastUsedItemBackward &&
            (item == HeldItemKind.Coconut || item == HeldItemKind.Bubble);
        bool rearHazard = IsRearHazard(item);
        bool selfEffect = item == HeldItemKind.Shield ||
            item == HeldItemKind.TotemMagic ||
            item == HeldItemKind.CameraFlash ||
            item == HeldItemKind.Stumpy ||
            item == HeldItemKind.TimeMachine;
        float z = rearHazard || backward ? -1.30f :
            selfEffect ? 0f : 1.32f;
        itemFlash.localPosition = new Vector3(0f,
            selfEffect ? 0.72f : 0.35f, z);
        float size = item == HeldItemKind.Shield ? 1.2f :
            item == HeldItemKind.Stumpy || item == HeldItemKind.CameraFlash ? 1.1f :
            item == HeldItemKind.Bubble ? 0.75f :
            item == HeldItemKind.Jellyfish ? 0.55f :
            rearHazard ? 0.45f : 0.38f;
        itemFlash.localScale = Vector3.one * (size * release);
        Color color = item == HeldItemKind.Coconut ? new Color(1f, 0.55f, 0.13f) :
            item == HeldItemKind.Bubble ? new Color(0.28f, 0.95f, 1f) :
            item == HeldItemKind.Jellyfish ? new Color(0.8f, 0.38f, 1f) :
            item == HeldItemKind.Powder ? Color.white :
            item == HeldItemKind.Crouton ? new Color(1f, 0.72f, 0.22f) :
            item == HeldItemKind.Goooze ? new Color(0.22f, 0.92f, 0.28f) :
            item == HeldItemKind.Trashcan ? new Color(0.7f, 0.8f, 0.87f) :
            item == HeldItemKind.GrittyLitter ? new Color(0.74f, 0.58f, 0.31f) :
            item == HeldItemKind.Stumpy ? new Color(1f, 0.3f, 0.2f) :
            item == HeldItemKind.CameraFlash ? Color.white :
            new Color(0.2f, 1f, 0.90f);
        flashMaterial.color = color;
        flashMaterial.SetColor("_EmissionColor", color * 0.9f);
        bool useRays = item == HeldItemKind.Coconut ||
            item == HeldItemKind.Jellyfish || item == HeldItemKind.Shield ||
            item == HeldItemKind.Crouton || item == HeldItemKind.CameraFlash ||
            item == HeldItemKind.Stumpy || item == HeldItemKind.TimeMachine;
        bool usePuffs = item == HeldItemKind.Bubble ||
            rearHazard || item == HeldItemKind.Shield ||
            item == HeldItemKind.TotemMagic;
        for (int i = 0; i < 4; i++)
        {
            float angle = i * Mathf.PI * 0.5f +
                (item == HeldItemKind.Jellyfish ? Mathf.PI * 0.25f : 0f);
            Vector3 radial = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
            Transform ray = itemRays[i];
            ray.gameObject.SetActive(useRays);
            if (useRays)
            {
                float reach = item == HeldItemKind.Jellyfish ? 0.75f :
                    selfEffect ? 0.98f : 0.46f;
                ray.localPosition = itemFlash.localPosition + radial *
                    (reach * (1.35f - release));
                ray.localRotation = Quaternion.Euler(0f, 0f, angle * Mathf.Rad2Deg - 90f);
                ray.localScale = new Vector3(0.045f * release,
                    reach * 0.60f * release, 0.045f);
            }
            Transform puff = itemPuffs[i];
            puff.gameObject.SetActive(usePuffs);
            if (usePuffs)
            {
                float radius = selfEffect ? 0.95f :
                    rearHazard ? 0.47f : 0.55f;
                puff.localPosition = itemFlash.localPosition + radial *
                    (radius * (1.3f - release));
                puff.localScale = Vector3.one *
                    ((rearHazard ? 0.30f : 0.20f) * release);
            }
        }
    }

    private void UpdateFinishEffects(bool podium, bool disappointed, float age)
    {
        if (finishSparkles != null)
        {
            for (int i = 0; i < finishSparkles.Length; i++)
            {
                Transform sparkle = finishSparkles[i];
                if (sparkle == null) continue;
                sparkle.gameObject.SetActive(podium);
                if (!podium) continue;
                float angle = i * Mathf.PI * 2f / finishSparkles.Length + age * 1.4f;
                float pulse = 0.75f + 0.25f * Mathf.Sin(age * 11f + i * 1.7f);
                sparkle.localPosition = new Vector3(Mathf.Cos(angle) * 0.72f,
                    1.48f + Mathf.Sin(age * 5f + i) * 0.25f,
                    -0.18f + Mathf.Sin(angle) * 0.42f);
                sparkle.localRotation = Quaternion.Euler(0f, age * 115f + i * 31f, 45f);
                sparkle.localScale = Vector3.one * (0.13f * pulse);
            }
        }
        if (sadDrops != null)
        {
            for (int i = 0; i < sadDrops.Length; i++)
            {
                Transform drop = sadDrops[i];
                if (drop == null) continue;
                drop.gameObject.SetActive(disappointed);
                if (!disappointed) continue;
                float fall = Mathf.Repeat(age * 1.25f + i * 0.31f, 1f);
                drop.localPosition = new Vector3((i - 1) * 0.25f,
                    1.48f - fall * 0.72f, -0.34f);
                drop.localScale = new Vector3(0.065f, 0.14f, 0.065f) *
                    (1f - fall * 0.45f);
            }
        }
    }

    private void UpdateHazardEffects(HeldItemKind kind, float weight, float clock)
    {
        if (hazardParticles == null || hazardMaterial == null) return;
        bool active = IsRearHazard(kind) && weight > 0.01f;
        Color tint = kind == HeldItemKind.Trashcan ? new Color(1f, 0.76f, 0.26f) :
            kind == HeldItemKind.GrittyLitter ? new Color(0.70f, 0.48f, 0.22f) :
            kind == HeldItemKind.Goooze ? new Color(0.27f, 0.95f, 0.39f) :
            new Color(0.91f, 0.96f, 1f);
        if (active)
        {
            hazardMaterial.color = tint;
            hazardMaterial.SetColor("_EmissionColor", tint * 0.55f);
        }
        for (int i = 0; i < hazardParticles.Length; i++)
        {
            Transform particle = hazardParticles[i];
            if (particle == null) continue;
            particle.gameObject.SetActive(active);
            if (!active) continue;
            float cycle = Mathf.Repeat(clock *
                (kind == HeldItemKind.Goooze ? 1.7f : 2.8f) + i * 0.173f, 1f);
            float angle = i * Mathf.PI * 2f / hazardParticles.Length +
                clock * (kind == HeldItemKind.GrittyLitter ? 5.2f : 1.6f);
            float radius = kind == HeldItemKind.Trashcan ? 0.88f :
                kind == HeldItemKind.Goooze ? 0.74f : 0.96f;
            float baseHeight = kind == HeldItemKind.Trashcan ? 0.83f :
                kind == HeldItemKind.Goooze ? 0.32f : 0.20f;
            particle.localPosition = new Vector3(
                Mathf.Cos(angle) * radius,
                baseHeight + cycle *
                    (kind == HeldItemKind.Trashcan ? 0.78f : 0.46f),
                Mathf.Sin(angle) * radius * 0.63f);
            particle.localRotation = Quaternion.Euler(
                clock * 180f + i * 27f, clock * 120f + i * 49f, i * 33f);
            float size = (kind == HeldItemKind.Goooze ? 0.19f :
                kind == HeldItemKind.Powder ? 0.17f : 0.13f) *
                (1f - cycle * 0.65f) * weight;
            particle.localScale = Vector3.one * size;
        }
    }

    private void UpdateDriftEffects(bool sliding, float clock)
    {
        if (driftPuffs == null) return;
        for (int i = 0; i < driftPuffs.Length; i++)
        {
            Transform puff = driftPuffs[i];
            if (puff == null) continue;
            puff.gameObject.SetActive(sliding);
            if (!sliding) continue;
            float cycle = Mathf.Repeat(clock * 3.4f + i * 0.27f, 1f);
            float side = i < 2 ? -1f : 1f;
            puff.localPosition = new Vector3(
                side * (0.66f + cycle * 0.22f),
                -0.26f + cycle * 0.32f,
                -0.85f - cycle * 1.25f);
            float size = (0.13f + cycle * 0.24f) * (1f - cycle * 0.78f);
            puff.localScale = Vector3.one * size;
        }
    }

    private static bool IsRearHazard(HeldItemKind item) =>
        item == HeldItemKind.Powder || item == HeldItemKind.Trashcan ||
        item == HeldItemKind.GrittyLitter || item == HeldItemKind.Goooze;

    private void OnDisable()
    {
        RestoreVisual();
        HideEffects();
    }

    private void OnDestroy()
    {
        if (boostMaterial != null) Destroy(boostMaterial);
        if (boostCoreMaterial != null) Destroy(boostCoreMaterial);
        if (boostSparkMaterial != null) Destroy(boostSparkMaterial);
        if (boostFlameMesh != null) Destroy(boostFlameMesh);
        if (flashMaterial != null) Destroy(flashMaterial);
        if (finishGoldMaterial != null) Destroy(finishGoldMaterial);
        if (sadBlueMaterial != null) Destroy(sadBlueMaterial);
        if (hazardMaterial != null) Destroy(hazardMaterial);
        if (driftMaterial != null) Destroy(driftMaterial);
    }

    private void HideEffects()
    {
        if (boostFlames != null)
            foreach (Transform part in boostFlames)
                if (part != null) part.gameObject.SetActive(false);
        if (boostStreaks != null)
            foreach (Transform part in boostStreaks)
                if (part != null) part.gameObject.SetActive(false);
        if (itemFlash != null) itemFlash.gameObject.SetActive(false);
        if (itemRays != null)
            foreach (Transform part in itemRays)
                if (part != null) part.gameObject.SetActive(false);
        if (itemPuffs != null)
            foreach (Transform part in itemPuffs)
                if (part != null) part.gameObject.SetActive(false);
        if (finishSparkles != null)
            foreach (Transform part in finishSparkles)
                if (part != null) part.gameObject.SetActive(false);
        if (sadDrops != null)
            foreach (Transform part in sadDrops)
                if (part != null) part.gameObject.SetActive(false);
        if (hazardParticles != null)
            foreach (Transform part in hazardParticles)
                if (part != null) part.gameObject.SetActive(false);
        if (driftPuffs != null)
            foreach (Transform part in driftPuffs)
                if (part != null) part.gameObject.SetActive(false);
    }

    private void RestoreVisual()
    {
        if (visual != null)
        {
            visual.localPosition = visualRestPosition;
            visual.localRotation = visualRestRotation;
        }
        if (driver != null)
        {
            driver.localPosition = driverRestPosition;
            driver.localRotation = driverRestRotation;
            driver.localScale = driverRestScale;
        }
        if (wheels != null)
            for (int i = 0; i < wheels.Length; i++)
                if (wheels[i] != null)
                {
                    wheels[i].localRotation = wheelRestRotations[i];
                    wheels[i].localPosition = wheelRestPositions[i];
                }
        if (steeringWheel != null)
            steeringWheel.localRotation = steeringWheelRestRotation;
        for (int i = 0; i < accents.Length; i++)
            if (accents[i].Part != null)
            {
                accents[i].Part.localScale = accents[i].RestScale;
                accents[i].Part.localPosition = accents[i].RestPosition;
                accents[i].Part.localRotation = accents[i].RestRotation;
            }
    }
}
