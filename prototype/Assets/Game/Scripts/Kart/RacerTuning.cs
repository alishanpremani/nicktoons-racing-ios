using UnityEngine;

/// <summary>Every driver spends 15 points over five traits. Three is standard.</summary>
public readonly struct RacerTuning
{
    public readonly int Acceleration, Handling, Weight, Grip, Drift;

    private RacerTuning(int acceleration, int handling, int weight, int grip, int drift)
    {
        Acceleration = acceleration;
        Handling = handling;
        Weight = weight;
        Grip = grip;
        Drift = drift;
    }

    // Same stable ids as RacerVisualIdentity. Art swaps never swap the motor.
    private static readonly RacerTuning[] Profiles =
    {
        new RacerTuning(3,3,3,3,3), // 00
        new RacerTuning(2,2,5,4,2), // 01
        new RacerTuning(5,4,1,3,2), // 02
        new RacerTuning(4,3,2,2,4), // 03
        new RacerTuning(3,4,2,5,1), // 04
        new RacerTuning(2,3,4,2,4), // 05
        new RacerTuning(3,4,3,3,2), // 06
        new RacerTuning(4,2,4,2,3), // 07
        new RacerTuning(3,5,2,2,3), // 08
        new RacerTuning(2,2,5,2,4), // 09
        new RacerTuning(4,3,1,2,5), // 10
        new RacerTuning(2,3,4,5,1), // 11
        new RacerTuning(2,3,3,2,5)  // 12
    };

    public static RacerTuning For(int racerId) =>
        Profiles[racerId >= 0 && racerId < Profiles.Length ? racerId : 0];

    public float MassKg => 180f + 20f * (Weight - 3);

    // Invoked exactly once by BeginRace after the menu choice has settled.
    // Preserve each scene's baseline and the player's difficulty speed offset.
    public void Apply(KartMotor motor)
    {
        motor.Acceleration *= 1f + .075f * (Acceleration - 3);
        float turn = 1f + .055f * (Handling - 3);
        motor.TurnRateAtSpeed *= turn;
        motor.TurnRateAtRest *= turn;
        motor.GetComponent<Rigidbody>().mass = MassKg;
        motor.LateralGrip *= 1f + .09f * (Grip - 3);
        motor.SlideTurnMultiplier += .06f * (Drift - 3);
        motor.SlideSpeedRetention = Mathf.Clamp01(motor.SlideSpeedRetention + .02f * (Drift - 3));
    }
}
