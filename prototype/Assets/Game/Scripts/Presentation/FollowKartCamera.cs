using UnityEngine;

public sealed class FollowKartCamera : MonoBehaviour
{
    public Transform Target;
    public float FollowDistance = 5.5f;
    public float Height = 3.3f;
    public float PositionSharpness = 6f;
    public float RotationSharpness = 8f;
    public bool LookBehind;

    private bool previousLookBehind;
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
    private float startBearing, startDistance, startHeight;
    private Quaternion initialView;

    private void Start()
    {
        lens = GetComponent<Camera>();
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
            stumpyPoseLocked = false;
            lift = 0f;
        }

        float age = Time.unscaledTime - finishAt;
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
        if (statusTarget != Target)
        {
            statusTarget = Target;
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
        transform.position -= Vector3.up * lift;
        bool justReleasedStumpy = stumpyPoseLocked;
        stumpyPoseLocked = false;
        Vector3 viewingDirection = LookBehind ? -Target.forward : Target.forward;
        // Cut to a front-mounted chase view so the driver stays in frame.
        Vector3 desiredPosition = Target.position - viewingDirection * FollowDistance +
            Vector3.up * Height;
        bool changedView = LookBehind != previousLookBehind;
        // A recovery teleports the kart back to the road; follow immediately
        // so the camera does not linger over the ocean after respawn.
        if (Time.frameCount < 3 || changedView || LookBehind ||
            (!justReleasedStumpy &&
             Vector3.Distance(transform.position, desiredPosition) > 18f))
            transform.position = desiredPosition;
        else transform.position = Vector3.Lerp(transform.position, desiredPosition,
            1f - Mathf.Exp(-PositionSharpness * Time.deltaTime));
        float clearance = RoadClearance(road, Target.position, transform.position);
        lift = changedView ? clearance : Mathf.Max(clearance, lift - Time.deltaTime * 6f);
        var eye = transform.position;
        transform.position = eye + Vector3.up * lift;
        Quaternion desiredRotation = Quaternion.LookRotation(
            viewingDirection * 12f + Vector3.down * (Height - (LookBehind ? .12f : 1.3f)), Vector3.up);
        if (Time.frameCount < 3 || changedView || LookBehind) chaseRotation = desiredRotation;
        else chaseRotation = Quaternion.Slerp(chaseRotation, desiredRotation,
            1f - Mathf.Exp(-RotationSharpness * Time.deltaTime));
        transform.rotation = chaseRotation * Quaternion.Euler(Mathf.Atan2(lift, FollowDistance) * Mathf.Rad2Deg, 0f, 0f);
        previousLookBehind = LookBehind;
    }
}
