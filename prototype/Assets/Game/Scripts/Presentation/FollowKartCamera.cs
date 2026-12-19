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

    private void Start()
    {
        road = GameObject.Find("Raceway Road")?.GetComponent<MeshCollider>();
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
            stumpyPoseLocked = false;
        }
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
