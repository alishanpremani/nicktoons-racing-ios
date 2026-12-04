using UnityEngine;

public sealed class FollowKartCamera : MonoBehaviour
{
    public Transform Target;
    public float FollowDistance = 6.5f;
    public float Height = 3.8f;
    public float PositionSharpness = 6f;
    public float RotationSharpness = 8f;
    public bool LookBehind;

    private bool previousLookBehind;

    private void LateUpdate()
    {
        if (Target == null) return;
        Vector3 viewingDirection = LookBehind ? -Target.forward : Target.forward;
        // Keep the camera on the same side of the kart. LOOK BACK changes only
        // its rotation, so there is no orbit or sideways translation.
        Vector3 desiredPosition = Target.position - Target.forward * FollowDistance +
            Vector3.up * Height;
        bool changedView = LookBehind != previousLookBehind;
        // A recovery teleports the kart back to the road; follow immediately
        // so the camera does not linger over the ocean after respawn.
        if (Time.frameCount < 3 ||
            Vector3.Distance(transform.position, desiredPosition) > 18f)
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
