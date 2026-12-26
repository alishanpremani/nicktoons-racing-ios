using UnityEngine;

/// <summary>Returns a kart to the last safe point on the route after a fall or excursion.</summary>
[RequireComponent(typeof(Rigidbody), typeof(KartMotor))]
public sealed class KartRespawn : MonoBehaviour
{
    public RaceDirector Director;
    public Transform[] Waypoints;
    [Min(1f)] public float RoadHalfWidth = 14f;
    [Min(0f)] public float OffRoadGraceSeconds = 0.7f;

    private Rigidbody body;
    private KartMotor motor;
    private Vector3 lastSafeCenter;
    private Vector3 lastSafeForward;
    private float outsideSeconds;
    private float stuckSeconds;
    private bool hasSafePose;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        motor = GetComponent<KartMotor>();
    }

    private void FixedUpdate()
    {
        if (Director == null || !Director.RaceMotionActive || Waypoints == null ||
            Waypoints.Length < 3) return;

        if (!FindClosestRoutePoint(out Vector3 center, out Vector3 forward,
                out float distance)) return;

        // Use the same XZ projection as recovery. A ramp or hop alone is on-track.
        motor.OffTrack = distance > RoadHalfWidth + (motor.OffTrack ? -.12f : .12f);
        float heightDifference = body.position.y - center.y;
        // Remember only a point safely inside the road. A fall cannot replace
        // the recovery point with the ocean or the far side of a curve.
        if (distance <= RoadHalfWidth - 2f &&
            heightDifference >= -0.8f && heightDifference <= 3f)
        {
            lastSafeCenter = center;
            lastSafeForward = forward;
            hasSafePose = true;
        }
        else if (!hasSafePose)
        {
            lastSafeCenter = center;
            lastSafeForward = forward;
            hasSafePose = true;
        }

        bool fallen = heightDifference < -2.5f;
        bool farOutside = distance > RoadHalfWidth + 5f;
        // Auto-accelerating karts can remain pressed against a barrier while
        // still close enough to the route that ordinary off-road recovery
        // never triggers. Recover after sustained commanded forward motion.
        bool blocked = motor.ThrottleInput > 0.5f && !motor.IsStunned &&
            motor.SpeedMetersPerSecond < 1.2f;
        stuckSeconds = blocked ? stuckSeconds + Time.fixedDeltaTime : 0f;
        bool stuck = stuckSeconds >= 2.4f;
        if (!fallen && !farOutside && !stuck)
        {
            outsideSeconds = 0f;
            return;
        }

        outsideSeconds += Time.fixedDeltaTime;
        float delay = stuck || fallen || distance > RoadHalfWidth + 24f
            ? 0.12f : OffRoadGraceSeconds;
        if (outsideSeconds < delay) return;

        outsideSeconds = 0f;
        stuckSeconds = 0f;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        motor.OffTrack = false;
        body.position = lastSafeCenter + Vector3.up * 0.85f;
        body.rotation = Quaternion.LookRotation(lastSafeForward, Vector3.up);
        motor.SetCommand(0f, 0f, 0f, false);
        motor.ApplyHit(0.5f);
        RespawnVisualEffect.Spawn(transform);
    }

    internal bool FindClosestRoutePoint(out Vector3 center, out Vector3 forward,
        out float distance)
    {
        center = Vector3.zero;
        forward = Vector3.forward;
        float bestSquared = float.PositiveInfinity;
        int count = Waypoints.Length;
        for (int i = 0; i < count; i++)
        {
            Transform a = Waypoints[i];
            Transform b = Waypoints[(i + 1) % count];
            if (a == null || b == null) continue;
            Vector3 edge = b.position - a.position;
            edge.y = 0f;
            float edgeSquared = edge.sqrMagnitude;
            if (edgeSquared < 0.01f) continue;
            Vector3 toKart = body.position - a.position;
            toKart.y = 0f;
            float t = Mathf.Clamp01(Vector3.Dot(toKart, edge) / edgeSquared);
            Vector3 candidate = Vector3.Lerp(a.position, b.position, t);
            Vector3 horizontal = body.position - candidate;
            horizontal.y = 0f;
            float candidateSquared = horizontal.sqrMagnitude;
            if (candidateSquared >= bestSquared) continue;
            bestSquared = candidateSquared;
            center = candidate;
            forward = edge.normalized;
        }

        distance = Mathf.Sqrt(bestSquared);
        return bestSquared < float.PositiveInfinity;
    }
}
