using UnityEngine;

/// <summary>Route-following projectile that hunts the next racer in place.</summary>
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class JellyfishProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float Speed;
    public float UntargetedLifetime = 4f;
    public float ShockSeconds = 1f;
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
    private Material visualMaterial;

    public static void Spawn(ItemHolder owner)
    {
        GameObject jellyfish = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        jellyfish.name = "Homing Jellyfish";
        jellyfish.transform.position = owner.transform.position +
            owner.transform.forward * 2f + Vector3.up * 0.55f;
        jellyfish.transform.rotation = owner.transform.rotation;
        jellyfish.transform.localScale = new Vector3(0.9f, 0.55f, 0.9f);
        Material material = new Material(Shader.Find("Standard"));
        material.color = new Color(0.26f, 0.83f, 0.92f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", new Color(0.04f, 0.28f, 0.35f));
        jellyfish.GetComponent<Renderer>().sharedMaterial = material;
        for (int i = 0; i < 4; i++)
        {
            GameObject tentacle = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            tentacle.name = "Jellyfish Tentacle";
            tentacle.transform.SetParent(jellyfish.transform, false);
            tentacle.transform.localPosition = new Vector3((i % 2 == 0 ? -1f : 1f) * 0.26f,
                -0.7f, (i < 2 ? -1f : 1f) * 0.22f);
            tentacle.transform.localScale = new Vector3(0.15f, 0.5f, 0.15f);
            Destroy(tentacle.GetComponent<Collider>());
            tentacle.GetComponent<Renderer>().sharedMaterial = material;
        }
        Rigidbody body = jellyfish.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.mass = 0.3f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        JellyfishProjectile projectile = jellyfish.AddComponent<JellyfishProjectile>();
        projectile.Owner = owner;
        projectile.Speed = owner.Motor.ProjectileSpeedMetersPerSecond;
        projectile.visualMaterial = material;
        body.linearVelocity = owner.transform.forward * projectile.Speed;
        Collider collider = jellyfish.GetComponent<Collider>();
        foreach (Collider ownCollider in owner.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(collider, ownCollider);
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        direction = transform.forward;
        direction.y = 0f;
        direction.Normalize();
        roadFollower = new ProjectileRoadFollower(GetComponent<Collider>());
        AcquireTarget();
        KartRespawn route = Owner == null ? null : Owner.GetComponent<KartRespawn>();
        waypoints = route == null ? null : route.Waypoints;
        if (waypoints != null && waypoints.Length >= 3)
            nextWaypoint = (FindNearestWaypoint() + 1) % waypoints.Length;
        if (target == null) Destroy(gameObject, UntargetedLifetime);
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
        if (roadFollower != null && roadFollower.IsSurface(collision.collider)) return;
        ItemHolder victim = collision.collider.GetComponentInParent<ItemHolder>();
        if (victim == Owner) return;
        if (victim != null)
        {
            bool hit = victim.TryApplyHit(ShockSeconds);
            if (Owner != null) Owner.RecordWeaponImpact(hit);
            CoconutHitEffect.Spawn(victim.transform, hit);
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (visualMaterial != null) Destroy(visualMaterial);
    }
}
