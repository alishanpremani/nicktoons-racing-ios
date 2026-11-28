using UnityEngine;

/// <summary>
/// Animates only the mesh hierarchy. KartMotor remains the sole authority for
/// speed, heading and collisions. It also follows racer art swapped in the menu.
/// </summary>
public sealed class KartVisualAnimator : MonoBehaviour
{
    private const float WheelRadius = 0.23f;
    private const float HitDuration = 0.7f;
    private const float ItemDuration = 0.38f;

    private KartMotor motor;
    private RacerProgress progress;
    private RacerVisualIdentity identity;
    private Transform visual;
    private Transform driver;
    private Transform[] wheels;
    private Quaternion[] wheelRestRotations;
    private Vector3 visualRestPosition;
    private Quaternion visualRestRotation;
    private Vector3 driverRestPosition;
    private Quaternion driverRestRotation;
    private float wheelAngle;

    private void Awake()
    {
        motor = GetComponent<KartMotor>();
        progress = GetComponent<RacerProgress>();
        identity = GetComponent<RacerVisualIdentity>();
    }

    private void LateUpdate()
    {
        // RacerVisualFactory creates art before the bootstrap adds the motor,
        // progress and rigidbody. Resolve them after scene assembly so this
        // visual-only component cannot create duplicate physics components.
        if (motor == null) motor = GetComponent<KartMotor>();
        if (progress == null) progress = GetComponent<RacerProgress>();
        if (identity == null) identity = GetComponent<RacerVisualIdentity>();
        if (motor == null || identity == null || identity.VisualRoot == null)
            return;
        if (visual != identity.VisualRoot) BindVisual(identity.VisualRoot);
        if (visual == null) return;

        float dt = Time.deltaTime;
        float speed = motor.ForwardSpeedMetersPerSecond;
        float speedRatio = Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(1f, motor.TopSpeed));
        float steer = motor.SteerInput;
        bool racing = progress != null && progress.Director != null &&
            progress.Director.State == RaceState.Racing;
        bool finished = progress != null && progress.Finished;
        float clock = Time.time;
        float hitAge = clock - motor.LastHitTime;
        float itemAge = clock - motor.LastItemUseTime;
        float hitWeight = motor.LastHitTime > 0f && hitAge >= 0f && hitAge < HitDuration
            ? 1f - hitAge / HitDuration : 0f;
        float itemWeight = motor.LastItemUseTime > 0f && itemAge >= 0f && itemAge < ItemDuration
            ? Mathf.Sin(itemAge / ItemDuration * Mathf.PI) : 0f;

        wheelAngle = Mathf.Repeat(wheelAngle + speed / WheelRadius * Mathf.Rad2Deg * dt, 360f);
        for (int i = 0; i < wheels.Length; i++)
        {
            if (wheels[i] == null) continue;
            float frontSteer = wheels[i].localPosition.z > 0f ? steer * 21f : 0f;
            wheels[i].localRotation = Quaternion.Euler(0f, frontSteer, 0f) *
                wheelRestRotations[i] * Quaternion.Euler(0f, wheelAngle, 0f);
        }

        float bounce = racing ? Mathf.Sin(clock * (13f + speedRatio * 7f)) *
            (0.006f + speedRatio * 0.018f) : 0f;
        float boostLift = motor.IsBoosting ? 0.035f : 0f;
        float hitShake = hitWeight * Mathf.Sin(hitAge * 41f) * 8f;
        float celebration = finished ? Mathf.Sin(clock * 10f) : 0f;
        visual.localPosition = visualRestPosition +
            Vector3.up * (bounce + boostLift + Mathf.Abs(celebration) * 0.04f);
        visual.localRotation = visualRestRotation * Quaternion.Euler(
            -speedRatio * 1.5f, 0f, -steer * speedRatio * 3.5f + hitShake);

        if (driver == null) return;
        driver.localPosition = driverRestPosition + Vector3.up *
            (bounce * 0.7f + Mathf.Abs(celebration) * 0.10f);
        driver.localRotation = driverRestRotation * Quaternion.Euler(
            -itemWeight * 17f + (finished ? -celebration * 5f : 0f),
            itemWeight * 8f,
            -steer * speedRatio * 10f + hitShake * 1.1f +
            (finished ? celebration * 9f : 0f));
    }

    private void BindVisual(Transform root)
    {
        RestoreVisual();
        visual = root;
        visualRestPosition = root.localPosition;
        visualRestRotation = root.localRotation;
        driver = root.Find("Driver Visual");
        if (driver != null)
        {
            driverRestPosition = driver.localPosition;
            driverRestRotation = driver.localRotation;
        }
        Transform kart = root.Find("Kart Visual");
        if (kart == null)
        {
            wheels = new Transform[0];
            wheelRestRotations = new Quaternion[0];
            return;
        }
        Transform[] descendants = kart.GetComponentsInChildren<Transform>(true);
        int count = 0;
        foreach (Transform part in descendants)
            if (part.name == "Wheel") count++;
        wheels = new Transform[count];
        wheelRestRotations = new Quaternion[count];
        int index = 0;
        foreach (Transform part in descendants)
        {
            if (part.name != "Wheel") continue;
            wheels[index] = part;
            wheelRestRotations[index] = part.localRotation;
            index++;
        }
        wheelAngle = 0f;
    }

    private void OnDisable() => RestoreVisual();

    private void RestoreVisual()
    {
        if (visual != null)
        {
            visual.localPosition = visualRestPosition;
            visual.localRotation = visualRestRotation;
        }
        if (driver != null)
        {
            driver.localPosition = driverRestPosition;
            driver.localRotation = driverRestRotation;
        }
        if (wheels != null)
            for (int i = 0; i < wheels.Length; i++)
                if (wheels[i] != null) wheels[i].localRotation = wheelRestRotations[i];
    }
}
