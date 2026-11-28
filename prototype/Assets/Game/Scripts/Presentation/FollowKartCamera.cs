using UnityEngine;

public sealed class FollowKartCamera : MonoBehaviour
{
    public Transform Target;
    public float FollowDistance = 8f;
    public float Height = 5f;
    public float PositionSharpness = 6f;
    public float RotationSharpness = 8f;

    private void LateUpdate()
    {
        if (Target == null) return;
        Vector3 desiredPosition = Target.position - Target.forward * FollowDistance + Vector3.up * Height;
        if (Time.frameCount < 3) transform.position = desiredPosition;
        else transform.position = Vector3.Lerp(transform.position, desiredPosition,
            1f - Mathf.Exp(-PositionSharpness * Time.deltaTime));
        Vector3 lookAt = Target.position + Target.forward * 6f + Vector3.up * 1.3f;
        Quaternion desiredRotation = Quaternion.LookRotation(lookAt - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
            1f - Mathf.Exp(-RotationSharpness * Time.deltaTime));
    }
}
