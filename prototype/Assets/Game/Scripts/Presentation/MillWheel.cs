using UnityEngine;

public sealed class MillWheel : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.forward, -16f * Time.deltaTime, Space.Self);
    }
}
