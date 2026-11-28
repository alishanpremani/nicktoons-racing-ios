using UnityEngine;

public sealed class AIDriver : MonoBehaviour
{
    public KartMotor Motor;
    public RaceDirector Director;
    public BoostReserve Boost;
    public Transform[] Waypoints;
    public float PreferredSpeed = 15f;
    public float WaypointReachDistance = 7f;

    private int nextWaypoint;
    private float stuckTime;

    private void Start()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
        if (Boost == null) Boost = GetComponent<BoostReserve>();
        if (Waypoints == null || Waypoints.Length == 0) return;

        float nearest = float.PositiveInfinity;
        int nearestIndex = 0;
        for (int i = 0; i < Waypoints.Length; i++)
        {
            if (Waypoints[i] == null) continue;
            float distance = (Waypoints[i].position - transform.position).sqrMagnitude;
            if (distance < nearest)
            {
                nearest = distance;
                nearestIndex = i;
            }
        }
        nextWaypoint = (nearestIndex + 1) % Waypoints.Length;
    }

    private void FixedUpdate()
    {
        if (Motor == null || Waypoints == null || Waypoints.Length == 0) return;
        if (Director != null && !Director.RaceActive)
        {
            Motor.SetCommand(0f, 0f, 0f, false);
            return;
        }

        Transform target = Waypoints[nextWaypoint];
        if (target == null) return;
        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        if (offset.magnitude < WaypointReachDistance)
        {
            nextWaypoint = (nextWaypoint + 1) % Waypoints.Length;
            target = Waypoints[nextWaypoint];
            if (target == null) return;
            offset = target.position - transform.position;
            offset.y = 0f;
        }

        float angle = Vector3.SignedAngle(transform.forward, offset.normalized, Vector3.up);
        float steer = Mathf.Clamp(angle / 35f, -1f, 1f);
        float turn = Mathf.Abs(angle);
        float targetSpeed = PreferredSpeed * Mathf.Lerp(1f, 0.58f, Mathf.InverseLerp(15f, 65f, turn));
        float speed = Motor.SpeedMetersPerSecond;
        float throttle = speed < targetSpeed ? 1f : 0f;
        float brake = speed > targetSpeed + 2f ? 0.45f : 0f;

        // Spend collected tokens on straights instead of granting AI free speed.
        bool boosting = Boost != null && turn < 12f && speed > 7f &&
                        Boost.TrySpend(Time.fixedDeltaTime);
        Motor.SetCommand(steer, throttle, brake, boosting);

        stuckTime = speed < 0.5f ? stuckTime + Time.fixedDeltaTime : 0f;
        if (stuckTime > 4f)
        {
            Vector3 recovery = Waypoints[(nextWaypoint + Waypoints.Length - 1) % Waypoints.Length].position;
            Rigidbody body = GetComponent<Rigidbody>();
            Vector3 heading = target.position - recovery;
            heading.y = 0f;
            if (heading.sqrMagnitude < 0.01f) heading = transform.forward;
            if (body != null)
            {
                body.position = recovery + Vector3.up * 0.8f;
                body.rotation = Quaternion.LookRotation(heading.normalized, Vector3.up);
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            stuckTime = 0f;
        }
    }
}
