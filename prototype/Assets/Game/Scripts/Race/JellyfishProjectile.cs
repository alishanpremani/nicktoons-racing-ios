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
    public ItemHolder HomingTarget => target;

    public ItemHolder Owner;
    public bool CanCollectPickups => isActiveAndEnabled && !spent && !returned && !RearShot;
    public bool RearShot;
    public float Speed;
    public float UntargetedLifetime = 10f;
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
        if (WeaponVisual.Mount(mount, HeldItemKind.Jellyfish, 1.46f, 0.12f, powered: owner.Powered) != null)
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
            projectile.UntargetedLifetime = 12f;
            jellyfish.transform.localScale *= 1.25f;
        }
        projectile.RearShot = fireBackward;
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
        ProjectilePickup.Attach(this);
        StingWake.Mount(transform, powered);
        if (!RearShot)
        {
            KartRespawn route = Owner == null ? null : Owner.GetComponent<KartRespawn>();
            waypoints = route == null ? null : route.Waypoints;
            AcquireTarget();
        }
        if (!target)
        {
            expiresAt = Time.time + UntargetedLifetime;
            Destroy(gameObject, UntargetedLifetime);
        }
    }

    private void FixedUpdate()
    {
        // A locked target has no arbitrary range or flight-time cutoff. Clear
        // the projectile when its target or the active race disappears.
        if (director != null && (!director.RaceActive || !target || !target.isActiveAndEnabled))
        {
            Destroy(gameObject);
            return;
        }
        if (target != null)
        {
            Vector3 toTarget = target.transform.position - transform.position;
            toTarget.y = 0f;
            Vector3 aim = toTarget;
            // Do not turn back toward a trailing kart just because it is
            // within the terminal steering radius. Follow the loop around.
            if (waypoints != null && waypoints.Length >= 3)
            {
                AdvanceWaypoint();
                Transform marker = waypoints[nextWaypoint];
                if (marker && (toTarget.sqrMagnitude > DirectHomingDistance * DirectHomingDistance ||
                    Vector3.Dot(toTarget, marker.forward) < -.5f))
                {
                    aim = marker.position - body.position;
                    aim.y = 0f;
                }
            }
            if (aim.sqrMagnitude > 0.1f)
            {
                float turn = Vector3.SignedAngle(direction, aim, Vector3.up);
                float limit = TurnDegreesPerSecond * Time.fixedDeltaTime;
                direction = Quaternion.AngleAxis(Mathf.Clamp(turn,-limit,limit),Vector3.up)*direction;
                body.MoveRotation(Quaternion.LookRotation(direction));
            }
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
        // Lap numbers and leaderboard order cannot tell who is physically
        // ahead when the leader catches the back of the field. Compare each
        // kart's continuous position along the closed route, wrapping once.
        bool loop = waypoints != null && waypoints.Length >= 3;
        float origin = loop ? Project(Owner.transform.position) : 0f;
        if (loop) nextWaypoint = (Mathf.FloorToInt(origin)+1) % waypoints.Length;
        float nearest = float.PositiveInfinity;
        foreach (var racer in director.Racers)
        {
            if (!racer || racer == ownerProgress || !racer.isActiveAndEnabled ||
                racer.Finished || !racer.TryGetComponent<ItemHolder>(out var other)) continue;
            float gap;
            if (loop)
            {
                gap = Mathf.Repeat(Project(racer.transform.position)-origin, waypoints.Length);
                if (gap < .0001f) gap = waypoints.Length;
            }
            else
            {
                gap = Vector3.Dot(racer.transform.position-Owner.transform.position,direction);
                if (gap <= 0f) continue;
            }
            if (gap >= nearest) continue;
            nearest = gap;
            target = other;
        }
        if (target) this.director = director;
    }

    // Segment index + fraction is monotonic, even with uneven marker spacing.
    // Compute it once on launch. In flight only the next marker is needed.
    private float Project(Vector3 point)
    {
        float best = float.PositiveInfinity, coordinate = 0f;
        for (int i = 0; i < waypoints.Length; i++)
        {
            var a = waypoints[i];
            var b = waypoints[(i + 1) % waypoints.Length];
            if (!a || !b) continue;
            Vector3 segment = b.position-a.position, delta = point-a.position;
            segment.y = delta.y = 0f;
            if (segment.sqrMagnitude < .01f) continue;
            float t = Mathf.Clamp01(Vector3.Dot(segment,delta)/segment.sqrMagnitude);
            float distance = (delta-segment*t).sqrMagnitude;
            if (distance >= best) continue;
            best = distance;
            coordinate = i+t;
        }
        return coordinate;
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
        if (!isActiveAndEnabled || spent || (roadFollower != null && roadFollower.IsSurface(collision.collider))) return;
        if (ProjectileThreat.TryIntercept(this, Owner, collision.rigidbody)) return;
        ItemHolder victim = collision.collider.GetComponentInParent<ItemHolder>();
        if (victim == null && RearShot && collision.rigidbody == null)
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
            if (!RearShot)
            {
                target = attacker;
                waypoints = null;
                expiresAt = Mathf.Min(expiresAt, Time.time + 6f);
                Destroy(gameObject, 6f);
            }
            return;
        }
        spent = true;
        CourseVistas.Shock(body.position, powered ? .85f : .6f);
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
