using UnityEngine;

/// <summary>Homes on the next racer ahead. Rear shots fly straight and bank off walls.</summary>
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class JellyfishProjectile : MonoBehaviour
{
    private void OnEnable() => ProjectileThreat.Register(this);
    private void OnDisable() => ProjectileThreat.Remove(this);
    private float expiresAt = float.PositiveInfinity;
    internal Rigidbody FlightBody => body;
    internal float LifeLeft => expiresAt - Time.time;
    internal bool CanHit(ItemHolder racer) => !spent &&
        (Owner != racer || (!returned && roadFollower.HasRicocheted));
    internal ItemHolder HomingTarget => target;

    public ItemHolder Owner;
    public float Speed;
    public float UntargetedLifetime = 4f;
    public float TurnDegreesPerSecond = 240f;
    public float DirectHomingDistance = 18f;
    public float WaypointReachDistance = 8f;

    private Rigidbody body;
    private ItemHolder target;
    private Vector3 direction;
    private Transform[] waypoints;
    private int nextWaypoint;
    private ProjectileRoadFollower roadFollower;
    private RaceDirector director;

    private bool rearShot;
    private bool spent, powered, returned;

    public static void Spawn(ItemHolder owner, bool fireBackward = false)
    {
        Vector3 heading = fireBackward ? -owner.transform.forward : owner.transform.forward;
        GameObject jellyfish = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        jellyfish.name = fireBackward ? "Ricochet Jellyfish" : "Homing Jellyfish";
        jellyfish.transform.position = owner.transform.position +
            heading * 2f + Vector3.up * 0.55f;
        jellyfish.transform.rotation = Quaternion.LookRotation(heading);
        jellyfish.transform.localScale = new Vector3(0.9f, 0.55f, 0.9f);
        Transform mount = new GameObject("Jellyfish Anchor").transform;
        mount.SetParent(jellyfish.transform, false);
        mount.localScale = new Vector3(1f, 0.9f / 0.55f, 1f);
        if (WeaponVisual.Mount(mount, HeldItemKind.Jellyfish, 1.24f, 0.09f) != null)
            jellyfish.GetComponent<Renderer>().enabled = false;
        Rigidbody body = jellyfish.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.mass = 0.3f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        JellyfishProjectile projectile = jellyfish.AddComponent<JellyfishProjectile>();
        projectile.Owner = owner;
        if (owner.Powered)
        {
            projectile.powered = true;
            projectile.TurnDegreesPerSecond = 330f;
            projectile.UntargetedLifetime = 6f;
            jellyfish.transform.localScale *= 1.25f;
        }
        projectile.rearShot = fireBackward;
        projectile.Speed = owner.Motor.ProjectileSpeedMetersPerSecond;
        body.linearVelocity = heading * projectile.Speed;
        Collider collider = jellyfish.GetComponent<Collider>();
        foreach (Collider ownCollider in owner.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(collider, ownCollider);
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        direction = transform.forward;
        direction.y = 0f;
        direction.Normalize();
        roadFollower = new ProjectileRoadFollower(GetComponent<Collider>());
    }

    private void Start()
    {
        if (rearShot)
        {
            expiresAt = Time.time + UntargetedLifetime;
            Destroy(gameObject, UntargetedLifetime);
            return;
        }
        AcquireTarget();
        KartRespawn route = Owner == null ? null : Owner.GetComponent<KartRespawn>();
        waypoints = route == null ? null : route.Waypoints;
        if (waypoints != null && waypoints.Length >= 3)
            nextWaypoint = (FindNearestWaypoint() + 1) % waypoints.Length;
        if (target == null)
        {
            expiresAt = Time.time + UntargetedLifetime;
            Destroy(gameObject, UntargetedLifetime);
        }
    }

    private void FixedUpdate()
    {
        // A locked target has no arbitrary range or flight-time cutoff. Clear
        // the projectile when its target or the active race disappears.
        if (director != null && (!director.RaceActive || target == null))
        {
            Destroy(gameObject);
            return;
        }
        if (target != null)
        {
            Vector3 toTarget = target.transform.position - transform.position;
            toTarget.y = 0f;
            Vector3 aim = toTarget;
            if (toTarget.sqrMagnitude > DirectHomingDistance * DirectHomingDistance &&
                waypoints != null && waypoints.Length >= 3)
            {
                AdvanceWaypoint();
                Transform marker = waypoints[nextWaypoint];
                if (marker != null)
                {
                    aim = marker.position - transform.position;
                    aim.y = 0f;
                }
            }
            if (aim.sqrMagnitude > 0.1f)
                direction = Vector3.RotateTowards(direction, aim.normalized,
                    TurnDegreesPerSecond * Mathf.Deg2Rad * Time.fixedDeltaTime, 0f).normalized;
        }
        Vector3 horizontal = direction * Speed;
        float vertical = roadFollower == null ? 0f :
            roadFollower.VerticalSpeed(body.position, horizontal, 0.7f,
                Time.fixedDeltaTime);
        body.linearVelocity = horizontal + Vector3.up * vertical;
    }

    private void AcquireTarget()
    {
        RacerProgress ownerProgress = Owner == null ? null :
            Owner.GetComponent<RacerProgress>();
        RaceDirector director = ownerProgress == null ? null : ownerProgress.Director;
        if (director == null || director.Racers == null) return;
        int ownerPlace = director.GetPlace(ownerProgress);
        if (ownerPlace <= 1) return;
        foreach (RacerProgress racer in director.Racers)
        {
            if (racer == null || racer == ownerProgress ||
                director.GetPlace(racer) != ownerPlace - 1) continue;
            target = racer.GetComponent<ItemHolder>();
            if (target != null) this.director = director;
            break;
        }
    }

    private int FindNearestWaypoint()
    {
        int bestIndex = 0;
        float bestDistance = float.PositiveInfinity;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            Vector3 to = waypoints[i].position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude >= bestDistance) continue;
            bestDistance = to.sqrMagnitude;
            bestIndex = i;
        }
        return bestIndex;
    }

    private void AdvanceWaypoint()
    {
        for (int checkedCount = 0; checkedCount < waypoints.Length; checkedCount++)
        {
            Transform marker = waypoints[nextWaypoint];
            if (marker == null)
            {
                nextWaypoint = (nextWaypoint + 1) % waypoints.Length;
                continue;
            }
            Vector3 to = marker.position - transform.position;
            to.y = 0f;
            if (to.sqrMagnitude > WaypointReachDistance * WaypointReachDistance &&
                Vector3.Dot(marker.forward, to) > -3f) break;
            nextWaypoint = (nextWaypoint + 1) % waypoints.Length;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (spent || (roadFollower != null && roadFollower.IsSurface(collision.collider))) return;
        ItemHolder victim = collision.collider.GetComponentInParent<ItemHolder>();
        if (victim == null && rearShot && collision.rigidbody == null)
        {
            if (roadFollower.TryRicochet(collision, body, Owner, Speed, ref direction))
                body.rotation = Quaternion.LookRotation(direction);
            return;
        }
        if (victim != null && victim == Owner && (returned || !roadFollower.HasRicocheted)) return;
        ItemHolder attacker = Owner;
        if (victim && ProjectileReturn.TryReflect(victim, body, Speed,
            ref Owner, ref direction, ref returned))
        {
            // Forward shots turn on their launcher. Rear shots still fly straight.
            if (!rearShot)
            {
                target = attacker;
                waypoints = null;
                expiresAt = Mathf.Min(expiresAt, Time.time + 6f);
                Destroy(gameObject, 6f);
            }
            return;
        }
        spent = true;
        if (victim != null)
        {
            Vector3 point = collision.contactCount > 0 ? collision.GetContact(0).point : body.position;
            bool hit = victim.TryApplyJellySting(point, direction);
            if (hit && powered)
            {
                victim.ApplyRainCloud(5f);
                PoweredImpact.Rain(victim.transform, 5f);
            }
            if (Owner != null && victim != Owner) Owner.RecordWeaponImpact(hit);
            CoconutHitEffect.Spawn(victim.transform, hit, HeldItemKind.Jellyfish);
        }
        Destroy(gameObject);
    }

}
