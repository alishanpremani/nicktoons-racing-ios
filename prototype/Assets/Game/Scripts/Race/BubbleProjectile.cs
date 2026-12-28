using UnityEngine;

/// <summary>Straight bubble that briefly traps one racer. The kart stays on the flat physics plane.</summary>
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class BubbleProjectile : MonoBehaviour
{
    private void OnEnable() => ProjectileThreat.Register(this);
    private void OnDisable() => ProjectileThreat.Remove(this);
    private float expiresAt = float.PositiveInfinity;
    internal Rigidbody FlightBody => body;
    internal float LifeLeft => expiresAt - Time.time;
    internal bool CanHit(ItemHolder racer) => !spent && Owner != racer;

    public ItemHolder Owner;
    public bool CanCollectPickups => isActiveAndEnabled && !spent && !returned && !RearShot;
    public bool RearShot;
    public float Speed;
    public float Lifetime = 12f;
    public float TrapSeconds = 1.4f;

    private Rigidbody body;
    private Vector3 direction;
    private ProjectileRoadFollower roadFollower;
    private float hoverHeight;
    private bool powered, returned, spent;

    public static void Spawn(ItemHolder owner, bool fireBackward = false)
    {
        Vector3 direction = fireBackward ? -owner.transform.forward : owner.transform.forward;
        direction.y = 0f;
        direction.Normalize();
        GameObject bubble = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bubble.name = "SpongeBob Bubble";
        bubble.transform.position = owner.transform.position + direction * 2f +
            Vector3.up * 0.55f;
        bubble.transform.localScale = Vector3.one * (owner.Powered ? 1.55f : 1.18f);
        bubble.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        if (WeaponVisual.Mount(bubble.transform, HeldItemKind.Bubble, 1f, powered: owner.Powered) != null)
            bubble.GetComponent<Renderer>().enabled = false;
        Rigidbody body = bubble.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.mass = 0.2f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        BubbleProjectile projectile = bubble.AddComponent<BubbleProjectile>();
        projectile.Owner = owner;
        projectile.RearShot = fireBackward;
        projectile.powered = owner.Powered;
        if (projectile.powered) projectile.TrapSeconds = 2.1f;
        projectile.Speed = owner.Motor.ProjectileSpeedMetersPerSecond;
        body.linearVelocity = direction * projectile.Speed;
        Collider collider = bubble.GetComponent<Collider>();
        foreach (Collider ownCollider in owner.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(collider, ownCollider);
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        ProjectilePickup.Attach(this);
        direction = transform.forward;
        direction.y = 0f;
        direction.Normalize();
        Collider collider = GetComponent<Collider>();
        hoverHeight = collider == null ? 0.65f :
            collider.bounds.extents.y + 0.06f;
        roadFollower = new ProjectileRoadFollower(collider);
        expiresAt = Time.time + Lifetime;
        Destroy(gameObject, Lifetime);
    }

    private void FixedUpdate()
    {
        Vector3 horizontal = direction * Speed;
        float vertical = roadFollower == null ? 0f :
            roadFollower.VerticalSpeed(body.position, horizontal, hoverHeight,
                Time.fixedDeltaTime);
        body.linearVelocity = horizontal + Vector3.up * vertical;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isActiveAndEnabled || spent || (roadFollower != null && roadFollower.IsSurface(collision.collider))) return;
        if (ProjectileThreat.TryIntercept(this, Owner, collision.rigidbody)) return;
        ItemHolder victim = collision.collider.GetComponentInParent<ItemHolder>();
        if (victim == Owner) return;
        if (victim && ProjectileReturn.TryReflect(victim, body, Speed,
            ref Owner, ref direction, ref returned)) return;
        spent = true;
        if (victim != null)
        {
            bool hit = victim.TryApplyHit(TrapSeconds);
            if (Owner != null) Owner.RecordWeaponImpact(hit);
            if (hit)
            {
                ShowTrap(victim.transform, TrapSeconds);
                if (powered)
                {
                    // Stop planar movement while allowing gravity to finish a ramp jump.
                    var kart = victim.GetComponent<Rigidbody>();
                    kart.linearVelocity = Vector3.up * kart.linearVelocity.y;
                    PoweredImpact.Foam(victim.transform, TrapSeconds);
                }
            }
            else CoconutHitEffect.Spawn(victim.transform, false);
        }
        Destroy(gameObject);
    }

    private void ShowTrap(Transform victim, float seconds)
    {
        Transform shell = WeaponVisual.Mount(victim, HeldItemKind.Bubble, 2.95f, 0.55f, powered: powered);
        if (shell != null) Destroy(shell.gameObject, seconds);
    }
}
