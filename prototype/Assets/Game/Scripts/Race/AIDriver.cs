using UnityEngine;

/// <summary>Follows the shared route using the same kart motor as the player.</summary>
public sealed class AIDriver : MonoBehaviour
{
    public KartMotor Motor;
    public RaceDirector Director;
    public BoostReserve Boost;
    public Transform[] Waypoints;
    public float PreferredSpeed = 15f;
    public float WaypointReachDistance = 7f;

    private Rigidbody body;
    private float stuckTime;
    private float reverseTime;

    private void Start()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
        if (Boost == null) Boost = GetComponent<BoostReserve>();
        body = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (Motor == null || Waypoints == null || Waypoints.Length < 3) return;
        if (Director != null && !Director.RaceActive)
        {
            Motor.SetCommand(0f, 0f, 0f, false);
            return;
        }

        int nearest = FindNearestWaypoint();
        if (nearest < 0) return;

        // A point two markers ahead is much less likely to be missed after a
        // collision than a single fixed marker, and makes smooth wide turns.
        int targetIndex = (nearest + 2) % Waypoints.Length;
        Transform target = Waypoints[targetIndex];
        if (target == null) return;
        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        if (offset.sqrMagnitude < 0.01f) return;

        float angle = Vector3.SignedAngle(transform.forward, offset.normalized, Vector3.up);
        float steer = Mathf.Clamp(angle / 35f, -1f, 1f);
        float turn = Mathf.Abs(angle);
        float targetSpeed = PreferredSpeed * Mathf.Lerp(1f, 0.58f, Mathf.InverseLerp(15f, 65f, turn));
        float horizontalSpeed = body == null ? Motor.SpeedMetersPerSecond :
            new Vector2(body.linearVelocity.x, body.linearVelocity.z).magnitude;

        if (reverseTime > 0f)
        {
            reverseTime -= Time.fixedDeltaTime;
            // Back out of contact instead of repeatedly teleporting upward.
            Motor.SetCommand(-Mathf.Sign(angle == 0f ? 1f : angle), 0f, 1f, false);
            return;
        }

        float throttle = horizontalSpeed < targetSpeed ? 1f : 0f;
        float brake = horizontalSpeed > targetSpeed + 2f ? 0.45f : 0f;
        bool boosting = Boost != null && turn < 12f && horizontalSpeed > 7f &&
                        Boost.TrySpend(Time.fixedDeltaTime);
        Motor.SetCommand(steer, throttle, brake, boosting);

        if (horizontalSpeed < 0.75f && throttle > 0f) stuckTime += Time.fixedDeltaTime;
        else stuckTime = Mathf.Max(0f, stuckTime - 2f * Time.fixedDeltaTime);

        if (stuckTime > 2f)
        {
            reverseTime = 0.8f;
            stuckTime = 0f;
        }
    }

    private int FindNearestWaypoint()
    {
        int nearest = -1;
        float best = float.PositiveInfinity;
        for (int i = 0; i < Waypoints.Length; i++)
        {
            Transform marker = Waypoints[i];
            if (marker == null) continue;
            Vector3 delta = marker.position - transform.position;
            delta.y = 0f;
            float distance = delta.sqrMagnitude;
            if (distance >= best) continue;
            best = distance;
            nearest = i;
        }
        return nearest;
    }
}
