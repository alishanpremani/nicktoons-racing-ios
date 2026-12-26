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
