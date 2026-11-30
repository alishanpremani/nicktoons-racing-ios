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
    private Quaternion[] wheelRestRotations;
    private Vector3 visualRestPosition;
    private Quaternion visualRestRotation;
    private Vector3 driverRestPosition;
    private Quaternion driverRestRotation;
    private float wheelAngle;
    private float vibrationPhase;
    private Transform effectsRoot;
    private Transform[] boostFlames;
    private Transform[] boostStreaks;
    private Transform itemFlash;
    private Transform[] itemRays;
    private Transform[] itemPuffs;
    private Transform[] finishSparkles;
    private Transform[] sadDrops;
    private Material boostMaterial;
    private Material flashMaterial;
    private Material finishGoldMaterial;
    private Material sadBlueMaterial;
    private float finishStartedAt = -1f;
    private int recordedFinishPlace;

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

        float dt = Time.deltaTime;
        float speed = motor.ForwardSpeedMetersPerSecond;
        float speedRatio = Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(1f, motor.TopSpeed));
        float steer = motor.SteerInput;
        float slideWeight = motor.IsSliding ? speedRatio : 0f;
        bool racing = progress != null && progress.Director != null &&
            progress.Director.State == RaceState.Racing;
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

        wheelAngle = Mathf.Repeat(wheelAngle + speed / WheelRadius * Mathf.Rad2Deg * dt, 360f);
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] == null) continue;
            float frontSteer = wheels[i].localPosition.z > 0f ? steer * 21f : 0f;
            wheels[i].localRotation = Quaternion.Euler(0f, frontSteer, 0f) *
                wheelRestRotations[i] * Quaternion.Euler(0f, wheelAngle, 0f);
        }

        float bounce = racing ? Mathf.Sin(clock * (13f + speedRatio * 7f)) *
            (0.006f + speedRatio * 0.018f) : 0f;
        // The chassis and driver can shake while moving without touching the
        // Rigidbody or camera. Two close frequencies avoid a mechanical loop.
        float vibrationStrength = racing ? Mathf.SmoothStep(0f, 1f, speedRatio) *
            (motor.IsBoosting ? 1.2f : 1f) : 0f;
        float vibrationVertical = Mathf.Sin(clock * (43f + speedRatio * 17f) +
            vibrationPhase) * 0.65f +
            Mathf.Sin(clock * (67f + speedRatio * 23f) + vibrationPhase * 1.7f) * 0.35f;
        float vibrationLateral = Mathf.Sin(clock * (39f + speedRatio * 15f) +
            vibrationPhase * 2.1f);
        float vibration = RunningVibrationMeters * vibrationStrength;
        float boostLift = motor.IsBoosting ? 0.065f : 0f;
        UpdateEffects(motor.IsBoosting, itemAge, lastItem, clock);
        UpdateFinishEffects(podium, disappointed, finishAge);
        float hitShake = hitWeight * Mathf.Sin(hitAge * 41f) * 8f;
        visual.localPosition = visualRestPosition +
            new Vector3(vibrationLateral * vibration * 0.65f,
                bounce + boostLift + motor.JumpHeight +
                Mathf.Abs(celebration) * 0.07f - disappointment * 0.025f +
                vibrationVertical * vibration, 0f);
        visual.localRotation = visualRestRotation * Quaternion.Euler(
            -speedRatio * 1.5f - (motor.IsBoosting ? 3.5f : 0f) +
            disappointment * 2f - Mathf.Abs(celebration) * 2f +
            vibrationVertical * vibrationStrength * 0.55f,
            0f, -steer * speedRatio * (3.5f + slideWeight * 7f) + hitShake +
            vibrationLateral * vibrationStrength * 0.65f);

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
        driver.localPosition = driverRestPosition + Vector3.up *
            (bounce * 0.7f + Mathf.Abs(celebration) * 0.16f -
            disappointment * 0.14f + itemWeight * itemBob +
            vibrationVertical * vibration * 0.3f);
        driver.localRotation = driverRestRotation * Quaternion.Euler(
            itemWeight * firingPitch + (motor.IsBoosting ? -3f : 0f) +
            (podium ? -13f * finishBlend - celebration * 7f : 0f) +
            disappointment * 26f +
            vibrationVertical * vibrationStrength * 0.5f,
            itemWeight * firingYaw + (podium ? celebration * 7f : 0f),
            -steer * speedRatio * (10f + slideWeight * 8f) +
            itemWeight * firingRoll + hitShake * 1.1f +
            (podium ? celebration * 14f : 0f) +
            (disappointed ? Mathf.Sin(finishAge * 2.5f) * 2f : 0f));
    }

    private void BindVisual(Transform root)
    {
        RestoreVisual();
        if (effectsRoot != null) Destroy(effectsRoot.gameObject);
        visual = root;
        visualRestPosition = root.localPosition;
        visualRestRotation = root.localRotation;
        driver = root.Find("Driver Visual");
        if (driver != null)
        {
            driverRestPosition = driver.localPosition;
            driverRestRotation = driver.localRotation;
        }
        Transform kart = root.Find("Kart Visual");
        if (kart == null)
        {
            wheels = new Transform[0];
            wheelRestRotations = new Quaternion[0];
            return;
        }
        Transform[] descendants = kart.GetComponentsInChildren<Transform>(true);
        int count = 0;
        foreach (Transform part in descendants)
            if (part.name == "Wheel") count++;
        wheels = new Transform[count];
        wheelRestRotations = new Quaternion[count];
        int index = 0;
        foreach (Transform part in descendants)
        {
            if (part.name != "Wheel") continue;
            wheels[index] = part;
            wheelRestRotations[index] = part.localRotation;
            index++;
        }
        wheelAngle = 0f;
        CreateEffects(root);
    }

    private void CreateEffects(Transform root)
    {
        effectsRoot = new GameObject("Kart Visual Effects").transform;
        effectsRoot.SetParent(root, false);
        if (boostMaterial == null)
        {
            boostMaterial = new Material(Shader.Find("Standard"));
            boostMaterial.color = new Color(0.10f, 0.90f, 1f);
            boostMaterial.EnableKeyword("_EMISSION");
            boostMaterial.SetColor("_EmissionColor", new Color(0.04f, 0.75f, 1f));
        }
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
        boostFlames = new Transform[2];
        boostStreaks = new Transform[4];
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? -0.52f : 0.52f;
            boostFlames[side] = Effect(PrimitiveType.Sphere, "Boost Exhaust",
                new Vector3(x, -0.04f, -1.14f), boostMaterial);
            for (int streak = 0; streak < 2; streak++)
                boostStreaks[side * 2 + streak] = Effect(PrimitiveType.Cube,
                    "Boost Speed Streak", new Vector3(x + (side == 0 ? -0.28f : 0.28f),
                    0.02f + streak * 0.10f, -1.75f - streak * 0.30f), boostMaterial);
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

    private void UpdateEffects(bool boosting, float itemAge,
        HeldItemKind item, float clock)
    {
        if (boostFlames == null || boostStreaks == null || itemFlash == null) return;
        for (int i = 0; i < boostFlames.Length; i++)
        {
            boostFlames[i].gameObject.SetActive(boosting);
            if (boosting)
            {
                float pulse = 0.82f + 0.18f * Mathf.Sin(clock * 34f + i * 1.7f);
                boostFlames[i].localScale = new Vector3(0.34f, 0.34f,
                    (0.85f + pulse * 0.60f));
            }
        }
        for (int i = 0; i < boostStreaks.Length; i++)
        {
            boostStreaks[i].gameObject.SetActive(boosting);
            if (boosting)
            {
                float pulse = 0.55f + 0.45f * Mathf.Sin(clock * 25f + i * 2.4f);
                boostStreaks[i].localScale = new Vector3(0.06f, 0.035f,
                    0.55f + pulse * 1.05f);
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
        if (flashMaterial != null) Destroy(flashMaterial);
        if (finishGoldMaterial != null) Destroy(finishGoldMaterial);
        if (sadBlueMaterial != null) Destroy(sadBlueMaterial);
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
        }
        if (wheels != null)
            for (int i = 0; i < wheels.Length; i++)
                if (wheels[i] != null) wheels[i].localRotation = wheelRestRotations[i];
    }
}
