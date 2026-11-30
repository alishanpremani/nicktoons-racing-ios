using UnityEngine;

/// <summary>Flags sustained travel against the nearest section of the race route.</summary>
public sealed class WrongWayDetector : MonoBehaviour
{
    public RaceDirector Director;
    public RacerProgress Player;
    public float MinimumSpeed = 3f;
    public float WarningDelay = 1.35f;
    public float ClearDelay = 0.35f;
    public bool IsWrongWay { get; private set; }

    private Rigidbody playerBody;
    private float reverseTravelSeconds;
    private float correctedSeconds;

    private void Awake()
    {
        if (Director == null) Director = FindFirstObjectByType<RaceDirector>();
        if (Player == null && Director != null && Director.Racers != null)
        {
            foreach (RacerProgress racer in Director.Racers)
                if (racer != null && racer.IsPlayer) { Player = racer; break; }
        }
        if (Player != null) playerBody = Player.GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Player != null && playerBody == null)
            playerBody = Player.GetComponent<Rigidbody>();
        if (Director == null || Player == null || playerBody == null ||
            !Director.RaceActive || Player.Finished ||
            Director.Checkpoints == null || Director.Checkpoints.Length < 2)
        {
            ResetWarning();
            return;
        }

        Vector3 velocity = playerBody.linearVelocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;
        if (speed < MinimumSpeed || !TryRouteDirection(Player.transform.position,
            Director.Checkpoints, out Vector3 forward))
        {
            // Slow turns and collision recovery should not trigger a new warning.
            reverseTravelSeconds = Mathf.Max(0f, reverseTravelSeconds - Time.deltaTime * 2f);
            correctedSeconds = 0f;
            return;
        }

        float alignment = Vector3.Dot(velocity / speed, forward);
        if (alignment < -0.55f)
        {
            reverseTravelSeconds += Time.deltaTime;
            correctedSeconds = 0f;
            if (reverseTravelSeconds >= WarningDelay) IsWrongWay = true;
        }
        else if (alignment > 0.25f)
        {
            reverseTravelSeconds = 0f;
            if (IsWrongWay) ClearAfterCorrection();
        }
        else
        {
            reverseTravelSeconds = Mathf.Max(0f, reverseTravelSeconds - Time.deltaTime);
            correctedSeconds = 0f;
        }
    }

    private void ClearAfterCorrection()
    {
        correctedSeconds += Time.deltaTime;
        if (correctedSeconds >= ClearDelay) ResetWarning();
    }

    private void ResetWarning()
    {
        IsWrongWay = false;
        reverseTravelSeconds = 0f;
        correctedSeconds = 0f;
    }

    private static bool TryRouteDirection(Vector3 playerPosition,
        Transform[] gates, out Vector3 forward)
    {
        forward = Vector3.zero;
        float nearestDistance = float.PositiveInfinity;
        int count = gates.Length;
        for (int i = 0; i < count; i++)
        {
            Transform a = gates[i];
            Transform b = gates[(i + 1) % count];
            if (a == null || b == null) continue;
            Vector3 start = a.position;
            Vector3 segment = b.position - start;
            segment.y = 0f;
            if (segment.sqrMagnitude < 0.01f) continue;
            Vector3 offset = playerPosition - start;
            offset.y = 0f;
            float fraction = Mathf.Clamp01(Vector3.Dot(offset, segment) / segment.sqrMagnitude);
            float distance = (offset - segment * fraction).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            nearestDistance = distance;
            Vector3 aForward = a.forward;
            Vector3 bForward = b.forward;
            aForward.y = 0f;
            bForward.y = 0f;
            forward = Vector3.Lerp(aForward, bForward, fraction).normalized;
            if (forward.sqrMagnitude < 0.01f) forward = segment.normalized;
        }
        return forward.sqrMagnitude > 0.01f;
    }
}
