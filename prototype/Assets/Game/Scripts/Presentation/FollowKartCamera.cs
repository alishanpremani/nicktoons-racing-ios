using UnityEngine;

public sealed class FollowKartCamera : MonoBehaviour
{
    public Transform Target;
    public float FollowDistance = 5.5f;
    public float Height = 3.3f;
    public float PositionSharpness = 6f;
    public float RotationSharpness = 8f;
    public bool LookBehind;

    private KartMotor motor;
    private float baseFov, pace, surge;
    private Vector3 lastKartPosition, chaseEye;
    private Transform statusTarget;
    private ItemHolder targetItems;
    private bool stumpyPoseLocked;
    private Vector3 stumpyCameraPosition;
    private Quaternion stumpyCameraRotation;

    private MeshCollider road;
    private float lift;
    private Quaternion chaseRotation;
    public const float FinishRevealSeconds = 3.2f;
    private RacerProgress progress;
    private Camera lens;
    private float finishAt = -1f;
    private float startBearing, startDistance, startHeight, startFov;
    private Quaternion initialView;

    private void Start()
    {
        lens = GetComponent<Camera>();
        if (lens) baseFov = lens.fieldOfView;
        road = GameObject.Find("Raceway Road")?.GetComponent<MeshCollider>();
    }

    // Orbit in the moving kart's frame. Start on the actual chase bearing
    // (including rear view), then hold a low three-quarter tracking shot.
    private void TrackFinish()
    {
        var heading = Quaternion.Euler(0f, Target.eulerAngles.y, 0f);
        if (finishAt < 0f)
        {
            finishAt = Time.unscaledTime;
            Vector3 offset = Quaternion.Inverse(heading) * (transform.position - Target.position);
            startHeight = Mathf.Max(1f, offset.y);
            startDistance = Mathf.Clamp(new Vector2(offset.x, offset.z).magnitude, 3f, 9f);
            startBearing = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            initialView = transform.rotation;
            if (lens) startFov = lens.fieldOfView;
            stumpyPoseLocked = false;
            lift = 0f;
        }

        // In reduced mode cut straight to the same results framing.
        float age = MotionSettings.Reduced ? FinishRevealSeconds : Time.unscaledTime - finishAt;
        if (lens) lens.fieldOfView = Mathf.Lerp(startFov, baseFov, Mathf.SmoothStep(0f, 1f, age / .75f));
        float sweep = Mathf.SmoothStep(0f, 1f, age / 2.05f);
        float settle = Mathf.SmoothStep(0f, 1f, (age - 1.65f) / 1.6f);
        var bearing = Mathf.LerpAngle(startBearing, 16f, sweep) + 16f * settle;
        var arm = heading * Quaternion.Euler(0f, bearing, 0f) * Vector3.forward;
        float distance = Mathf.Lerp(startDistance, 3.65f, sweep) + .5f * settle;
        if (lens && lens.aspect < 1.65f)
            distance += settle * (1.65f - lens.aspect) * 2f;
        Vector3 eye = Target.position + arm * distance +
            Vector3.up * Mathf.Lerp(startHeight, 1.19f, sweep);
        var focus = Target.position + Vector3.up * (.9f - .33f * settle);
        // Translate instead of yawing the lens. This keeps the driver's
        // proportions intact as the timing card opens on the right.
        if (lens && settle > 0f)
        {
            float halfWidth = (eye - focus).magnitude * lens.aspect *
                Mathf.Tan(lens.fieldOfView * Mathf.Deg2Rad * .5f);
            var truck = Vector3.Cross(arm, Vector3.up) * (.47f * halfWidth * settle);
            eye += truck;
            focus += truck;
        }
        eye += Vector3.up * RoadClearance(road, Target.position, eye);
        var aim = Quaternion.LookRotation(focus - eye, Vector3.up);
        transform.SetPositionAndRotation(eye, Quaternion.Slerp(initialView, aim,
            Mathf.SmoothStep(0f, 1f, age / .32f)));
    }

    // Keep the sightline clear across launch lips. Sample the road directly
    // so racers, weapons and overhead scenery cannot push the camera up.
    public static float RoadClearance(MeshCollider surface, Vector3 kart, Vector3 eye)
    {
        if (!surface) return 0f;
        float required = 0f;
        for (int i = 1; i <= 5; i++)
        {
            float t = i * .2f;
            Vector3 point = Vector3.Lerp(kart, eye, t);
            if (surface.Raycast(new Ray(point + Vector3.up * 4f, Vector3.down), out var hit, 4.15f))
                required = Mathf.Max(required, (hit.point.y + .15f - point.y) / t);
        }
        return Mathf.Min(required, 3f);
    }

    private void LateUpdate()
    {
        if (Target == null) return;
        bool reset = statusTarget != Target;
        if (reset)
        {
            statusTarget = Target;
            motor = Target.GetComponent<KartMotor>();
            lastKartPosition = Target.position;
            pace = surge = lift = 0f;
            chaseRotation = transform.rotation;
            targetItems = Target.GetComponent<ItemHolder>();
            progress = Target.GetComponent<RacerProgress>();
            finishAt = -1f;
            stumpyPoseLocked = false;
        }
        if (progress && progress.Finished && progress.Director &&
            progress.Director.State == RaceState.Results)
        {
            TrackFinish();
            return;
        }
        if (!reset && Time.timeScale == 0f) return;
        reset |= finishAt >= 0f;
        finishAt = -1f;
        bool stumpySpinning = targetItems != null &&
            targetItems.ActiveStatus == HeldItemKind.Stumpy &&
            targetItems.StatusRemaining > 0f;
        if (stumpySpinning)
        {
            if (!stumpyPoseLocked)
            {
                stumpyCameraPosition = transform.position;
                stumpyCameraRotation = transform.rotation;
                stumpyPoseLocked = true;
            }
            // Keep the entire viewpoint stationary while the kart spins and
            // travels in a circle inside the frame. Following resumes after
            // the status expires and catches up to the kart's new heading.
            transform.SetPositionAndRotation(stumpyCameraPosition,
                stumpyCameraRotation);
            return;
        }
        Vector3 delta = Target.position - lastKartPosition;
        lastKartPosition = Target.position;
        if (stumpyPoseLocked) delta = Vector3.zero;
        stumpyPoseLocked = false;
        reset |= delta.sqrMagnitude > 18f * 18f;

        // Ease the lens wider with road speed, plus a short extra push under
        // power. No roll or noise, and no zoom from falling or reversing.
        if (!motor || MotionSettings.Reduced || reset) pace = surge = 0f;
        else
        {
            float fraction = Mathf.InverseLerp(4f, motor.MaximumHorizontalSpeed, motor.ForwardSpeedMetersPerSecond);
            pace = Mathf.Lerp(pace, Mathf.SmoothStep(0f, 1f, fraction), 1f - Mathf.Exp(-4f * Time.deltaTime));
            surge = Mathf.Lerp(surge, motor.IsBoosting ? fraction : 0f, 1f - Mathf.Exp(-7f * Time.deltaTime));
        }

        // Smooth the chase arm relative to the moving kart. World-space lag
        // previously added over five metres of unwanted distance at 75 mph.
        float distance = FollowDistance + pace * .9f + surge * .25f;
        float height = Height + pace * .18f;
        Vector3 desired = Target.position - Target.forward * distance + Vector3.up * height;
        var aim = Quaternion.LookRotation(Target.forward * 12f + Vector3.down * (height - 1.3f), Vector3.up);
        if (reset)
        {
            chaseEye = desired;
            chaseRotation = aim;
        }
        else
        {
            delta.y = 0f;
            chaseEye = Vector3.Lerp(chaseEye + delta, desired, 1f - Mathf.Exp(-PositionSharpness * Time.deltaTime));
            chaseEye.y = Mathf.Clamp(chaseEye.y, desired.y - .5f, desired.y + .5f);
            chaseRotation = Quaternion.Slerp(chaseRotation, aim, 1f - Mathf.Exp(-RotationSharpness * Time.deltaTime));
        }

        // Keep the forward rig live behind the rear cut so neither direction
        // inherits movement, clearance or rotation from the opposite view.
        float clearance = RoadClearance(road, Target.position, chaseEye);
        lift = reset ? clearance : Mathf.Max(clearance, lift - Time.deltaTime * 6f);
        if (lens) lens.fieldOfView = LookBehind ? baseFov : baseFov + pace * 4f + surge * 2f;
        if (LookBehind)
        {
            Vector3 front = Target.position + Target.forward * FollowDistance + Vector3.up * Height;
            float rise = RoadClearance(road, Target.position, front);
            var back = Quaternion.LookRotation(-Target.forward * 12f + Vector3.down * (Height - .12f), Vector3.up);
            transform.SetPositionAndRotation(front + Vector3.up * rise,
                back * Quaternion.Euler(Mathf.Atan2(rise, FollowDistance) * Mathf.Rad2Deg, 0f, 0f));
        }
        else transform.SetPositionAndRotation(chaseEye + Vector3.up * lift,
            chaseRotation * Quaternion.Euler(Mathf.Atan2(lift, distance) * Mathf.Rad2Deg, 0f, 0f));
    }
}
