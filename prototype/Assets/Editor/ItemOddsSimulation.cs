using System;
using UnityEditor;
using UnityEngine;

/// <summary>Runs deterministic Monte Carlo checks without exporting a build.</summary>
public static class ItemOddsSimulation
{
    private const int DrawsPerPlace = 1000000;
    private const int ItemCount = (int)HeldItemKind.TimeMachine + 1;

    [MenuItem("Nicktoons Prototype/Simulate Item Odds")]
    public static void Run()
    {
        UnityEngine.Random.State previousState = UnityEngine.Random.state;
        UnityEngine.Random.InitState(20261204);
        try
        {
            float previousStrong = -1f;
            float previousWeak = float.PositiveInfinity;
            for (int place = 1; place <= 8; place++)
            {
                int[] counts = new int[ItemCount];
                float probabilitySum = 0f;
                for (int kind = 1; kind < ItemCount; kind++)
                    probabilitySum += ItemDropOdds.Probability(place,
                        (HeldItemKind)kind);
                Require(Mathf.Abs(probabilitySum - 1f) < 0.00001f,
                    "Probabilities do not sum to one at place " + place);
                Require(Mathf.Abs(ItemDropOdds.Probability(place,
                    HeldItemKind.Shield) - ItemDropOdds.ShieldChance) < 0.000001f,
                    "Shield chance changed at place " + place);

                float lockedTotal = 0f;
                for (int kind = 1; kind < ItemCount; kind++)
                    lockedTotal += ItemDropOdds.Probability(place, (HeldItemKind)kind, false);
                Require(Mathf.Abs(lockedTotal - 1f) < .00001f &&
                    ItemDropOdds.Probability(place, HeldItemKind.CameraFlash, false) == 0f &&
                    ItemDropOdds.Probability(place, HeldItemKind.CameraFlash) < .03f,
                    "Flash limit at place " + place);
                for (int draw = 0; draw < 10000; draw++)
                    Require(ItemDropOdds.Draw(place, false) != HeldItemKind.CameraFlash,
                        "Flash granted during cooldown");

                float weak = SumChance(place, HeldItemKind.GrittyLitter,
                    HeldItemKind.Trashcan, HeldItemKind.Powder,
                    HeldItemKind.Goooze, HeldItemKind.TotemMagic);
                float strong = SumChance(place, HeldItemKind.Jellyfish,
                    HeldItemKind.CameraFlash, HeldItemKind.Stumpy);
                Require(weak < previousWeak && strong > previousStrong,
                    "Item strength does not improve with place " + place);
                previousWeak = weak;
                previousStrong = strong;

                for (int draw = 0; draw < DrawsPerPlace; draw++)
                {
                    HeldItemKind item = ItemDropOdds.Draw(place);
                    Require(item > HeldItemKind.None &&
                        (int)item < ItemCount, "Invalid item draw");
                    counts[(int)item]++;
                }
                Require(counts[(int)HeldItemKind.TimeMachine] == 0 ||
                    place > 1, "Leader drew Time Machine");
                for (int kind = 1; kind < ItemCount; kind++)
                {
                    float expected = ItemDropOdds.Probability(place,
                        (HeldItemKind)kind);
                    float observed = counts[kind] / (float)DrawsPerPlace;
                    Require(Mathf.Abs(observed - expected) < 0.002f,
                        "Observed odds differ from expected at place " +
                        place + " for " + (HeldItemKind)kind);
                }
                Debug.Log("Item odds place " + place + "/8: shield " +
                    Percent(counts[(int)HeldItemKind.Shield] /
                        (float)DrawsPerPlace) + "% (expected 10%), flash " + Percent(counts[(int)HeldItemKind.CameraFlash] / (float)DrawsPerPlace) + "%, weak " +
                    Percent(weak) + "%, strong " + Percent(strong) +
                    "%, Stumpy " +
                    Percent(counts[(int)HeldItemKind.Stumpy] /
                        (float)DrawsPerPlace) + "%");
            }
            Debug.Log("Item odds simulation PASSED: 8,000,000 seeded draws; " +
                "fixed Shield, monotonic power, and no first-place Time Machine.");
        }
        finally
        {
            UnityEngine.Random.state = previousState;
        }
    }

    private static float SumChance(int place, params HeldItemKind[] items)
    {
        float sum = 0f;
        foreach (HeldItemKind item in items)
            sum += ItemDropOdds.Probability(place, item);
        return sum;
    }

    private static string Percent(float chance) =>
        (chance * 100f).ToString("0.00");

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
