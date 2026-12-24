using UnityEngine;

/// <summary>Private-prototype item balance for an eight-racer field.</summary>
public static class ItemDropOdds
{
    // Shield is drawn before all other items so its actual chance does not
    // change when the rank weights or the eligible item pool change.
    public const float ShieldChance = 0.10f;
    private const int LastPlace = 8;
    private const float FavoredWeight = 3f;
    private const float UnfavoredWeight = 0.3f;

    // Explicit weakest-to-strongest order: enum values are not power ranks.
    private static readonly HeldItemKind[] PowerOrder =
    {
        HeldItemKind.GrittyLitter,
        HeldItemKind.Trashcan,
        HeldItemKind.Powder,
        HeldItemKind.Goooze,
        HeldItemKind.TotemMagic,
        HeldItemKind.Coconut,
        HeldItemKind.Bubble,
        HeldItemKind.TimeMachine,
        HeldItemKind.Crouton,
        HeldItemKind.Jellyfish,
        HeldItemKind.CameraFlash,
        HeldItemKind.Stumpy
    };

    public static HeldItemKind Draw(int place, bool allowFlash = true)
    {
        place = Mathf.Clamp(place, 1, LastPlace);
        if (Random.value < ShieldChance) return HeldItemKind.Shield;

        float total = TotalWeight(place, allowFlash);
        float roll = Random.value * total;
        HeldItemKind lastEligible = HeldItemKind.Coconut;
        for (int i = 0; i < PowerOrder.Length; i++)
        {
            HeldItemKind item = PowerOrder[i];
            if (!Eligible(place, item, allowFlash)) continue;
            lastEligible = item;
            roll -= Weight(i, place);
            if (roll < 0f) return item;
        }
        // Unity's Random.value may return exactly 1.0. In that rare case,
        // return the final eligible item rather than an invalid draw.
        return lastEligible;
    }

    public static float Probability(int place, HeldItemKind item, bool allowFlash = true)
    {
        place = Mathf.Clamp(place, 1, LastPlace);
        if (item == HeldItemKind.Shield) return ShieldChance;
        if (!Eligible(place, item, allowFlash)) return 0f;
        for (int i = 0; i < PowerOrder.Length; i++)
            if (PowerOrder[i] == item)
                return (1f - ShieldChance) * Weight(i, place) /
                    TotalWeight(place, allowFlash);
        return 0f;
    }

    private static bool Eligible(int place, HeldItemKind item, bool allowFlash) =>
        (allowFlash || item != HeldItemKind.CameraFlash) &&
        item != HeldItemKind.None &&
        !(place == 1 && item == HeldItemKind.TimeMachine);

    private static float TotalWeight(int place, bool allowFlash)
    {
        float total = 0f;
        for (int i = 0; i < PowerOrder.Length; i++)
            if (Eligible(place, PowerOrder[i], allowFlash)) total += Weight(i, place);
        return total;
    }

    private static float Weight(int powerIndex, int place)
    {
        float power = powerIndex / (float)(PowerOrder.Length - 1);
        float behind = (Mathf.Clamp(place, 1, LastPlace) - 1f) /
            (LastPlace - 1f);
        float leaderWeight = Mathf.Lerp(FavoredWeight, UnfavoredWeight, power);
        float trailerWeight = Mathf.Lerp(UnfavoredWeight, FavoredWeight, power);
        // Reduce flash weight before normalizing the non-shield pool.
        float weight = Mathf.Lerp(leaderWeight, trailerWeight, behind);
        return PowerOrder[powerIndex] == HeldItemKind.CameraFlash ? weight * .2f : weight;
    }
}
