using UnityEngine;

public enum HeldItemKind
{
    None,
    Coconut,
    Shield
}

public sealed class ItemHolder : MonoBehaviour
{
    public KartMotor Motor;
    public HeldItemKind HeldItem { get; private set; }
    public bool HasItem => HeldItem != HeldItemKind.None;
    public float HitImmunitySeconds = 1f;
    public float ShieldDurationSeconds = 4f;
    public float ShieldRemaining { get; private set; }

    private float nextHitAllowed;
    private Renderer[] shieldLights;
    private Material shieldMaterial;

    private void Awake()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
    }

    private void Update()
    {
        if (ShieldRemaining > 0f)
            ShieldRemaining = Mathf.Max(0f, ShieldRemaining - Time.deltaTime);
        if (shieldLights != null)
        {
            bool visible = ShieldRemaining > 0f;
            foreach (Renderer light in shieldLights) light.enabled = visible;
        }
    }

    public bool TryCollect(HeldItemKind item = HeldItemKind.Coconut)
    {
        if (HasItem || item == HeldItemKind.None) return false;
        HeldItem = item;
        return true;
    }

    public void UseHeldItem()
    {
        if (!HasItem) return;
        HeldItemKind item = HeldItem;
        HeldItem = HeldItemKind.None;
        if (item == HeldItemKind.Shield)
        {
            ShieldRemaining = Mathf.Max(0f, ShieldDurationSeconds);
            EnsureShieldVisual();
            return;
        }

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
        if (ShieldRemaining > 0f || Time.time < nextHitAllowed || Motor == null) return false;
        Motor.ApplyHit(stunSeconds);
        nextHitAllowed = Time.time + Mathf.Max(0f, HitImmunitySeconds);
        return true;
    }

    private void EnsureShieldVisual()
    {
        if (shieldLights != null) return;
        shieldMaterial = new Material(Shader.Find("Standard"));
        shieldMaterial.color = new Color(0.28f, 0.9f, 1f);
        shieldLights = new Renderer[4];
        for (int i = 0; i < shieldLights.Length; i++)
        {
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spark.name = "Shield Marker";
            spark.transform.SetParent(transform, false);
            spark.transform.localPosition = new Vector3(i % 2 == 0 ? -0.85f : 0.85f,
                0.45f, i < 2 ? -0.9f : 0.9f);
            spark.transform.localScale = Vector3.one * 0.38f;
            spark.GetComponent<Collider>().enabled = false;
            shieldLights[i] = spark.GetComponent<Renderer>();
            shieldLights[i].sharedMaterial = shieldMaterial;
        }
    }

    private void OnDestroy()
    {
        if (shieldMaterial != null) Destroy(shieldMaterial);
    }
}
