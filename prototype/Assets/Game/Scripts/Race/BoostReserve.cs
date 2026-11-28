using UnityEngine;

public sealed class BoostReserve : MonoBehaviour
{
    public float Capacity = 10f;
    public float DrainPerSecond = 2.5f;
    public float LeakPerSecond = 0.12f;
    public float PickupGraceSeconds = 1f;

    public float Current { get; private set; }
    public float LastPickupAmount { get; private set; }
    public float LastPickupTime { get; private set; } = -100f;

    private float lastPickupTime = float.NegativeInfinity;

    private void Update()
    {
        if (Current <= 0f || Time.time < lastPickupTime + PickupGraceSeconds) return;
        Current = Mathf.Max(0f, Current - LeakPerSecond * Time.deltaTime);
    }

    public void Add(float amount)
    {
        if (amount <= 0f) return;
        Current = Mathf.Clamp(Current + amount, 0f, Mathf.Max(0f, Capacity));
        lastPickupTime = Time.time;
        LastPickupAmount = amount;
        LastPickupTime = Time.time;
    }

    public bool TrySpend(float deltaTime)
    {
        if (Current < 0.25f || deltaTime <= 0f) return false;
        Current = Mathf.Max(0f, Current - Mathf.Max(0f, DrainPerSecond) * deltaTime);
        return true;
    }
}
