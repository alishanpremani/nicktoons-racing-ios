using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Straight bubble that briefly traps one racer. The kart stays on the flat physics plane.</summary>
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public sealed class BubbleProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float Speed;
    public float Lifetime = 3.5f;
    public float TrapSeconds = 1.4f;

    private Rigidbody body;
    private Vector3 direction;
    private ProjectileRoadFollower roadFollower;
    private float hoverHeight;

    public static void Spawn(ItemHolder owner, bool fireBackward = false)
    {
        Vector3 direction = fireBackward ? -owner.transform.forward : owner.transform.forward;
        direction.y = 0f;
        direction.Normalize();
        GameObject bubble = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bubble.name = "SpongeBob Bubble";
        bubble.transform.position = owner.transform.position + direction * 2f +
            Vector3.up * 0.55f;
        bubble.transform.localScale = Vector3.one * 1.18f;
        bubble.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        Material material = CreateBubbleMaterial(0.34f);
        bubble.GetComponent<Renderer>().sharedMaterial = material;
        Rigidbody body = bubble.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.mass = 0.2f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.constraints = RigidbodyConstraints.FreezeRotation;
        BubbleProjectile projectile = bubble.AddComponent<BubbleProjectile>();
        projectile.Owner = owner;
        projectile.Speed = owner.Motor.ProjectileSpeedMetersPerSecond;
        body.linearVelocity = direction * projectile.Speed;
        Collider collider = bubble.GetComponent<Collider>();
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
        Collider collider = GetComponent<Collider>();
        hoverHeight = collider == null ? 0.65f :
            collider.bounds.extents.y + 0.06f;
        roadFollower = new ProjectileRoadFollower(collider);
        Destroy(gameObject, Lifetime);
    }

    private void FixedUpdate()
    {
        Vector3 horizontal = direction * Speed;
        float vertical = roadFollower == null ? 0f :
            roadFollower.VerticalSpeed(body.position, horizontal, hoverHeight,
                Time.fixedDeltaTime);
        body.linearVelocity = horizontal + Vector3.up * vertical;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (roadFollower != null &&
            roadFollower.IsSurface(collision.collider)) return;
        ItemHolder victim = collision.collider.GetComponentInParent<ItemHolder>();
        if (victim == Owner) return;
        if (victim != null)
        {
            bool hit = victim.TryApplyHit(TrapSeconds);
            if (Owner != null) Owner.RecordWeaponImpact(hit);
            if (hit) ShowTrap(victim.transform, TrapSeconds);
            else CoconutHitEffect.Spawn(victim.transform, false);
        }
        Destroy(gameObject);
    }

    private static void ShowTrap(Transform victim, float seconds)
    {
        GameObject shell = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shell.name = "Bubble Trap Visual";
        shell.transform.SetParent(victim, false);
        shell.transform.localPosition = new Vector3(0f, 0.55f, 0f);
        shell.transform.localScale = new Vector3(2.9f, 2.5f, 3.2f);
        Destroy(shell.GetComponent<Collider>());
        Material material = CreateBubbleMaterial(0.22f);
        shell.GetComponent<Renderer>().sharedMaterial = material;
        Destroy(shell, seconds);
        Destroy(material, seconds + 0.1f);
    }

    private static Material CreateBubbleMaterial(float alpha)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.color = new Color(0.36f, 0.91f, 1f, alpha);
        material.SetFloat("_Mode", 2f);
        material.SetOverrideTag("RenderType", "Transparent");
        material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.renderQueue = (int)RenderQueue.Transparent;
        return material;
    }
}
