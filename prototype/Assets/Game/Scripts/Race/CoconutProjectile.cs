using UnityEngine;

public sealed class CoconutProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float HitDuration = 1.2f;
    public float Lifetime = 5f;
    public float Speed;

    private Rigidbody body;
    private Vector3 travelDirection;
    private ProjectileRoadFollower roadFollower;
    private float hoverHeight;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
    }

    private void Start()
    {
        travelDirection = body.linearVelocity.sqrMagnitude > 0.01f
            ? body.linearVelocity.normalized : transform.forward;
        travelDirection.y = 0f;
        travelDirection.Normalize();
        Collider collider = GetComponent<Collider>();
        hoverHeight = collider == null ? 0.45f :
            collider.bounds.extents.y + 0.04f;
        roadFollower = new ProjectileRoadFollower(collider);
        Destroy(gameObject, Lifetime);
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
        if (roadFollower != null &&
            roadFollower.IsSurface(collision.collider)) return;
        ItemHolder target = collision.collider.GetComponentInParent<ItemHolder>();
        if (target == Owner) return;
        if (target != null)
        {
            bool hit = target.TryApplyHit(HitDuration);
            if (Owner != null) Owner.RecordCoconutImpact(hit);
            CoconutHitEffect.Spawn(target.transform, hit);
        }
        Destroy(gameObject);
    }
}
