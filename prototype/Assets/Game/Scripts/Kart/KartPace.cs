using UnityEngine;

// Free bursts share the kart's existing speed ceiling, never its fuel tank.
[RequireComponent(typeof(KartMotor), typeof(RacerProgress))]
public sealed class KartPace : MonoBehaviour
{
    public const float LaunchWindow = .5f;
    const float DraftSeconds = .85f;
    KartMotor motor;
    RacerProgress racer;
    float charge, launchUntil, burstUntil, readyAt;
    bool launched;
    public bool Armed { get; private set; }
    public bool Launching => launchUntil > Time.time && !motor.TurboDisabled;
    public bool DraftBurst => burstUntil > Time.time && !motor.TurboDisabled;
    public float DraftFraction => Mathf.Clamp01(charge / DraftSeconds);
    public float SpeedFactor => Launching ? 1.20f : DraftBurst ? 1.16f : 1f;

    void Awake()
    {
        motor = GetComponent<KartMotor>();
        racer = GetComponent<RacerProgress>();
        motor.Pace = this;
    }

    public void TapBoost()
    {
        RaceDirector race = racer.Director;
        if (Time.timeScale > 0 && race && race.State == RaceState.Countdown &&
            race.CountdownRemaining <= LaunchWindow && race.CountdownRemaining > 0f)
            Armed = true;
    }

    public void Launch()
    {
        var race = racer.Director;
        if (launched || !race || !race.RaceActive || race.ElapsedRaceSeconds > .15f ||
            motor.TurboDisabled || motor.IsStunned) return;
        Armed = false;
        launched = true;
        launchUntil = Time.time + 1.15f;
        motor.LaunchAcceleration = 1.45f;
    }

    void FixedUpdate()
    {
        var race = racer.Director;
        if (!race || !race.RaceActive || racer.Finished)
        {
            if (!race || race.State != RaceState.Countdown)
            {
                motor.LaunchAcceleration = 1f;
                launchUntil = burstUntil = charge = 0f;
                Armed = false;
            }
            return;
        }
        if (Armed) Launch();
        if (motor.TurboDisabled || motor.IsStunned)
        {
            burstUntil = launchUntil = charge = 0f;
            Armed = false;
        }
        if (!Launching) motor.LaunchAcceleration = 1f;
        if (race.Mode == RaceMode.TimeTrial || Time.time < readyAt || Launching ||
            motor.IsStunned || motor.TurboDisabled || motor.OffTrack || motor.IsAirborne ||
            motor.ForwardSpeedMetersPerSecond < 8f ||
            Mathf.Abs(motor.ItemSpinDegreesPerSecond) > 1f)
        {
            charge = 0f;
            return;
        }

        // A narrow, heading-aligned wake. Fade rather than reset on a brief
        // lateral correction. Occlusion prevents drafting through a hairpin wall.
        if (motor.ThrottleInput <= 0f)
        {
            charge = Mathf.Max(0f, charge - Time.fixedDeltaTime * .55f);
            return;
        }
        bool inWake = false;
        foreach (var other in race.Racers)
        {
            if (!other || other == racer || other.Finished || !other.gameObject.activeInHierarchy) continue;
            Vector3 gap = other.transform.position - transform.position;
            if (gap.sqrMagnitude > 152f || Mathf.Abs(gap.y) > 1.4f) continue;
            Vector3 ahead = other.transform.forward;
            float distance = Vector3.Dot(gap, ahead);
            if (distance < 2f || distance > 12f || Vector3.Dot(transform.forward, ahead) < .93f ||
                Mathf.Abs(Vector3.Dot(gap, other.transform.right)) > 1.35f + .045f * distance) continue;
            if (!other.TryGetComponent<KartMotor>(out var leader) ||
                leader.ForwardSpeedMetersPerSecond < 8f || leader.OffTrack ||
                leader.IsStunned || leader.IsAirborne) continue;
            Vector3 eye = transform.position + Vector3.up * .65f;
            if (Physics.Raycast(eye, gap.normalized, out var hit, gap.magnitude, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore) && hit.rigidbody != leader.GetComponent<Rigidbody>()) continue;
            inWake = true;
            break;
        }
        charge = Mathf.Max(0f, charge + Time.fixedDeltaTime * (inWake ? 1f : -2f));
        if (charge < DraftSeconds) return;
        charge = 0f;
        burstUntil = Time.time + 1.3f;
        readyAt = burstUntil + 1.7f;
    }

    void OnDisable()
    {
        if (!motor) return;
        motor.LaunchAcceleration = 1f;
        launchUntil = burstUntil = charge = 0f;
        Armed = false;
    }
}
