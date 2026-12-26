using UnityEngine;

public sealed class BoostReserve : MonoBehaviour
{
    public float Capacity = 10f;
    public float DrainPerSecond = 2.5f;
    // Reserve persists until the player spends it. Passive leaking made the
    // final 0.2 units appear to drain slowly after boosting had stopped.
    public float LeakPerSecond = 0f;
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
        float before = Current;
        BankDrift(amount);
        LastPickupAmount = Current - before;
        LastPickupTime = Time.time;
    }

    // Drift rewards refill the tank without triggering pickup sound or art.
    public void BankDrift(float amount)
    {
        if (amount <= 0f) return;
        Current = Mathf.Clamp(Current + amount, 0f, Mathf.Max(0f, Capacity));
        lastPickupTime = Time.time;
    }

    public float Take(float requested)
    {
        float taken = Mathf.Clamp(requested, 0f, Current);
        Current -= taken;
        return taken;
    }

    public bool TrySpend(float deltaTime)
    {
        float drain = Mathf.Max(0f, DrainPerSecond) * deltaTime;
        if (Current <= 0f || drain <= 0f) return false;
        // The last fraction is still useful. A fixed 0.25-unit activation
        // threshold previously stranded that amount while the meter leaked.
        Current = Mathf.Max(0f, Current - drain);
        return true;
    }
}
