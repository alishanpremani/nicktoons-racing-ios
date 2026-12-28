using UnityEngine;

/// <summary>An upgraded shell scatters four smaller charges after the primary explosion.</summary>
public sealed class ArcCroutonProjectile : MonoBehaviour
{
    private void OnEnable() => ProjectileThreat.Register(this);
    private void OnDisable() => ProjectileThreat.Remove(this);
    internal Vector3 ImpactPoint => landing;
    internal float TimeToImpact => landed ? -1f : bornAt + Mathf.Max(.1f, FlightSeconds) - Time.time;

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
    private bool landed, scatter, returned, crumb;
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
        projectile.scatter = owner.Powered;
        if (projectile.scatter) projectile.BlastRadius = 10f;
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
        projectile.toast = WeaponVisual.Mount(art.transform, HeldItemKind.Crouton, owner.Powered ? 1.1f : .83f, powered: owner.Powered);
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
            Vector3 previous = transform.position;
            transform.position = point +
                Vector3.up * ((crumb ? 1.8f : 4f) * Mathf.Sin(t * Mathf.PI));
            if (ProjectileThreat.InterceptArc(this, previous, crumb ? .23f : .45f)) return;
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

    private void ScatterCrumbs()
    {
        Vector3 along = Vector3.ProjectOnPlane(landing - origin, Vector3.up).normalized;
        for (int i = 0; i < 4; ++i)
        {
            var piece = new GameObject("Crouton ember").AddComponent<ArcCroutonProjectile>();
            piece.Owner = Owner;
            piece.returned = returned;
            piece.crumb = true;
            piece.BlastRadius = 3f;
            piece.StunSeconds = .65f;
            piece.roadFollower = roadFollower;
            piece.transform.position = piece.origin = landing;
            Vector3 offset = Quaternion.Euler(0f, i * 90f, 0f) * along;
            piece.landing = landing + offset * (BlastRadius + .6f);
            if (roadFollower.TrySurfaceY(piece.landing, out float y))
                piece.landing.y = y + .24f;
            piece.FlightSeconds = .4f + i * .04f;
            piece.bornAt = Time.time;
            piece.toast = WeaponVisual.Mount(piece.transform, HeldItemKind.Crouton, .47f, powered: true);
        }
    }

    // This projectile has no physical collider. Resolve the closest reflecting
    // shield before committing any area damage, independent of racer order.
    private bool TryReturn(ItemHolder[] racers)
    {
        if (returned || !Owner) return false;
        ItemHolder guard = null;
        float best = BlastRadius * BlastRadius;
        foreach (var racer in racers)
        {
            if (!racer || racer == Owner || !racer.ReflectsProjectiles) continue;
            Vector3 delta = racer.transform.position - landing;
            delta.y = 0f;
            if (delta.sqrMagnitude > best) continue;
            guard = racer;
            best = delta.sqrMagnitude;
        }
        if (!guard) return false;

        returned = true;
        origin = guard.transform.position + Vector3.up * .65f;
        landing = Owner.transform.position;
        float speed = Mathf.Max(1f, Owner.Motor.ProjectileSpeedMetersPerSecond);
        FlightSeconds = Mathf.Max(.25f, Vector3.Distance(origin, landing) / speed);
        if (Owner.TryGetComponent<Rigidbody>(out var kart))
            landing += Vector3.ProjectOnPlane(kart.linearVelocity, Vector3.up) * Mathf.Min(.6f, FlightSeconds);
        if (roadFollower.TrySurfaceY(landing, out float y)) landing.y = y + .4f;
        transform.position = origin;
        bornAt = Time.time;
        Owner = guard;
        guard.NotifyReflection();
        return true;
    }

    private void Detonate()
    {
        var racers = FindObjectsByType<ItemHolder>(FindObjectsSortMode.None);
        if (TryReturn(racers)) return;
        landed = true;
        transform.position = landing;
        transform.rotation = Quaternion.identity;
        if (toast != null) Destroy(toast.gameObject);
        blastTime = Time.time;
        CourseVistas.Shock(landing, crumb ? .36f : scatter ? 1.3f : 1f);
        CoconutHitEffect.Spawn(transform, true, HeldItemKind.Crouton);
        transform.localScale = Vector3.one * 0.1f;
        GameObject wave = new GameObject("Crouton shock wave");
        wave.transform.SetParent(transform, false);
        wave.AddComponent<MeshFilter>().sharedMesh = blastBand = ItemHolder.CreateShieldBandMesh();
        wave.AddComponent<MeshRenderer>().sharedMaterial = blastMaterial = new Material(Shader.Find("Standard"));
        blastMaterial.color = new Color(1f, 0.66f, 0.13f);
        if (scatter) ScatterCrumbs();
        foreach (ItemHolder victim in racers)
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
