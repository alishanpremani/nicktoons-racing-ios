using System.Collections.Generic;
using UnityEngine;

// Both bots and the player see the earliest plausible collision. Track only
// spawned projectiles, including collider-free arcs and their secondary bursts.
public struct ProjectileThreat
{
    private const float Horizon = 1.35f;
    private static readonly List<MonoBehaviour> active = new List<MonoBehaviour>(32);
    internal static void Register(MonoBehaviour shot) => active.Add(shot);
    internal static void Remove(MonoBehaviour shot) => active.Remove(shot);

    // Resolve opposing ordnance once. Disabling synchronously prevents a
    // second callback from stunning a kart or triggering another burst.
    internal static bool TryIntercept(MonoBehaviour shot, ItemHolder owner, Rigidbody other)
    {
        if (!other) return false;
        if (other.TryGetComponent<CoconutProjectile>(out var nut)) return Clash(shot, owner, nut, nut.Owner);
        if (other.TryGetComponent<BubbleProjectile>(out var bubble)) return Clash(shot, owner, bubble, bubble.Owner);
        if (other.TryGetComponent<JellyfishProjectile>(out var jelly)) return Clash(shot, owner, jelly, jelly.Owner);
        return false;
    }

    private static bool Clash(MonoBehaviour shot, ItemHolder owner, MonoBehaviour other, ItemHolder rival)
    {
        if (owner == rival || !other.isActiveAndEnabled) return true;
        CoconutHitEffect.Spawn(shot.transform, false);
        CourseVistas.Shock(shot.transform.position, .72f);
        shot.gameObject.SetActive(false);
        other.gameObject.SetActive(false);
        Object.Destroy(shot.gameObject);
        Object.Destroy(other.gameObject);
        return true;
    }

    // Croutons have no collider, so sweep in relative space. A high arc
    // clears rolling weapons. Only a direct contact cancels a throw.
    internal static bool InterceptArc(ArcCroutonProjectile arc, Vector3 previous, float radius)
    {
        for (int i=0; i<active.Count; i++)
        {
            var other=active[i];
            if (!other || other==arc) continue;
            ItemHolder owner;
            Rigidbody body;
            if (other is CoconutProjectile nut) { owner=nut.Owner; body=nut.FlightBody; }
            else if (other is BubbleProjectile bubble) { owner=bubble.Owner; body=bubble.FlightBody; }
            else if (other is JellyfishProjectile jelly) { owner=jelly.Owner; body=jelly.FlightBody; }
            else continue;
            if (owner==arc.Owner || !body) continue;
            Vector3 end=arc.transform.position-body.position;
            Vector3 start=previous-(body.position-body.linearVelocity*Time.deltaTime);
            Vector3 delta=end-start;
            float t=Mathf.Clamp01(-Vector3.Dot(start,delta)/Mathf.Max(.0001f,delta.sqrMagnitude));
            float reach=radius+.5f*other.transform.lossyScale.x;
            if ((start+delta*t).sqrMagnitude<=reach*reach) return Clash(arc,arc.Owner,other,owner);
        }
        return false;
    }

    public HeldItemKind Kind;
    public Vector3 Direction, Miss;
    public float Seconds, Radius;

    public static bool TryFind(ItemHolder racer, Rigidbody body, out ProjectileThreat danger)
    {
        danger = default;
        if (!racer || !body || active.Count == 0 || racer.ShieldRemaining > Horizon) return false;
        Vector3 origin = body.position;
        Vector3 velocity = body.linearVelocity;
        velocity.y = 0f;
        danger.Seconds = Horizon;
        foreach (var shot in active)
        {
            if (!shot) continue;
            HeldItemKind kind;
            Vector3 delta, miss;
            float eta, radius;
            if (shot is ArcCroutonProjectile arc)
            {
                eta = arc.TimeToImpact;
                if (arc.Owner == racer || eta < 0f || eta > danger.Seconds) continue;
                delta = arc.ImpactPoint - origin;
                delta.y = 0f;
                miss = delta - velocity * eta;
                radius = arc.BlastRadius;
                if (miss.sqrMagnitude > radius * radius) continue;
                kind = HeldItemKind.Crouton;
            }
            else
            {
                Rigidbody flight;
                float ttl;
                bool homing = false;
                if (shot is CoconutProjectile nut && nut.CanHit(racer))
                {
                    kind = HeldItemKind.Coconut;
                    flight = nut.FlightBody;
                    ttl = nut.LifeLeft;
                }
                else if (shot is BubbleProjectile bubble && bubble.CanHit(racer))
                {
                    kind = HeldItemKind.Bubble;
                    flight = bubble.FlightBody;
                    ttl = bubble.LifeLeft;
                }
                else if (shot is JellyfishProjectile jelly && jelly.CanHit(racer))
                {
                    kind = HeldItemKind.Jellyfish;
                    flight = jelly.FlightBody;
                    ttl = jelly.LifeLeft;
                    homing = jelly.HomingTarget == racer;
                }
                else continue;
                delta = flight.position - origin;
                if (delta.sqrMagnitude > 10000f || Mathf.Abs(delta.y) > 3f) continue;
                delta.y = 0f;
                Vector3 relative = flight.linearVelocity - velocity;
                relative.y = 0f;
                // Approximate the kart and projectile with a planar disk.
                // Warn at entry to that disk, rather than at closest approach.
                radius = kind == HeldItemKind.Bubble ? 1.65f : 1.45f;
                float speed2 = relative.sqrMagnitude;
                if (speed2 < .01f) continue;
                float closest = -Vector3.Dot(delta, relative) / speed2;
                if (closest < 0f) continue;
                miss = delta + relative * closest;
                float gap = radius * radius - miss.sqrMagnitude;
                if (gap >= 0f)
                    eta = Mathf.Max(0f, closest - Mathf.Sqrt(gap / speed2));
                else if (homing && delta.sqrMagnitude < 18f*18f)
                {
                    // A locked jellyfish can still course-correct near the kart.
                    eta = delta.sqrMagnitude / (closest * speed2);
                    miss = Vector3.zero;
                }
                else continue;
                if (eta > danger.Seconds || eta > ttl) continue;
            }
            if (racer.ShieldRemaining > eta) continue;
            danger.Kind = kind;
            danger.Direction = delta;
            danger.Miss = miss;
            danger.Radius = radius;
            danger.Seconds = eta;
        }
        return danger.Kind != HeldItemKind.None;
    }
}
