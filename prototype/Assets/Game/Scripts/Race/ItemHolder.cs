using UnityEngine;

public enum HeldItemKind
{
    None,
    Coconut,
    Shield,
    Bubble,
    Jellyfish,
    Powder
}

public sealed class ItemHolder : MonoBehaviour
{
    public KartMotor Motor;
    public HeldItemKind HeldItem { get; private set; }
    public bool HasItem => HeldItem != HeldItemKind.None;
    public HeldItemKind LastUsedItemKind { get; private set; }
    public float LastUsedItemTime { get; private set; } = float.NegativeInfinity;
    public bool LastUsedItemBackward { get; private set; }
    public float HitImmunitySeconds = 1f;
    public float ShieldDurationSeconds = 4f;
    public float ShieldTopSpeedMultiplier = 1.18f;
    public float ShieldRemaining { get; private set; }
    public float SlowRemaining => Mathf.Max(0f, slowUntil - Time.time);
    public int SuccessfulCoconutHits { get; private set; }
    public int BlockedCoconutHits { get; private set; }
    public int SuccessfulWeaponHits { get; private set; }
    public int BlockedWeaponHits { get; private set; }

    private float nextHitAllowed;
    private float slowUntil;
    private float slowMultiplier = 1f;
    private Renderer[] shieldRings;
    private Transform shieldRoot;
    private Material shieldMaterial;

    private void Awake()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
    }

    private void Update()
    {
        if (ShieldRemaining > 0f)
            ShieldRemaining = Mathf.Max(0f, ShieldRemaining - Time.deltaTime);
        if (Motor != null)
            Motor.ItemTopSpeedMultiplier = (ShieldRemaining > 0f
                ? ShieldTopSpeedMultiplier : 1f) *
                (SlowRemaining > 0f ? slowMultiplier : 1f);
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

    public void UseHeldItem(bool fireBackward = false)
    {
        if (!HasItem) return;
        HeldItemKind item = HeldItem;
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
            RearPowderHazard.Spawn(this);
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
        if (Motor != null) Motor.ItemTopSpeedMultiplier = 1f;
        if (shieldMaterial != null) Destroy(shieldMaterial);
    }
}
