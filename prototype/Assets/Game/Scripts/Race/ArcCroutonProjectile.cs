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
    private Mesh blastBand;
    private Material blastMaterial;
    private float blastTime;
    private Transform toast;
    private bool landed;
    private ProjectileRoadFollower roadFollower;

    public static ArcCroutonProjectile Spawn(ItemHolder owner,
        bool fireBackward = false)
    {
        if (owner == null) return null;
        Vector3 direction = fireBackward ? -owner.transform.forward : owner.transform.forward;
        direction.y = 0f;
        direction.Normalize();
        GameObject art = new GameObject("Crouton Launcher Projectile");
        ArcCroutonProjectile projectile = art.AddComponent<ArcCroutonProjectile>();
        projectile.Owner = owner;
        if (owner.Powered) projectile.BlastRadius = 10f;
        projectile.origin = owner.transform.position + direction * 1.8f;
        projectile.landing = owner.transform.position + direction * 17f;
        projectile.origin.y += 0.4f;
        projectile.roadFollower = new ProjectileRoadFollower(null);
        projectile.landing.y += 0.4f;
        if (projectile.roadFollower.TrySurfaceY(projectile.landing,
                out float landingRoadY))
            projectile.landing.y = landingRoadY + 0.4f;
        Vector3 horizontalFlight = projectile.landing - projectile.origin;
        horizontalFlight.y = 0f;
        projectile.FlightSeconds = horizontalFlight.magnitude /
            owner.Motor.ProjectileSpeedMetersPerSecond;
        projectile.transform.position = projectile.origin;
        projectile.bornAt = Time.time;
        projectile.toast = WeaponVisual.Mount(art.transform, HeldItemKind.Crouton, owner.Powered ? 1.1f : .83f);
        return projectile;
    }

    private void Update()
    {
        float t = Mathf.Clamp01((Time.time - bornAt) / Mathf.Max(0.1f, FlightSeconds));
        if (!landed)
        {
            Vector3 point = Vector3.Lerp(origin, landing, t);
            if (roadFollower != null && roadFollower.TrySurfaceY(point,
                    out float roadY))
                point.y = Mathf.Max(point.y, roadY + 0.4f);
            transform.position = point +
                Vector3.up * (4f * Mathf.Sin(t * Mathf.PI));
            transform.Rotate(390f * Time.deltaTime, 270f * Time.deltaTime, 0f);
            if (t >= 1f) Detonate();
        }
        else
        {
            float tBlast = Mathf.Clamp01((Time.time - blastTime) / 0.35f);
            float radius = BlastRadius * (1f - (1f - tBlast) * (1f - tBlast));
            transform.localScale = new Vector3(radius, 1f - tBlast, radius);
        }
    }

    private void Detonate()
    {
        landed = true;
        transform.position = landing;
        transform.rotation = Quaternion.identity;
        if (toast != null) Destroy(toast.gameObject);
        blastTime = Time.time;
        CoconutHitEffect.Spawn(transform, true, HeldItemKind.Crouton);
        transform.localScale = Vector3.one * 0.1f;
        GameObject wave = new GameObject("Crouton shock wave");
        wave.transform.SetParent(transform, false);
        wave.AddComponent<MeshFilter>().sharedMesh = blastBand = ItemHolder.CreateShieldBandMesh();
        wave.AddComponent<MeshRenderer>().sharedMaterial = blastMaterial = new Material(Shader.Find("Standard"));
        blastMaterial.color = new Color(1f, 0.66f, 0.13f);
        foreach (ItemHolder victim in FindObjectsByType<ItemHolder>(FindObjectsSortMode.None))
        {
            if (victim == null || victim == Owner ||
                !victim.gameObject.activeInHierarchy) continue;
            Vector3 offset = victim.transform.position - landing;
            offset.y = 0f;
            if (offset.sqrMagnitude > BlastRadius * BlastRadius) continue;
            bool hit = victim.TryApplyHit(StunSeconds);
            if (Owner != null) Owner.RecordWeaponImpact(hit);
            CoconutHitEffect.Spawn(victim.transform, hit, HeldItemKind.Crouton);
        }
        Destroy(gameObject, 0.35f);
    }

    private void OnDestroy()
    {
        if (blastMaterial != null) Destroy(blastMaterial);
        if (blastBand != null) Destroy(blastBand);
    }
}
