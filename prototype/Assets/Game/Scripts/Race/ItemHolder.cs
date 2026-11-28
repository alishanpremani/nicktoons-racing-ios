using UnityEngine;

public sealed class ItemHolder : MonoBehaviour
{
    public KartMotor Motor;
    public bool HasItem { get; private set; }
    public float HitImmunitySeconds = 1f;

    private float nextHitAllowed;

    private void Awake()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
    }

    public bool TryCollect()
    {
        if (HasItem) return false;
        HasItem = true;
        return true;
    }

    public void UseHeldItem()
    {
        if (!HasItem) return;
        HasItem = false;

        // First graybox item: a straight coconut projectile. More item families
        // will be added after the basic race loop is validated on the phone.
        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.name = "Coconut Projectile";
        projectile.transform.localScale = Vector3.one * 0.7f;
        projectile.transform.position = transform.position + transform.forward * 2f + Vector3.up * 0.35f;
        Rigidbody body = projectile.AddComponent<Rigidbody>();
        body.mass = 0.7f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.linearVelocity = transform.forward * 25f +
            (Motor != null ? GetComponent<Rigidbody>().linearVelocity : Vector3.zero);
        CoconutProjectile coconut = projectile.AddComponent<CoconutProjectile>();
        coconut.Owner = this;
        Collider projectileCollider = projectile.GetComponent<Collider>();
        foreach (Collider ownerCollider in GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(projectileCollider, ownerCollider);
    }

    public bool TryApplyHit(float stunSeconds)
    {
        if (Time.time < nextHitAllowed || Motor == null) return false;
        Motor.ApplyHit(stunSeconds);
        nextHitAllowed = Time.time + Mathf.Max(0f, HitImmunitySeconds);
        return true;
    }
}
