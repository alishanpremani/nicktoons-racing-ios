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
        Vector3 desiredPosition = Target.position - viewingDirection * FollowDistance + Vector3.up * Height;
        Vector3 lookAt = Target.position + viewingDirection * 6f + Vector3.up * 1.3f;
        // A quick rear glance must not orbit through the kart or hide the road
        // while the camera crosses from one side to the other.
        bool changedView = LookBehind != previousLookBehind;
        if (Time.frameCount < 3 || changedView) transform.position = desiredPosition;
        else transform.position = Vector3.Lerp(transform.position, desiredPosition,
            1f - Mathf.Exp(-PositionSharpness * Time.deltaTime));
        Quaternion desiredRotation = Quaternion.LookRotation(lookAt - transform.position, Vector3.up);
        if (Time.frameCount < 3 || changedView) transform.rotation = desiredRotation;
        else transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
            1f - Mathf.Exp(-RotationSharpness * Time.deltaTime));
        previousLookBehind = LookBehind;
    }
}
