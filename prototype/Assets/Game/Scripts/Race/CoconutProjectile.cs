using UnityEngine;

public sealed class CoconutProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float HitDuration = 1.2f;
    public float Lifetime = 5f;
    public float Speed = 28f;
    public float AimRange = 45f;
    public float TurnDegreesPerSecond = 90f;

    private Rigidbody body;
    private ItemHolder target;
    private float nextTargetSearch;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.constraints = RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    private void Start()
    {
        Destroy(gameObject, Lifetime);
    }

    private void FixedUpdate()
    {
        if (Owner == null) return;
        if (target == null && Time.time >= nextTargetSearch)
        {
            target = FindTarget();
            nextTargetSearch = Time.time + 0.2f;
        }

        Vector3 direction = body.linearVelocity;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.01f) direction = Owner.transform.forward;
        direction.Normalize();
        if (target != null)
        {
            Vector3 toTarget = target.transform.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.01f)
                direction = Vector3.RotateTowards(direction, toTarget.normalized,
                    TurnDegreesPerSecond * Mathf.Deg2Rad * Time.fixedDeltaTime, 0f);
        }
        body.linearVelocity = direction * Speed;
        transform.rotation = Quaternion.LookRotation(direction);
    }

    private ItemHolder FindTarget()
    {
        ItemHolder nearest = null;
        float bestSqrDistance = AimRange * AimRange;
        Vector3 origin = transform.position;
        Vector3 forward = Owner.transform.forward;
        foreach (ItemHolder candidate in FindObjectsByType<ItemHolder>(FindObjectsSortMode.None))
        {
            if (candidate == Owner) continue;
            Vector3 offset = candidate.transform.position - origin;
            offset.y = 0f;
            float sqrDistance = offset.sqrMagnitude;
            if (sqrDistance >= bestSqrDistance || sqrDistance < 0.01f) continue;
            if (Vector3.Dot(forward, offset.normalized) < 0.35f) continue;
            nearest = candidate;
            bestSqrDistance = sqrDistance;
        }
        return nearest;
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
