using UnityEngine;

public enum HeldItemKind
{
    None,
    Coconut,
    Shield,
    Bubble,
    Jellyfish,
    Powder,
    Crouton,
    Trashcan,
    GrittyLitter,
    Goooze,
    TotemMagic,
    CameraFlash,
    Stumpy,
    TimeMachine
}

public sealed class ItemHolder : MonoBehaviour
{
    public KartMotor Motor;
    public const int PineappleCap = 10;
    public int Pineapples { get; private set; }
    public bool Powered => Pineapples == PineappleCap;

    public bool CollectPineapples(int amount)
    {
        if (amount <= 0 || Powered || !Motor) return false;
        Pineapples += Mathf.Min(amount, PineappleCap - Pineapples);
        Motor.PineapplePower = Powered;
        return true;
    }

    // Only confirmed weapon impacts cost fruit. Wall contact, misses,
    // blocked attacks and respawn stuns never reach this method.
    private void LoseFruit()
    {
        Pineapples = Mathf.Max(0, Pineapples - 3);
        if (Motor) Motor.PineapplePower = false;
    }

    private void RewardBoost(float amount)
    {
        if (TryGetComponent<BoostReserve>(out var reserve)) reserve.Add(amount);
    }

    public HeldItemKind HeldItem { get; private set; }
    public bool IsShuffling => pendingItem != HeldItemKind.None;
    public HeldItemKind DisplayItem => IsShuffling ? previewItem : HeldItem;
    public bool HasItem => HeldItem != HeldItemKind.None || IsShuffling;
    public bool HasFlash => HeldItem == HeldItemKind.CameraFlash || pendingItem == HeldItemKind.CameraFlash;
    private bool CanReceiveFlash()
    {
        var progress = GetComponent<RacerProgress>();
        return !progress || !progress.Director || progress.Director.CanDrawFlash();
    }

    public bool CanFireBackward => HeldItem == HeldItemKind.Coconut ||
        HeldItem == HeldItemKind.Bubble || HeldItem == HeldItemKind.Crouton ||
        HeldItem == HeldItemKind.Powder || HeldItem == HeldItemKind.Jellyfish ||
        HeldItem == HeldItemKind.Trashcan || HeldItem == HeldItemKind.GrittyLitter ||
        HeldItem == HeldItemKind.Goooze;
    public HeldItemKind LastUsedItemKind { get; private set; }
    public float LastUsedItemTime { get; private set; } = float.NegativeInfinity;
    public bool LastUsedItemBackward { get; private set; }
    public string LastItemResult { get; private set; }
    public float LastItemResultTime { get; private set; } = float.NegativeInfinity;
    public float HitImmunitySeconds = 1f;
    public float ShieldDurationSeconds = 5f;
    public float ShieldTopSpeedMultiplier = 1.18f;
    public float ItemShuffleSeconds = 2f;
    public float ShieldRemaining { get; private set; }
    public const float JellyStingDuration = .86f;
    private float stingUntil;
    public float JellyStingRemaining => Mathf.Max(0f, stingUntil - Time.time);
    public float JellyYaw { get; private set; }
    public float JellyDive { get; private set; }
    public float SlowRemaining => Mathf.Max(0f, slowUntil - Time.time);
    public float FlashRemaining => Mathf.Max(0f, flashUntil - Time.time);
    public float StatusRemaining => Mathf.Max(0f, statusUntil - Time.time);
    public HeldItemKind ActiveStatus { get; private set; }
    public int SuccessfulCoconutHits { get; private set; }
    public int BlockedCoconutHits { get; private set; }
    public float LastDirectSuccess { get; private set; } = float.NegativeInfinity;
    public int SuccessfulWeaponHits { get; private set; }
    public int BlockedWeaponHits { get; private set; }

    private float nextHitAllowed;
    private float slowUntil;
    private float flashUntil;
    private float statusUntil;
    private float slowMultiplier = 1f;
    private float shieldImpactAt = float.NegativeInfinity;
    private Transform shieldRoot;
    private Material shieldMaterial;
    private float shieldActivatedAt;
    private GameObject statusVisual;
    private HeldItemKind pendingItem;
    private HeldItemKind previewItem;
    private float shuffleStartedAt;
    private float shuffleEndsAt;
    private float nextPreviewAt;
    private int previewIndex;
    private const int ItemKindCount = (int)HeldItemKind.TimeMachine;

    private void Awake()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
    }

    private void Update()
    {
        UpdateItemShuffle();
        if (ShieldRemaining > 0f)
            ShieldRemaining = Mathf.Max(0f, ShieldRemaining - Time.deltaTime);
        if (Motor != null)
        {
            Motor.ItemTopSpeedMultiplier = (ShieldRemaining > 0f
                ? ShieldTopSpeedMultiplier : 1f) *
                (SlowRemaining > 0f ? slowMultiplier : 1f) *
                (FlashRemaining > 0f ? 0.78f : 1f);
            Motor.ItemSteeringMultiplier = StatusRemaining > 0f &&
                ActiveStatus == HeldItemKind.Trashcan ? 0.48f : 1f;
            Motor.ItemSpinDegreesPerSecond = StatusRemaining > 0f ?
                (ActiveStatus == HeldItemKind.GrittyLitter ? 520f :
                 ActiveStatus == HeldItemKind.Stumpy ? 510f :
                 ActiveStatus == HeldItemKind.Goooze ?
                    Mathf.Sin(Time.time * 11f) * 380f : 0f) : 0f;
        }
        if (StatusRemaining <= 0f && ActiveStatus != HeldItemKind.None)
        {
            ActiveStatus = HeldItemKind.None;
            if (statusVisual != null) Destroy(statusVisual);
            statusVisual = null;
        }
        if (statusVisual != null && ActiveStatus == HeldItemKind.Goooze)
            statusVisual.transform.localPosition = new Vector3(0f,
                0.55f + 0.1f * Mathf.Sin(Time.time * 9f), 0f);
        if (shieldRoot != null) AnimateShield();
    }

    private void AnimateShield()
    {
        bool visible = ShieldRemaining > 0f;
        if (shieldRoot.gameObject.activeSelf != visible) shieldRoot.gameObject.SetActive(visible);
        if (!visible) return;
        float age = Time.time - shieldActivatedAt;
        float open = Mathf.SmoothStep(0f, 1f, age / .22f);
        float fade = Mathf.SmoothStep(0f, 1f, ShieldRemaining / .28f);
        float impact = Mathf.Clamp01((Time.time - shieldImpactAt) / .46f);
        float strike = Mathf.Sin(impact * Mathf.PI);
        float radius = Mathf.Lerp(.54f,1f,open) + .085f*strike;
        shieldRoot.localScale = new Vector3(radius, 1f, radius) * Mathf.Max(.001f,fade);
        shieldRoot.localPosition = Vector3.up * (.30f + .065f*Mathf.Sin(age*5f) + .12f*strike);
        shieldRoot.localRotation = Quaternion.Euler(0f,age*82f + 56f*(open-1f),0f);
        shieldMaterial.SetVector("_State",new Vector4(age,open,impact,Mathf.Clamp01(1f-ShieldRemaining)));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (ShieldRemaining <= 0f || !collision.rigidbody) return;
        if (!collision.rigidbody.TryGetComponent<ItemHolder>(out var victim) || victim == this) return;
        if (!victim.TryApplyFlip()) return;
        shieldImpactAt = Time.time;
        Vector3 direction = victim.transform.position - transform.position;
        shieldMaterial.SetVector("_Impact", direction.normalized);
        RecordWeaponImpact(true);
    }

    public bool TryApplyFlip()
    {
        if (Motor == null || Motor.IsFlipping || ShieldRemaining > 0f || Time.time < nextHitAllowed)
            return false;
        LoseFruit();
        Motor.BeginFlip();
        nextHitAllowed = Time.time + Mathf.Max(KartMotor.FlipDuration, HitImmunitySeconds);
        return true;
    }

    public bool TryCollect(HeldItemKind item = HeldItemKind.Coconut)
    {
        if (HasItem || item == HeldItemKind.None ||
            (item == HeldItemKind.CameraFlash && !CanReceiveFlash()) ||
            (item == HeldItemKind.TimeMachine && IsRaceLeader())) return false;
        HeldItem = item;
        return true;
    }

    /// <summary>Reserve a box item now, revealing it after a two-second roulette.</summary>
    public bool BeginItemShuffle(HeldItemKind item)
    {
        if (HasItem || item == HeldItemKind.None ||
            (item == HeldItemKind.CameraFlash && !CanReceiveFlash()) ||
            (item == HeldItemKind.TimeMachine && IsRaceLeader())) return false;
        pendingItem = item;
        shuffleStartedAt = Time.time;
        shuffleEndsAt = shuffleStartedAt + Mathf.Max(0.01f, ItemShuffleSeconds);
        previewIndex = Random.Range(0, ItemKindCount);
        previewItem = (HeldItemKind)(previewIndex + 1);
        nextPreviewAt = shuffleStartedAt + 0.07f;
        return true;
    }

    private void UpdateItemShuffle()
    {
        if (!IsShuffling) return;
        float now = Time.time;
        if (now >= shuffleEndsAt)
        {
            // A racer may take first place during the two-second roulette.
            if (pendingItem == HeldItemKind.TimeMachine && IsRaceLeader())
                pendingItem = ItemDropOdds.Draw(1, CanReceiveFlash());
            HeldItem = pendingItem;
            pendingItem = HeldItemKind.None;
            previewItem = HeldItem;
            return;
        }
        if (now < nextPreviewAt) return;
        previewIndex = (previewIndex + 1) % ItemKindCount;
        previewItem = (HeldItemKind)(previewIndex + 1);
        float elapsedFraction = Mathf.Clamp01((now - shuffleStartedAt) /
            Mathf.Max(0.01f, ItemShuffleSeconds));
        nextPreviewAt = now + Mathf.Lerp(0.07f, 0.22f,
            elapsedFraction * elapsedFraction);
    }

    private bool IsRaceLeader()
    {
        RacerProgress progress = GetComponent<RacerProgress>();
        return progress != null && progress.Director != null &&
            progress.Director.GetPlace(progress) == 1;
    }

    private bool CanUseItem()
    {
        if (IsShuffling || Time.timeScale <= 0f || !isActiveAndEnabled)
            return false;
        // Keep impact and movement-disabling statuses from being counterfired.
        // Camera Flash only obscures vision, so a racer can still fire blind.
        if ((Motor != null && (Motor.IsStunned ||
            Time.time - Motor.LastHitTime < 0.7f)) ||
            StatusRemaining > 0f || SlowRemaining > 0f)
            return false;
        RacerProgress racer = GetComponent<RacerProgress>();
        return racer == null || racer.Director == null || racer.Director.RaceActive;
    }

    // A separate button fires an eligible item directly to the rear. Front-only
    // and self-targeted items stay in the slot when that button is pressed.
    public void FireBackward()
    {
        if (!CanFireBackward) return;
        UseHeldItem(true);
    }

    public void UseHeldItem(bool fireBackward = false)
    {
        if (IsShuffling && !fireBackward)
        {
            // FIRE during the roulette reveals the reserved item after one
            // second from pickup. A late press reveals it immediately, but
            // never fires an item the player has not seen yet.
            shuffleEndsAt = Mathf.Min(shuffleEndsAt, shuffleStartedAt + 1f);
            UpdateItemShuffle();
            return;
        }
        if (!HasItem || !CanUseItem() || (fireBackward && !CanFireBackward)) return;
        HeldItemKind item = HeldItem;
        // Keep the pickup if there is no racer to warp past.
        if (item == HeldItemKind.TimeMachine && !TryWarpAhead())
        {
            RacerProgress progress = GetComponent<RacerProgress>();
            bool leading = progress != null && progress.Director != null &&
                progress.Director.GetPlace(progress) == 1;
            LastItemResult = leading ? "NO RACER AHEAD" : "NO WARP TARGET";
            LastItemResultTime = Time.time;
            return;
        }
        // Traps are created on FIRE press. Keep the pickup if creation fails.
        if (item == HeldItemKind.Powder && RearPowderHazard.Spawn(this) == null) return;
        if ((item == HeldItemKind.Trashcan || item == HeldItemKind.GrittyLitter ||
             item == HeldItemKind.Goooze) &&
            RearStatusHazard.Spawn(this, item) == null) return;
        HeldItemKind stolen = HeldItemKind.None;
        bool stoleItem = item == HeldItemKind.TotemMagic && TrySteal(out stolen);
        HeldItem = HeldItemKind.None;
        // Moving projectiles use rear aim when the dedicated button is pressed.
        bool aimBackward = fireBackward &&
            (item == HeldItemKind.Coconut || item == HeldItemKind.Bubble ||
             item == HeldItemKind.Crouton || item == HeldItemKind.Jellyfish);
        LastUsedItemKind = item;
        LastUsedItemTime = Time.time;
        LastUsedItemBackward = aimBackward;
        if (Motor != null) Motor.NotifyItemUsed();
        if (item == HeldItemKind.CameraFlash || item == HeldItemKind.Stumpy ||
            item == HeldItemKind.TotemMagic || item == HeldItemKind.TimeMachine ||
            item == HeldItemKind.Shield)
            WeaponVisual.Mount(transform, item, 1.1f, 1.57f, 0.95f);
        if (item == HeldItemKind.Shield)
        {
            ShieldRemaining = Mathf.Max(0f, ShieldDurationSeconds) + (Powered ? 2f : 0f);
            shieldActivatedAt = Time.time;
            EnsureShieldVisual();
            return;
        }
        if (item == HeldItemKind.Powder)
        {
            LastItemResult = "POWDER PLACED";
            LastItemResultTime = Time.time;
            return;
        }
        if (item == HeldItemKind.Bubble)
        {
            BubbleProjectile.Spawn(this, aimBackward);
            return;
        }
        if (item == HeldItemKind.Jellyfish)
        {
            JellyfishProjectile.Spawn(this, aimBackward);
            return;
        }
        if (item == HeldItemKind.Crouton)
        {
            ArcCroutonProjectile.Spawn(this, aimBackward);
            return;
        }
        if (item == HeldItemKind.Trashcan || item == HeldItemKind.GrittyLitter ||
            item == HeldItemKind.Goooze)
        {
            LastItemResult = item.ToString().ToUpperInvariant() + " PLACED";
            LastItemResultTime = Time.time;
            return;
        }
        if (item == HeldItemKind.TotemMagic)
        {
            HeldItem = stolen;
            if (Powered) RewardBoost(stoleItem ? 2f : 1f);
            LastItemResult = stoleItem ? "STOLE " + stolen.ToString().ToUpperInvariant() :
                "NO ITEM TO STEAL";
            LastItemResultTime = Time.time;
            CoconutHitEffect.Spawn(transform, stoleItem, item);
            return;
        }
        if (item == HeldItemKind.CameraFlash || item == HeldItemKind.Stumpy)
        {
            ApplyGlobalAttack(item);
            return;
        }
        if (item == HeldItemKind.TimeMachine)
        {
            if (Powered) Motor.ApplyTrackBoost(1.25f, 1.2f);
            CoconutHitEffect.Spawn(transform, true, item);
            return;
        }

        FireCoconut(aimBackward, 0f);
        if (Powered)
        {
            FireCoconut(aimBackward, -1.12f);
            FireCoconut(aimBackward, 1.12f);
        }
    }

    private void FireCoconut(bool aimBackward, float lane)
    {
        // The PS1 coconut rolls forward along the ground; homing belongs to
        // the jellyfish item, not the coconut.
        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.name = "Coconut Projectile";
        if (WeaponVisual.Mount(projectile.transform, HeldItemKind.Coconut, 1.12f) != null)
            projectile.GetComponent<Renderer>().enabled = false;
        projectile.transform.localScale = Vector3.one * 0.9f;
        Vector3 direction = aimBackward ? -transform.forward : transform.forward;
        direction.y = 0f;
        direction.Normalize();
        // Give the larger coconut clearance before its road-following motion
        // samples the surface on the next physics step.
        projectile.transform.position = transform.position + transform.right * lane + direction * 2f +
            Vector3.up * 0.25f;
        Rigidbody body = projectile.AddComponent<Rigidbody>();
        body.mass = 0.7f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.useGravity = false;
        projectile.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        // Use the same world speed in either direction. Inheriting kart speed
        // would make a forward shot too fast and a rear shot appear to go forward.
        body.linearVelocity = direction * Motor.ProjectileSpeedMetersPerSecond;
        CoconutProjectile coconut = projectile.AddComponent<CoconutProjectile>();
        coconut.Owner = this;
        coconut.Speed = Motor.ProjectileSpeedMetersPerSecond;
        Collider projectileCollider = projectile.GetComponent<Collider>();
        foreach (Collider ownerCollider in GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(projectileCollider, ownerCollider);
    }

    public bool TryApplyJellySting(Vector3 point, Vector3 travel)
    {
        if (!Motor || Motor.IsFlipping || ShieldRemaining > 0f || Time.time < nextHitAllowed)
            return false;

        // The sting locks the tires briefly. A head-on impact sheds more
        // speed than a rear hit. Preserve the ramp trajectory in either case.
        Rigidbody body = Motor.GetComponent<Rigidbody>();
        Vector3 velocity = body.linearVelocity;
        Vector3 planar = Vector3.ProjectOnPlane(velocity, Vector3.up);
        Vector3 incoming = transform.InverseTransformDirection(travel.normalized);
        Vector3 arm = transform.InverseTransformPoint(point);
        float motion = Mathf.Clamp01(planar.magnitude / Mathf.Max(1f, Motor.TopSpeed));
        float retention = Mathf.Lerp(.35f, .61f, (1f + incoming.z) * .5f);
        float shove = Mathf.Clamp(incoming.x - .55f * arm.x, -1f, 1f);
        body.linearVelocity = planar * retention + Vector3.up * velocity.y +
            transform.right * (shove * (2f + motion * 5f));

        // An off-centre hit yaws the visible chassis, then the driver
        // countersteers. Keep the camera and motor on the original heading.
        float torque = arm.z * incoming.x - arm.x * incoming.z;
        JellyYaw = Mathf.Clamp(1.4f * torque + Motor.SteerInput * .24f, -1f, 1f);
        JellyDive = Mathf.Sign(Vector3.Dot(velocity, transform.forward)) *
            Mathf.Lerp(.28f, 1f, motion);
        LoseFruit();
        Motor.ApplyHit(JellyStingDuration);
        stingUntil = Time.time + JellyStingDuration;
        nextHitAllowed = Time.time + Mathf.Max(JellyStingDuration, HitImmunitySeconds);
        return true;
    }

    public bool TryApplyHit(float stunSeconds)
    {
        if (ShieldRemaining > 0f || Time.time < nextHitAllowed || Motor == null) return false;
        LoseFruit();
        Motor.ApplyHit(stunSeconds);
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null) body.linearVelocity *= 0.35f;
        nextHitAllowed = Time.time + Mathf.Max(0f, HitImmunitySeconds);
        return true;
    }

    public bool TryApplySlow(float durationSeconds, float speedMultiplier)
    {
        if (ShieldRemaining > 0f || Time.time < nextHitAllowed || Motor == null)
            return false;
        LoseFruit();
        slowUntil = Mathf.Max(slowUntil, Time.time + Mathf.Max(0f, durationSeconds));
        slowMultiplier = Mathf.Clamp(speedMultiplier, 0.1f, 1f);
        Motor.ApplyHit(0.22f);
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null) body.linearVelocity *= 0.65f;
        nextHitAllowed = Time.time + Mathf.Max(0f, HitImmunitySeconds);
        return true;
    }

    public void RecordWeaponImpact(bool successful, bool globalAttack = false)
    {
        if (successful && !globalAttack) LastDirectSuccess = Time.time;
        if (successful) SuccessfulWeaponHits++;
        else BlockedWeaponHits++;
    }

    public void RecordCoconutImpact(bool successful)
    {
        if (successful) SuccessfulCoconutHits++;
        else BlockedCoconutHits++;
        RecordWeaponImpact(successful);
    }

    public bool TryApplyStatus(HeldItemKind kind, float duration)
    {
        if (ShieldRemaining > 0f || Time.time < nextHitAllowed || Motor == null)
            return false;
        LoseFruit();
        ActiveStatus = kind;
        statusUntil = Time.time + Mathf.Max(0f, duration);
        nextHitAllowed = Time.time + Mathf.Max(0f, HitImmunitySeconds);
        if (kind == HeldItemKind.Goooze)
        {
            slowUntil = Mathf.Max(slowUntil, statusUntil);
            slowMultiplier = 0.38f;
            Motor.ApplyHit(0.30f);
        }
        else if (kind == HeldItemKind.Trashcan)
        {
            slowUntil = Mathf.Max(slowUntil, statusUntil);
            slowMultiplier = 0.62f;
            Motor.ApplyHit(0.45f);
        }
        else Motor.ApplyHit(kind == HeldItemKind.GrittyLitter ? 0.55f : 0.15f);
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null && (kind == HeldItemKind.Trashcan ||
                             kind == HeldItemKind.GrittyLitter ||
                             kind == HeldItemKind.Goooze))
            body.linearVelocity *= kind == HeldItemKind.GrittyLitter ? 0.32f :
                kind == HeldItemKind.Trashcan ? 0.48f : 0.55f;
        BuildStatusVisual(kind);
        CoconutHitEffect.Spawn(transform, true, kind);
        return true;
    }

    private void BuildStatusVisual(HeldItemKind kind)
    {
        if (statusVisual != null) Destroy(statusVisual);
        float diameter = kind == HeldItemKind.Goooze ? 1.55f :
            kind == HeldItemKind.GrittyLitter ? 1.08f : 0.92f;
        Transform icon = WeaponVisual.Mount(transform, kind, diameter,
            kind == HeldItemKind.Goooze ? 0.55f : 1.6f);
        if (icon != null) statusVisual = icon.gameObject;
    }

    public bool TryApplyFlash(float seconds)
    {
        if (ShieldRemaining > 0f) return false;
        LoseFruit();
        flashUntil = Mathf.Max(flashUntil, Time.time + Mathf.Max(0f, seconds));
        CoconutHitEffect.Spawn(transform, true, HeldItemKind.CameraFlash);
        return true;
    }

    private void ApplyGlobalAttack(HeldItemKind kind)
    {
        RacerProgress me = GetComponent<RacerProgress>();
        RaceDirector race = me == null ? null : me.Director;
        if (race == null || race.Racers == null) return;
        if (kind == HeldItemKind.CameraFlash) race.RecordFlashUse();
        int hits = 0;
        foreach (RacerProgress racer in race.Racers)
        {
            if (racer == null || racer.gameObject == gameObject ||
                !racer.gameObject.activeInHierarchy) continue;
            ItemHolder victim = racer.GetComponent<ItemHolder>();
            if (victim == null) continue;
            bool hit = kind == HeldItemKind.CameraFlash ?
                victim.TryApplyFlash(3.25f) :
                victim.TryApplyStatus(HeldItemKind.Stumpy, Powered ? 1.85f : 1.5f);
            if (hit) hits++;
            RecordWeaponImpact(hit, globalAttack: true);
            if (!hit) CoconutHitEffect.Spawn(victim.transform, false);
        }
        // Reward a well-timed flash without extending anyone's blackout.
        if (Powered && kind == HeldItemKind.CameraFlash && hits > 0)
            RewardBoost(Mathf.Min(2f, .4f * hits));
    }

    private bool TrySteal(out HeldItemKind stolen)
    {
        stolen = HeldItemKind.None;
        RacerProgress me = GetComponent<RacerProgress>();
        RaceDirector race = me == null ? null : me.Director;
        if (race == null || race.Racers == null) return false;
        ItemHolder target = null;
        // The PS1 manual establishes the steal but not a distance limit.
        // Search the whole active race so the Totem is useful across the track.
        float best = float.PositiveInfinity;
        foreach (RacerProgress racer in race.Racers)
        {
            if (racer == null || racer.gameObject == gameObject ||
                !racer.gameObject.activeInHierarchy) continue;
            ItemHolder candidate = racer.GetComponent<ItemHolder>();
            if (candidate == null || candidate.HeldItem == HeldItemKind.None ||
                candidate.ShieldRemaining > 0f) continue;
            Vector3 offset = candidate.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude >= best) continue;
            target = candidate;
            best = offset.sqrMagnitude;
        }
        if (target == null) return false;
        stolen = target.HeldItem;
        target.HeldItem = HeldItemKind.None;
        target.LoseFruit();
        RecordWeaponImpact(true);
        CoconutHitEffect.Spawn(target.transform, true, HeldItemKind.TotemMagic);
        return true;
    }

    private bool TryWarpAhead()
    {
        RacerProgress me = GetComponent<RacerProgress>();
        RaceDirector race = me == null ? null : me.Director;
        Rigidbody body = GetComponent<Rigidbody>();
        if (race == null || race.Racers == null || race.Checkpoints == null ||
            body == null || me.Finished) return false;
        int myPlace = race.GetPlace(me);
        if (myPlace <= 1) return false;
        RacerProgress next = null;
        foreach (RacerProgress rival in race.Racers)
        {
            if (rival != null && rival != me && !rival.Finished &&
                rival.gameObject.activeInHierarchy &&
                race.GetPlace(rival) == myPlace - 1)
            {
                next = rival;
                break;
            }
        }
        if (next == null) return false;

        Vector3 forward = next.transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
        forward.Normalize();
        float warpDistance = 5f;
        // Stay on the near side of the next gate so normal trigger handling can
        // advance the warp recipient after the teleport.
        if (next.NextCheckpoint < race.Checkpoints.Length &&
            race.Checkpoints[next.NextCheckpoint] != null)
        {
            Vector3 toGate = race.Checkpoints[next.NextCheckpoint].position -
                next.transform.position;
            toGate.y = 0f;
            float ahead = Vector3.Dot(toGate, forward);
            if (ahead > 0f && ahead < 7f)
                warpDistance = Mathf.Max(0.5f, ahead - 2f);
        }
        KartRespawn route = next.GetComponent<KartRespawn>();
        if (route == null || !TryRoadWarpPose(next.transform.position,
                route.Waypoints, warpDistance, out Vector3 destination,
                out forward)) return false;
        float nextScore = next.GetProgressScore(race.Checkpoints,
            race.CheckpointsPerLap);
        me.WarpAheadOf(next, nextScore);
        body.position = destination;
        body.rotation = Quaternion.LookRotation(forward, Vector3.up);
        Rigidbody nextBody = next.GetComponent<Rigidbody>();
        float nextSpeed = nextBody == null ? 10f :
            Mathf.Max(10f, Vector3.Dot(nextBody.linearVelocity, forward));
        body.linearVelocity = forward * nextSpeed;
        body.angularVelocity = Vector3.zero;
        return true;
    }

    private static bool TryRoadWarpPose(Vector3 rivalPosition,
        Transform[] waypoints, float advance, out Vector3 destination,
        out Vector3 forward)
    {
        destination = Vector3.zero;
        forward = Vector3.forward;
        if (waypoints == null || waypoints.Length < 2) return false;
        int nearest = -1;
        float nearestFraction = 0f;
        float best = float.PositiveInfinity;
        for (int i = 0; i < waypoints.Length; i++)
        {
            Transform a = waypoints[i];
            Transform b = waypoints[(i + 1) % waypoints.Length];
            if (a == null || b == null) continue;
            Vector3 edge = b.position - a.position;
            edge.y = 0f;
            if (edge.sqrMagnitude < 0.01f) continue;
            Vector3 offset = rivalPosition - a.position;
            offset.y = 0f;
            float fraction = Mathf.Clamp01(Vector3.Dot(offset, edge) /
                edge.sqrMagnitude);
            Vector3 point = Vector3.Lerp(a.position, b.position, fraction);
            Vector3 gap = rivalPosition - point;
            gap.y = 0f;
            if (gap.sqrMagnitude >= best) continue;
            nearest = i;
            nearestFraction = fraction;
            best = gap.sqrMagnitude;
        }
        if (nearest < 0) return false;

        int segment = nearest;
        float t = nearestFraction;
        for (int step = 0; step <= waypoints.Length; step++)
        {
            Transform a = waypoints[segment];
            Transform b = waypoints[(segment + 1) % waypoints.Length];
            if (a == null || b == null) return false;
            Vector3 edge = b.position - a.position;
            float length = edge.magnitude;
            if (length < 0.01f) return false;
            float available = (1f - t) * length;
            if (advance <= available)
            {
                t += advance / length;
                destination = Vector3.Lerp(a.position, b.position, t) +
                    Vector3.up * 0.85f;
                forward = edge;
                forward.y = 0f;
                forward.Normalize();
                return true;
            }
            advance -= available;
            segment = (segment + 1) % waypoints.Length;
            t = 0f;
        }
        return false;
    }

    private void EnsureShieldVisual()
    {
        if (shieldRoot == null)
        {
            shieldRoot = new GameObject("Orbiting shield plates").transform;
            shieldRoot.SetParent(transform, false);
            var guard = Instantiate(Resources.Load<GameObject>("ShieldGuard"),shieldRoot,false);
            shieldMaterial = new Material(Resources.Load<Shader>("PrismaticShield"));
            var surface = guard.GetComponentInChildren<MeshRenderer>();
            surface.sharedMaterial = shieldMaterial;
            surface.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            surface.receiveShadows = false;
        }
        shieldImpactAt = float.NegativeInfinity;
        AnimateShield();
    }

    internal static Mesh CreateShieldBandMesh()
    {
        const int segments = 32;
        const int tubeSides = 6;
        Vector3[] vertices = new Vector3[segments * tubeSides];
        int[] triangles = new int[segments * tubeSides * 6];
        for (int segment = 0; segment < segments; segment++)
        {
            float angle = segment * Mathf.PI * 2f / segments;
            float x = Mathf.Cos(angle);
            float z = Mathf.Sin(angle);
            for (int side = 0; side < tubeSides; side++)
            {
                float tube = side * Mathf.PI * 2f / tubeSides;
                float radial = 1f + Mathf.Cos(tube) * 0.043f;
                vertices[segment * tubeSides + side] = new Vector3(
                    x * radial, Mathf.Sin(tube) * 0.043f, z * radial);
                int nextSegment = (segment + 1) % segments;
                int nextSide = (side + 1) % tubeSides;
                int index = (segment * tubeSides + side) * 6;
                triangles[index] = segment * tubeSides + side;
                triangles[index + 1] = segment * tubeSides + nextSide;
                triangles[index + 2] = nextSegment * tubeSides + side;
                triangles[index + 3] = segment * tubeSides + nextSide;
                triangles[index + 4] = nextSegment * tubeSides + nextSide;
                triangles[index + 5] = nextSegment * tubeSides + side;
            }
        }
        Mesh mesh = new Mesh { name = "Shield Smooth Energy Band" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private void OnDestroy()
    {
        if (Motor != null) Motor.ItemTopSpeedMultiplier = 1f;
        if (Motor != null) Motor.ItemSteeringMultiplier = 1f;
        if (Motor != null) Motor.ItemSpinDegreesPerSecond = 0f;
        if (shieldMaterial != null) Destroy(shieldMaterial);
    }
}
