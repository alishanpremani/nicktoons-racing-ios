using UnityEngine;

/// <summary>Visible arcing area attack with one blast at its landing point.</summary>
public sealed class ArcCroutonProjectile : MonoBehaviour
{
    public ItemHolder Owner;
    public float FlightSeconds = 0.9f;
    public float BlastRadius = 7f;
    public float StunSeconds = 1.4f;

    private Vector3 origin;
    private Vector3 landing;
    private float bornAt;
    private Material material;
    private bool landed;

    public static ArcCroutonProjectile Spawn(ItemHolder owner,
        bool fireBackward = false)
    {
        if (owner == null) return null;
        Vector3 direction = fireBackward ? -owner.transform.forward : owner.transform.forward;
        direction.y = 0f;
        direction.Normalize();
        GameObject art = GameObject.CreatePrimitive(PrimitiveType.Cube);
        art.name = "Crouton Launcher Projectile";
        art.transform.localScale = Vector3.one * 0.65f;
        Destroy(art.GetComponent<Collider>());
        ArcCroutonProjectile projectile = art.AddComponent<ArcCroutonProjectile>();
        projectile.Owner = owner;
        projectile.origin = owner.transform.position + direction * 1.8f;
        projectile.landing = owner.transform.position + direction * 17f;
        projectile.origin.y += 0.4f;
        projectile.landing.y += 0.3f;
        Vector3 horizontalFlight = projectile.landing - projectile.origin;
        horizontalFlight.y = 0f;
        projectile.FlightSeconds = horizontalFlight.magnitude /
            owner.Motor.ProjectileSpeedMetersPerSecond;
        projectile.transform.position = projectile.origin;
        projectile.bornAt = Time.time;
        projectile.material = new Material(Shader.Find("Standard"));
        projectile.material.color = new Color(0.97f, 0.59f, 0.19f);
        art.GetComponent<Renderer>().sharedMaterial = projectile.material;
        return projectile;
    }

    private void Update()
    {
        float t = Mathf.Clamp01((Time.time - bornAt) / Mathf.Max(0.1f, FlightSeconds));
        if (!landed)
        {
            transform.position = Vector3.Lerp(origin, landing, t) +
                Vector3.up * (4f * Mathf.Sin(t * Mathf.PI));
            transform.Rotate(390f * Time.deltaTime, 270f * Time.deltaTime, 0f);
            if (t >= 1f) Detonate();
        }
        else
        {
            transform.localScale += Vector3.one * (BlastRadius * 1.8f * Time.deltaTime);
            Color color = material.color;
            color.a = Mathf.Max(0f, color.a - 2.5f * Time.deltaTime);
            material.color = color;
        }
    }

    private void Detonate()
    {
        landed = true;
        transform.position = landing;
        transform.localScale = Vector3.one * 0.4f;
        foreach (ItemHolder victim in FindObjectsByType<ItemHolder>(FindObjectsSortMode.None))
        {
            if (victim == null || victim == Owner ||
                !victim.gameObject.activeInHierarchy) continue;
            Vector3 offset = victim.transform.position - landing;
            offset.y = 0f;
            if (offset.sqrMagnitude > BlastRadius * BlastRadius) continue;
            bool hit = victim.TryApplyHit(StunSeconds);
            if (Owner != null) Owner.RecordWeaponImpact(hit);
            CoconutHitEffect.Spawn(victim.transform, hit);
        }
        Destroy(gameObject, 0.35f);
    }

    private void OnDestroy()
    {
        if (material != null) Destroy(material);
    }
}
