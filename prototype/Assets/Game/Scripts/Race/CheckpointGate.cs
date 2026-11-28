using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class CheckpointGate : MonoBehaviour
{
    public int Index;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        RacerProgress racer = other.GetComponentInParent<RacerProgress>();
        if (racer == null) return;
        Rigidbody body = racer.GetComponent<Rigidbody>();
        if (body == null || Vector3.Dot(body.linearVelocity, transform.forward) <= 0.2f) return;
        racer.PassGate(Index);
    }
}
