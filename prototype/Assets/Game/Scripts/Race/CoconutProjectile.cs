using UnityEngine;

public sealed class CoconutProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float HitDuration = 1.2f;
    public float Lifetime = 5f;
    public float Speed = 28f;

    private Rigidbody body;
    private Vector3 travelDirection;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Start()
    {
        travelDirection = body.linearVelocity.sqrMagnitude > 0.01f
            ? body.linearVelocity.normalized : transform.forward;
        travelDirection.y = 0f;
        travelDirection.Normalize();
        Destroy(gameObject, Lifetime);
    }

    private void FixedUpdate()
    {
        body.linearVelocity = travelDirection * Speed;
        transform.Rotate(Vector3.right, 500f * Time.fixedDeltaTime, Space.Self);
    }

    private void OnCollisionEnter(Collision collision)
    {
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
