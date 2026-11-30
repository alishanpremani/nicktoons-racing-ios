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
    public HeldItemKind HeldItem { get; private set; }
    public bool HasItem => HeldItem != HeldItemKind.None;
    public bool CanFireBackward => HeldItem == HeldItemKind.Coconut ||
        HeldItem == HeldItemKind.Bubble || HeldItem == HeldItemKind.Powder ||
        HeldItem == HeldItemKind.Trashcan || HeldItem == HeldItemKind.GrittyLitter ||
        HeldItem == HeldItemKind.Goooze;
    public HeldItemKind LastUsedItemKind { get; private set; }
    public float LastUsedItemTime { get; private set; } = float.NegativeInfinity;
    public bool LastUsedItemBackward { get; private set; }
    public string LastItemResult { get; private set; }
    public float LastItemResultTime { get; private set; } = float.NegativeInfinity;
    public float HitImmunitySeconds = 1f;
    public float ShieldDurationSeconds = 4f;
    public float ShieldTopSpeedMultiplier = 1.18f;
    public float ShieldRemaining { get; private set; }
    public float SlowRemaining => Mathf.Max(0f, slowUntil - Time.time);
    public float FlashRemaining => Mathf.Max(0f, flashUntil - Time.time);
    public float StatusRemaining => Mathf.Max(0f, statusUntil - Time.time);
    public HeldItemKind ActiveStatus { get; private set; }
    public int SuccessfulCoconutHits { get; private set; }
    public int BlockedCoconutHits { get; private set; }
    public int SuccessfulWeaponHits { get; private set; }
    public int BlockedWeaponHits { get; private set; }

    private float nextHitAllowed;
    private float slowUntil;
    private float flashUntil;
    private float statusUntil;
    private float slowMultiplier = 1f;
    private Renderer[] shieldRings;
    private Transform shieldRoot;
    private Material shieldMaterial;
    private GameObject statusVisual;
    private Material statusMaterial;
    private HeldItemKind pendingRearItem;
    private RearPowderHazard pendingPowder;
    private RearStatusHazard pendingStatus;

    private void Awake()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
    }

    private void Update()
    {
        if (pendingRearItem != HeldItemKind.None &&
            (Time.timeScale <= 0f || !isActiveAndEnabled || HeldItem != pendingRearItem))
            CancelItemUse();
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
                (ActiveStatus == HeldItemKind.GrittyLitter ? 430f :
                 ActiveStatus == HeldItemKind.Stumpy ? 510f :
                 ActiveStatus == HeldItemKind.Goooze ?
                    Mathf.Sin(Time.time * 11f) * 280f : 0f) : 0f;
        }
        if (StatusRemaining <= 0f && ActiveStatus != HeldItemKind.None)
        {
            ActiveStatus = HeldItemKind.None;
            if (statusVisual != null) Destroy(statusVisual);
            if (statusMaterial != null) Destroy(statusMaterial);
            statusVisual = null;
            statusMaterial = null;
        }
        if (statusVisual != null && ActiveStatus == HeldItemKind.Goooze)
            statusVisual.transform.localPosition = new Vector3(0f,
                0.55f + 0.1f * Mathf.Sin(Time.time * 9f), 0f);
        if (shieldRings != null)
        {
            bool visible = ShieldRemaining > 0f;
            foreach (Renderer segment in shieldRings) segment.enabled = visible;
            if (visible) shieldRoot.Rotate(0f, 65f * Time.deltaTime, 0f, Space.Self);
        }
    }

    public bool TryCollect(HeldItemKind item = HeldItemKind.Coconut)
    {
        if (HasItem || item == HeldItemKind.None) return false;
        HeldItem = item;
        return true;
    }

    private bool CanUseItem()
    {
        if (Time.timeScale <= 0f || !isActiveAndEnabled) return false;
        RacerProgress racer = GetComponent<RacerProgress>();
        return racer == null || racer.Director == null || racer.Director.RaceActive;
    }

    // Touch press begins a held rear trap. Other items fire immediately.
    public void BeginItemUse(bool fireBackward = false)
    {
        if (!HasItem || !CanUseItem() || pendingRearItem != HeldItemKind.None) return;
        if (HeldItem == HeldItemKind.Powder)
            pendingPowder = RearPowderHazard.BeginPreview(this);
        else if (HeldItem == HeldItemKind.Trashcan || HeldItem == HeldItemKind.Goooze)
            pendingStatus = RearStatusHazard.BeginPreview(this, HeldItem);
        else
        {
            UseHeldItem(fireBackward);
            return;
        }
        if (pendingPowder != null || pendingStatus != null)
            pendingRearItem = HeldItem;
    }

    // Touch release places the same hazard shown during the hold.
    public void EndItemUse()
    {
        if (pendingRearItem == HeldItemKind.None) return;
        // A lap finish can change RaceActive on the same frame as finger-up.
        // A trap already being dragged should still be placed on that release.
        if (Time.timeScale <= 0f || !isActiveAndEnabled || HeldItem != pendingRearItem)
        {
            CancelItemUse();
            return;
        }
        UseHeldItem(false, true);
    }

    // A separate button fires an eligible item directly to the rear. Front-only
    // and self-targeted items stay in the slot when that button is pressed.
    public void FireBackward()
    {
        if (!CanFireBackward) return;
        if (pendingRearItem != HeldItemKind.None) EndItemUse();
        else UseHeldItem(true);
    }

    public void CancelItemUse()
    {
        pendingRearItem = HeldItemKind.None;
        if (pendingPowder != null) Destroy(pendingPowder.gameObject);
        if (pendingStatus != null) Destroy(pendingStatus.gameObject);
        pendingPowder = null;
        pendingStatus = null;
    }

    public void UseHeldItem(bool fireBackward = false)
    {
        if (fireBackward && !CanFireBackward) return;
        UseHeldItem(fireBackward, false);
    }

    private void UseHeldItem(bool fireBackward, bool releasePendingTrap)
    {
        if (!HasItem || (!releasePendingTrap && !CanUseItem())) return;
        HeldItemKind item = HeldItem;
        RearPowderHazard heldPowder = pendingRearItem == item ? pendingPowder : null;
        RearStatusHazard heldStatus = pendingRearItem == item ? pendingStatus : null;
        pendingPowder = null;
        pendingStatus = null;
        pendingRearItem = HeldItemKind.None;
        // The warp keeps its pickup if no safe same-checkpoint target exists.
        if (item == HeldItemKind.TimeMachine && !TryWarpAhead()) return;
        HeldItemKind stolen = HeldItemKind.None;
        bool stoleItem = item == HeldItemKind.TotemMagic && TrySteal(out stolen);
        HeldItem = HeldItemKind.None;
        // Only the two straight projectiles can use the optional rear aim.
        bool aimBackward = fireBackward &&
            (item == HeldItemKind.Coconut || item == HeldItemKind.Bubble);
        LastUsedItemKind = item;
        LastUsedItemTime = Time.time;
        LastUsedItemBackward = aimBackward;
        if (Motor != null) Motor.NotifyItemUsed();
        if (item == HeldItemKind.Shield)
        {
            ShieldRemaining = Mathf.Max(0f, ShieldDurationSeconds);
            EnsureShieldVisual();
            return;
        }
        if (item == HeldItemKind.Powder)
        {
            if (heldPowder != null) heldPowder.Place();
            else RearPowderHazard.Spawn(this);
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
            JellyfishProjectile.Spawn(this);
            return;
        }
        if (item == HeldItemKind.Crouton)
        {
            ArcCroutonProjectile.Spawn(this);
            return;
        }
        if (item == HeldItemKind.Trashcan || item == HeldItemKind.GrittyLitter ||
            item == HeldItemKind.Goooze)
        {
            if (heldStatus != null) heldStatus.Place();
            else RearStatusHazard.Spawn(this, item);
            LastItemResult = item.ToString().ToUpperInvariant() + " PLACED";
            LastItemResultTime = Time.time;
            return;
        }
        if (item == HeldItemKind.TotemMagic)
        {
            HeldItem = stolen;
            LastItemResult = stoleItem ? "STOLE " + stolen.ToString().ToUpperInvariant() :
                "NO ITEM TO STEAL";
            LastItemResultTime = Time.time;
            CoconutHitEffect.Spawn(transform, stoleItem);
            return;
        }
        if (item == HeldItemKind.CameraFlash || item == HeldItemKind.Stumpy)
        {
            ApplyGlobalAttack(item);
            return;
        }
        if (item == HeldItemKind.TimeMachine)
        {
            CoconutHitEffect.Spawn(transform, true);
            return;
        }

        // The PS1 coconut rolls forward along the ground; homing belongs to
        // the jellyfish item, not the coconut.
        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.name = "Coconut Projectile";
        projectile.transform.localScale = Vector3.one * 0.7f;
        Vector3 direction = aimBackward ? -transform.forward : transform.forward;
        direction.y = 0f;
        direction.Normalize();
        projectile.transform.position = transform.position + direction * 2f;
        Rigidbody body = projectile.AddComponent<Rigidbody>();
        body.mass = 0.7f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.useGravity = false;
        projectile.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        // Do not inherit forward kart velocity on a rear shot: at boost speed
        // it could make the projectile appear to launch forward instead.
        body.linearVelocity = direction * 25f +
            (!aimBackward && Motor != null ? GetComponent<Rigidbody>().linearVelocity : Vector3.zero);
        CoconutProjectile coconut = projectile.AddComponent<CoconutProjectile>();
        coconut.Owner = this;
        Collider projectileCollider = projectile.GetComponent<Collider>();
        foreach (Collider ownerCollider in GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(projectileCollider, ownerCollider);
    }

    public bool TryApplyHit(float stunSeconds)
    {
        if (ShieldRemaining > 0f || Time.time < nextHitAllowed || Motor == null) return false;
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
        slowUntil = Mathf.Max(slowUntil, Time.time + Mathf.Max(0f, durationSeconds));
        slowMultiplier = Mathf.Clamp(speedMultiplier, 0.1f, 1f);
        Motor.ApplyHit(0.08f);
        nextHitAllowed = Time.time + Mathf.Max(0f, HitImmunitySeconds);
        return true;
    }

    public void RecordWeaponImpact(bool successful)
    {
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
        ActiveStatus = kind;
        statusUntil = Time.time + Mathf.Max(0f, duration);
        nextHitAllowed = Time.time + Mathf.Max(0f, HitImmunitySeconds);
        if (kind == HeldItemKind.Goooze)
        {
            slowUntil = Mathf.Max(slowUntil, statusUntil);
            slowMultiplier = 0.55f;
        }
        else if (kind == HeldItemKind.Trashcan)
        {
            slowUntil = Mathf.Max(slowUntil, statusUntil);
            slowMultiplier = 0.82f;
        }
        else Motor.ApplyHit(0.15f);
        BuildStatusVisual(kind);
        CoconutHitEffect.Spawn(transform, true);
        return true;
    }

    private void BuildStatusVisual(HeldItemKind kind)
    {
        if (statusVisual != null) Destroy(statusVisual);
        if (statusMaterial != null) Destroy(statusMaterial);
        PrimitiveType shape = kind == HeldItemKind.Trashcan ? PrimitiveType.Cylinder :
            kind == HeldItemKind.Goooze ? PrimitiveType.Sphere : PrimitiveType.Cube;
        statusVisual = GameObject.CreatePrimitive(shape);
        statusVisual.name = kind + " Impact Status";
        statusVisual.transform.SetParent(transform, false);
        statusVisual.transform.localPosition = kind == HeldItemKind.Goooze ?
            new Vector3(0f, 0.55f, 0f) : new Vector3(0f, 1.45f, 0f);
        statusVisual.transform.localScale = kind == HeldItemKind.Trashcan ?
            new Vector3(0.54f, 0.28f, 0.54f) :
            kind == HeldItemKind.Goooze ?
                new Vector3(1.6f, 0.16f, 1.6f) :
                new Vector3(0.5f, 0.4f, 0.5f);
        Destroy(statusVisual.GetComponent<Collider>());
        statusMaterial = new Material(Shader.Find("Standard"));
        statusMaterial.color = kind == HeldItemKind.Trashcan ?
            new Color(0.43f, 0.50f, 0.55f) :
            kind == HeldItemKind.Goooze ? new Color(0.25f, 0.82f, 0.30f) :
            kind == HeldItemKind.Stumpy ? new Color(0.48f, 0.30f, 0.15f) :
            new Color(0.82f, 0.68f, 0.39f);
        statusVisual.GetComponent<Renderer>().sharedMaterial = statusMaterial;
    }

    public bool TryApplyFlash(float seconds)
    {
        if (ShieldRemaining > 0f) return false;
        flashUntil = Mathf.Max(flashUntil, Time.time + Mathf.Max(0f, seconds));
        CoconutHitEffect.Spawn(transform, true);
        return true;
    }

    private void ApplyGlobalAttack(HeldItemKind kind)
    {
        RacerProgress me = GetComponent<RacerProgress>();
        RaceDirector race = me == null ? null : me.Director;
        if (race == null || race.Racers == null) return;
        foreach (RacerProgress racer in race.Racers)
        {
            if (racer == null || racer.gameObject == gameObject ||
                !racer.gameObject.activeInHierarchy) continue;
            ItemHolder victim = racer.GetComponent<ItemHolder>();
            if (victim == null) continue;
            bool hit = kind == HeldItemKind.CameraFlash ?
                victim.TryApplyFlash(1.25f) :
                victim.TryApplyStatus(HeldItemKind.Stumpy, 1.5f);
            RecordWeaponImpact(hit);
            if (!hit) CoconutHitEffect.Spawn(victim.transform, false);
        }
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
            if (candidate == null || !candidate.HasItem || candidate.ShieldRemaining > 0f) continue;
            Vector3 offset = candidate.transform.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude >= best) continue;
            target = candidate;
            best = offset.sqrMagnitude;
        }
        if (target == null) return false;
        stolen = target.HeldItem;
        target.CancelItemUse();
        target.HeldItem = HeldItemKind.None;
        RecordWeaponImpact(true);
        CoconutHitEffect.Spawn(target.transform, true);
        return true;
    }

    private bool TryWarpAhead()
    {
        RacerProgress me = GetComponent<RacerProgress>();
        RaceDirector race = me == null ? null : me.Director;
        if (race == null || race.Racers == null || race.Checkpoints == null) return false;
        float myScore = me.GetProgressScore(race.Checkpoints, race.CheckpointsPerLap);
        RacerProgress nearest = null;
        float best = float.PositiveInfinity;
        foreach (RacerProgress rival in race.Racers)
        {
            if (rival == null || rival == me || rival.Finished ||
                !rival.gameObject.activeInHierarchy ||
                rival.LapsCompleted != me.LapsCompleted ||
                rival.NextCheckpoint != me.NextCheckpoint) continue;
            float gap = rival.GetProgressScore(race.Checkpoints,
                race.CheckpointsPerLap) - myScore;
            if (gap <= 0f || gap >= best) continue;
            nearest = rival;
            best = gap;
        }
        if (nearest == null || me.NextCheckpoint >= race.Checkpoints.Length ||
            race.Checkpoints[me.NextCheckpoint] == null) return false;
        Vector3 destination = nearest.transform.position + nearest.transform.forward * 5f;
        Vector3 toGate = race.Checkpoints[me.NextCheckpoint].position - nearest.transform.position;
        toGate.y = 0f;
        if (Vector3.Dot(toGate, nearest.transform.forward) < 10f) return false;
        destination.y = transform.position.y;
        Rigidbody body = GetComponent<Rigidbody>();
        if (body == null) return false;
        body.position = destination;
        body.rotation = nearest.transform.rotation;
        body.linearVelocity = nearest.GetComponent<Rigidbody>() == null ?
            nearest.transform.forward * 10f :
            nearest.GetComponent<Rigidbody>().linearVelocity;
        return true;
    }

    private void EnsureShieldVisual()
    {
        if (shieldRings != null) return;
        shieldMaterial = new Material(Shader.Find("Standard"));
        shieldMaterial.color = new Color(0.12f, 0.9f, 1f);
        shieldMaterial.EnableKeyword("_EMISSION");
        shieldMaterial.SetColor("_EmissionColor", new Color(0.02f, 0.35f, 0.5f));
        shieldRoot = new GameObject("Shield Rings").transform;
        shieldRoot.SetParent(transform, false);
        const int segments = 16;
        const int rings = 3;
        shieldRings = new Renderer[segments * rings];
        for (int ring = 0; ring < rings; ring++)
        {
            float height = 0.15f + ring * 0.46f;
            float radius = ring == 1 ? 1.35f : 1.2f;
            for (int segment = 0; segment < segments; segment++)
            {
                float angle = segment * Mathf.PI * 2f / segments;
                GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bar.name = "Shield Ring Segment";
                bar.transform.SetParent(shieldRoot, false);
                bar.transform.localPosition = new Vector3(Mathf.Sin(angle) * radius,
                    height, Mathf.Cos(angle) * radius);
                bar.transform.localRotation = Quaternion.Euler(0f,
                    angle * Mathf.Rad2Deg + 90f, 0f);
                bar.transform.localScale = new Vector3(0.055f, 0.055f,
                    2f * radius * Mathf.Sin(Mathf.PI / segments) + 0.015f);
                bar.GetComponent<Collider>().enabled = false;
                Renderer segmentRenderer = bar.GetComponent<Renderer>();
                segmentRenderer.sharedMaterial = shieldMaterial;
                shieldRings[ring * segments + segment] = segmentRenderer;
            }
        }
    }

    private void OnDestroy()
    {
        CancelItemUse();
        if (Motor != null) Motor.ItemTopSpeedMultiplier = 1f;
        if (Motor != null) Motor.ItemSteeringMultiplier = 1f;
        if (Motor != null) Motor.ItemSpinDegreesPerSecond = 0f;
        if (shieldMaterial != null) Destroy(shieldMaterial);
        if (statusMaterial != null) Destroy(statusMaterial);
    }

    private void OnDisable()
    {
        CancelItemUse();
    }
}
