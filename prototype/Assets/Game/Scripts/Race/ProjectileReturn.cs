using UnityEngine;

internal static class ProjectileReturn
{
    // Return the actual shot so its size, power and remaining lifespan survive.
    // A second reflector simply blocks it. This also handles compound contacts.
    public static bool TryReflect(ItemHolder shield, Rigidbody shot, float speed,
        ref ItemHolder owner, ref Vector3 direction, ref bool returned)
    {
        if (returned || !shield.ReflectsProjectiles || !owner || shield == owner)
            return false;

        Vector3 aim = owner.transform.position - shot.position;
        aim.y = 0f;
        direction = aim.sqrMagnitude > .01f ? aim.normalized : -direction;
        Collider projectile = shot.GetComponent<Collider>();
        foreach (Collider source in owner.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(projectile, source, false);
        foreach (Collider guard in shield.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(projectile, guard);

        returned = true;
        owner = shield;
        shot.linearVelocity = direction * speed;
        shot.rotation = Quaternion.LookRotation(direction);
        shield.NotifyReflection();
        return true;
    }
}
