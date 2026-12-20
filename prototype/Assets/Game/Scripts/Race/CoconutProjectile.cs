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
    private bool ricocheted;
    private bool spent;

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
        if (spent || (roadFollower != null && roadFollower.IsSurface(collision.collider))) return;
        ItemHolder target = collision.collider.GetComponentInParent<ItemHolder>();
        if (target != null)
        {
            if (target == Owner && !ricocheted) return;
            spent = true;
            bool hit = target.TryApplyHit(HitDuration);
            // A returning shot can stun its shooter but earns no attack credit.
            if (Owner != null && target != Owner) Owner.RecordCoconutImpact(hit);
            CoconutHitEffect.Spawn(target.transform, hit);
        }
        else if (collision.rigidbody == null)
        {
            // Reflect only the planar heading. The road follower controls Y
            // across ramps and low curbs, independent of wall slope.
            for (int i = 0; i < collision.contactCount; i++)
            {
                Vector3 normal = collision.GetContact(i).normal;
                normal.y = 0f;
                if (normal.sqrMagnitude < 0.001f) continue;
                normal.Normalize();
                // Adjacent wall segments can both report the same impact.
                if (Vector3.Dot(travelDirection, normal) >= 0f) continue;
                travelDirection = Vector3.Reflect(travelDirection, normal).normalized;
                body.linearVelocity = travelDirection * Speed + Vector3.up * body.linearVelocity.y;
                if (!ricocheted && Owner != null)
                {
                    Collider projectile = GetComponent<Collider>();
                    foreach (Collider ownerCollider in Owner.GetComponentsInChildren<Collider>())
                        Physics.IgnoreCollision(projectile, ownerCollider, false);
                }
                ricocheted = true;
                break;
            }
            return;
        }
        spent = true;
        Destroy(gameObject);
    }
}
