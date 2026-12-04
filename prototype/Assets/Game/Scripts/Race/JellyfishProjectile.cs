using UnityEngine;

/// <summary>Forward projectile with bounded homing toward one racer ahead.</summary>
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class JellyfishProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float Speed;
    public float Lifetime = 4f;
    public float ShockSeconds = 1f;
    public float TurnDegreesPerSecond = 240f;
    public float TargetRange = 38f;

    private Rigidbody body;
    private ItemHolder target;
    private Vector3 direction;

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
        body.constraints = RigidbodyConstraints.FreezePositionY |
            RigidbodyConstraints.FreezeRotation;
        JellyfishProjectile projectile = jellyfish.AddComponent<JellyfishProjectile>();
        projectile.Owner = owner;
        projectile.Speed = owner.Motor.ProjectileSpeedMetersPerSecond;
        body.linearVelocity = owner.transform.forward * projectile.Speed;
        Collider collider = jellyfish.GetComponent<Collider>();
        foreach (Collider ownCollider in owner.GetComponentsInChildren<Collider>())
            Physics.IgnoreCollision(collider, ownCollider);
        Destroy(material, projectile.Lifetime + 0.2f);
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
        AcquireTarget();
        Destroy(gameObject, Lifetime);
    }

    private void FixedUpdate()
    {
        if (target != null)
        {
            Vector3 toTarget = target.transform.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.1f)
                direction = Vector3.RotateTowards(direction, toTarget.normalized,
                    TurnDegreesPerSecond * Mathf.Deg2Rad * Time.fixedDeltaTime, 0f).normalized;
        }
        body.linearVelocity = direction * Speed;
    }

    private void AcquireTarget()
    {
        float bestDistance = TargetRange * TargetRange;
        foreach (ItemHolder candidate in FindObjectsByType<ItemHolder>(FindObjectsSortMode.None))
        {
            if (candidate == null || candidate == Owner) continue;
            Vector3 to = candidate.transform.position - transform.position;
            to.y = 0f;
            float distance = to.sqrMagnitude;
            if (distance >= bestDistance || distance < 0.01f) continue;
            if (Vector3.Dot(direction, to.normalized) < 0.2f) continue;
            bestDistance = distance;
            target = candidate;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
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
}
