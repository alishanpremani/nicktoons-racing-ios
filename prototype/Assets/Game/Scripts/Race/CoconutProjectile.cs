using UnityEngine;

public sealed class CoconutProjectile : MonoBehaviour
{
    private void OnEnable() => ProjectileThreat.Register(this);
    private void OnDisable() => ProjectileThreat.Remove(this);
    private float expiresAt = float.PositiveInfinity;
    internal Rigidbody FlightBody => body;
    internal float LifeLeft => expiresAt - Time.time;
    internal bool CanHit(ItemHolder racer) => !spent &&
        (Owner != racer || (!returned && roadFollower.HasRicocheted));

    public ItemHolder Owner;
    public bool CanCollectPickups => isActiveAndEnabled && !spent && !returned && !RearShot;
    public bool RearShot;
    public bool Powered;
    public float Lifetime = 15f;
    public float Speed;

    private Rigidbody body;
    private Vector3 travelDirection;
    private ProjectileRoadFollower roadFollower;
    private float hoverHeight;
    private bool spent, returned;
    private static Material fire;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
        travelDirection = body.linearVelocity.sqrMagnitude > 0.01f
            ? body.linearVelocity.normalized : transform.forward;
        travelDirection.y = 0f;
        travelDirection.Normalize();
        Collider collider = GetComponent<Collider>();
        hoverHeight = collider == null ? 0.45f :
            collider.bounds.extents.y + 0.04f;
        roadFollower = new ProjectileRoadFollower(collider);
    }

    private void Start()
    {
        ProjectilePickup.Attach(this);
        expiresAt = Time.time + Lifetime;
        Destroy(gameObject, Lifetime);
        if (!Powered) return;

        // TrailRenderer keeps the wake on the travelled path, including banks.
        if (!fire) fire = new Material(Resources.Load<Shader>("GoldenWake"));
        var wake = gameObject.AddComponent<TrailRenderer>();
        wake.sharedMaterial = fire;
        wake.time = .16f;
        wake.minVertexDistance = .15f;
        wake.startWidth = .95f;
        wake.endWidth = .08f;
        wake.numCornerVertices = 2;
        wake.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        wake.receiveShadows = false;
        wake.textureMode = LineTextureMode.Stretch;
    }

    private void FixedUpdate()
    {
        Vector3 horizontal = travelDirection * Speed;
        float vertical = roadFollower == null ? 0f :
            roadFollower.VerticalSpeed(body.position, horizontal, hoverHeight,
                Time.fixedDeltaTime);
        body.linearVelocity = horizontal + Vector3.up * vertical;
        transform.Rotate(Vector3.right, 500f * Time.fixedDeltaTime, Space.Self);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isActiveAndEnabled || spent || (roadFollower != null && roadFollower.IsSurface(collision.collider))) return;
        if (ProjectileThreat.TryIntercept(this, Owner, collision.rigidbody)) return;
        ItemHolder target = collision.collider.GetComponentInParent<ItemHolder>();
        if (target != null)
        {
            if (target == Owner && (returned || !roadFollower.HasRicocheted)) return;
            if (ProjectileReturn.TryReflect(target, body, Speed,
                ref Owner, ref travelDirection, ref returned)) return;
            spent = true;
            bool hit = target.TryApplyFlip();
            // A returning shot can stun its shooter but earns no attack credit.
            if (Owner != null && target != Owner) Owner.RecordCoconutImpact(hit);
            CoconutHitEffect.Spawn(target.transform, hit);
        }
        else if (collision.rigidbody == null)
        {
            roadFollower.TryRicochet(collision, body, Owner, Speed, ref travelDirection);
            return;
        }
        spent = true;
        Destroy(gameObject);
    }
}
