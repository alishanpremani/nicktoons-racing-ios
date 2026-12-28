using System;
using UnityEngine;

// Editor-only regression for the 7-lap result with a blank fourth split.
// No player identities, saved records or time-trial bests are touched.
public static class LapTimingCheck
{
    public static void Run()
    {
        var test = new GameObject("Split check") { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            var race = test.AddComponent<RaceDirector>();
            race.enabled = false;
            race.CheckpointsPerLap = 2;
            race.TotalLaps = 7;
            typeof(RaceDirector).GetProperty("State").SetValue(race, RaceState.Racing);
            var clock = typeof(RaceDirector).GetProperty("ElapsedRaceSeconds");
            var kart = test.AddComponent<RacerProgress>();
            var rival = test.AddComponent<RacerProgress>();
            kart.Director = rival.Director = race;
            kart.ResetProgress();
            rival.ResetProgress();
            void Cross(RacerProgress driver, float time)
            {
                clock.SetValue(race, time);
                driver.PassGate(1);
                driver.PassGate(0);
            }
            void Check(bool valid, string reason)
            {
                if (!valid) throw new InvalidOperationException(reason);
                Debug.Log("PASS " + reason);
            }

            foreach (float time in new[] { 26.6f, 48.3f, 72.2f })
            {
                Cross(kart, time);
                Cross(rival, time);
            }
            clock.SetValue(race, 80f);
            kart.WarpAheadOf(rival, 6f);
            Check(kart.LapsCompleted == 3 && Mathf.Approximately(kart.CurrentLapSeconds, 7.8f),
                "same-lap warp preserves timer");
            Cross(rival, 93f);
            clock.SetValue(race, 94.2f);
            kart.WarpAheadOf(rival, 8f);
            Check(kart.WarpedLaps[3] && Mathf.Approximately(kart.LapTimes[3], 22f) &&
                kart.CurrentLapSeconds == 0f, "cross-line warp records the fourth split");
            foreach (float time in new[] { 118.3f, 140.9f, 164.1f }) Cross(kart, time);
            float total = 0f;
            foreach (var split in kart.LapTimes) total += split;
            Check(kart.Finished && Mathf.Approximately(total, kart.FinishTime) &&
                !kart.WarpedLaps[4], "seven splits account for the entire race");
            kart.ResetProgress();
            Check(kart.LapTimes[3] == 0f && !kart.WarpedLaps[3], "retry clears warp flags");
            kart.WarpAheadOf(rival, 8f);
            Check(kart.LapsCompleted == 4 && kart.WarpedLaps[1] && kart.LapTimes[1] == 0f &&
                kart.LapTimes[0] == 164.1f, "whole skipped laps marked without fabricating times");
        }
        finally { UnityEngine.Object.DestroyImmediate(test); }
    }
}
