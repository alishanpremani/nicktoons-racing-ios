using UnityEngine;

/// <summary>Automatic speed arrow. It does not spend the token reserve.</summary>
[RequireComponent(typeof(Collider))]
public sealed class TrackBoostPad : MonoBehaviour
{
    public float SpeedMultiplier = 1.2f;
    public float DurationSeconds = 1.3f;

    private void OnTriggerEnter(Collider other)
    {
        var driver = ProjectilePickup.Collector(other);
        KartMotor motor = driver ? driver.Motor : other.GetComponentInParent<KartMotor>();
        if (motor != null)
            motor.ApplyTrackBoost(SpeedMultiplier, DurationSeconds);
    }
}
