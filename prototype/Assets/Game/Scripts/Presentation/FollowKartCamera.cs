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

    private void LateUpdate()
    {
        if (Target == null) return;
        if (statusTarget != Target)
        {
            statusTarget = Target;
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
        bool justReleasedStumpy = stumpyPoseLocked;
        stumpyPoseLocked = false;
        Vector3 viewingDirection = LookBehind ? -Target.forward : Target.forward;
        // Keep the camera on the same side of the kart. LOOK BACK changes only
        // its rotation, so there is no orbit or sideways translation.
        Vector3 desiredPosition = Target.position - Target.forward * FollowDistance +
            Vector3.up * Height;
        bool changedView = LookBehind != previousLookBehind;
        // A recovery teleports the kart back to the road; follow immediately
        // so the camera does not linger over the ocean after respawn.
        if (Time.frameCount < 3 ||
            (!justReleasedStumpy &&
             Vector3.Distance(transform.position, desiredPosition) > 18f))
            transform.position = desiredPosition;
        else transform.position = Vector3.Lerp(transform.position, desiredPosition,
            1f - Mathf.Exp(-PositionSharpness * Time.deltaTime));
        Quaternion desiredRotation = Quaternion.LookRotation(
            viewingDirection * 12f + Vector3.down * (Height - 1.3f), Vector3.up);
        if (Time.frameCount < 3 || changedView) transform.rotation = desiredRotation;
        else transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
            1f - Mathf.Exp(-RotationSharpness * Time.deltaTime));
        previousLookBehind = LookBehind;
    }
}
