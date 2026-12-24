using UnityEngine;

/// <summary>
/// Keeps moving weapons above the sculpted road without treating each ramp as
/// a projectile impact. Kart and barrier collisions remain physical.
/// </summary>
public sealed class ProjectileRoadFollower
{
    private readonly Collider road;
    private readonly Collider ground;

    public ProjectileRoadFollower(Collider projectileCollider)
    {
        GameObject roadObject = GameObject.Find("Raceway Road");
        GameObject groundObject = GameObject.Find("Ground");
        road = roadObject == null ? null : roadObject.GetComponent<Collider>();
        ground = groundObject == null ? null : groundObject.GetComponent<Collider>();
        if (projectileCollider == null) return;
        if (road != null) Physics.IgnoreCollision(projectileCollider, road);
        if (ground != null) Physics.IgnoreCollision(projectileCollider, ground);
    }

    public bool IsSurface(Collider other) => other == road || other == ground;

    public bool HasRicocheted { get; private set; }

    // Only reflect the planar heading. Ramp tracking owns vertical motion.
    public bool TryRicochet(Collision collision, Rigidbody body, ItemHolder owner,
        float speed, ref Vector3 direction)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 normal = collision.GetContact(i).normal;
            normal.y = 0f;
            if (normal.sqrMagnitude < 0.001f) continue;
            normal.Normalize();
            // Adjacent wall segments can both report the same impact.
            if (Vector3.Dot(direction, normal) >= 0f) continue;
            direction = Vector3.Reflect(direction, normal).normalized;
            body.linearVelocity = direction * speed + Vector3.up * body.linearVelocity.y;
            if (!HasRicocheted && owner != null)
            {
                Collider projectile = body.GetComponent<Collider>();
                foreach (Collider ownCollider in owner.GetComponentsInChildren<Collider>())
                    Physics.IgnoreCollision(projectile, ownCollider, false);
            }
            HasRicocheted = true;
            return true;
        }
        return false;
    }

    public bool TrySurfaceY(Vector3 position, out float y)
    {
        Ray ray = new Ray(position + Vector3.up * 8f, Vector3.down);
        if (road != null && road.Raycast(ray, out RaycastHit roadHit, 25f))
        {
            y = roadHit.point.y;
            return true;
        }
        if (ground != null && ground.Raycast(ray, out RaycastHit groundHit, 25f))
        {
            y = groundHit.point.y;
            return true;
        }
        y = position.y;
        return false;
    }

    public float VerticalSpeed(Vector3 position, Vector3 horizontalVelocity,
        float hoverHeight, float deltaTime)
    {
        if (!TrySurfaceY(position + horizontalVelocity * deltaTime,
                out float surfaceY)) return 0f;
        float targetY = surfaceY + hoverHeight;
        return Mathf.Clamp((targetY - position.y) /
            Mathf.Max(0.001f, deltaTime), -30f, 30f);
    }
}
