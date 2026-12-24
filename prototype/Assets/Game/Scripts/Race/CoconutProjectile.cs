using UnityEngine;

public sealed class CoconutProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float Lifetime = 5f;
    public float Speed;

    private Rigidbody body;
    private Vector3 travelDirection;
    private ProjectileRoadFollower roadFollower;
    private float hoverHeight;
    private bool spent;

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
            if (target == Owner && !roadFollower.HasRicocheted) return;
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
