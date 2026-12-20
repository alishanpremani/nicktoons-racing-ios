using UnityEngine;

/// <summary>Persistent Cup 1 state. Racer slots are stable across the four scenes.</summary>
public static class CupProgression
{
    private const string Prefix = "nicktoons_private.cup1.";
    public const int RacerSlots = 8;
    public static readonly string[] Scenes =
        { "PlayableRace", "DamPrix", "RancidRaceway", "BikiniBottomBlowout" };
    public static readonly string[] TrackIds =
        { "reptar_hd_study_v3", "dam_prix_hd_study_v1", "rancid_raceway_hd_study_v1", "bikini_bottom_blowout_hd_study_v1" };
    public static readonly string[] TrackNames =
        { "REPTAR RACEWAY", "DAM PRIX", "RANCID RACEWAY", "BIKINI BOTTOM BLOWOUT" };
    // Keep the established points for the first six places; the two new slots
    // still participate in the standings and tie breakers.
    private static readonly int[] Awards = { 10, 7, 5, 3, 1, 0, 0, 0 };

    private static int ValidLaps(int count) => count == 5 || count == 7 ? count : 3;
    public static int CupLaps => ValidLaps(PlayerPrefs.GetInt(Prefix + "laps", 3));
    public static int MenuLaps
    {
        get => ValidLaps(PlayerPrefs.GetInt(Prefix + "menu_laps", 3));
        set
        {
            PlayerPrefs.SetInt(Prefix + "menu_laps", ValidLaps(value));
            PlayerPrefs.Save();
        }
    }

    public static bool Active => PlayerPrefs.GetInt(Prefix + "active", 0) == 1;
    public static int RaceIndex => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "race", 0), 0, Scenes.Length - 1);
    public static int Difficulty => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "difficulty", 0), 0, 2);
    // Menu selection is separate from an active Cup's saved difficulty so the
    // player can choose a new Race For Fun or Cup without changing Cup progress.
    public static int MenuDifficulty => Mathf.Clamp(PlayerPrefs.GetInt(
        Prefix + "menu_difficulty", Difficulty), 0, 2);
    public static bool ResultRecorded => PlayerPrefs.GetInt(Prefix + "recorded", -1) == RaceIndex;
    public static bool CupFinished => Active && RaceIndex == Scenes.Length - 1 && ResultRecorded;
    public static bool Qualified => PlayerPrefs.GetInt(Prefix + "qualified", 0) == 1;
    public static bool EverQualified => PlayerPrefs.GetInt(Prefix + "ever_qualified", 0) == 1;
    public static int UnlockedTrackCount => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "unlocked_tracks", 2), 2, Scenes.Length);
    public static string DifficultyName => Difficulty == 0 ? "EASY" : Difficulty == 1 ? "MEDIUM" : "HARD";

    public static int Points(int slot) => PlayerPrefs.GetInt(Prefix + "points." + slot, 0);
    public static int LastPlace(int slot) => PlayerPrefs.GetInt(Prefix + "place." + slot, 0);
    public static int LastAward(int slot) => PlayerPrefs.GetInt(Prefix + "award." + slot, 0);

    public static void SetMenuDifficulty(int difficulty)
    {
        PlayerPrefs.SetInt(Prefix + "menu_difficulty", Mathf.Clamp(difficulty, 0, 2));
        PlayerPrefs.Save();
    }

    public static void StartNew(int difficulty)
    {
        SetMenuDifficulty(difficulty);
        PlayerPrefs.SetInt(Prefix + "laps", MenuLaps);
        PlayerPrefs.SetInt(Prefix + "active", 1);
        PlayerPrefs.SetInt(Prefix + "race", 0);
        PlayerPrefs.SetInt(Prefix + "recorded", -1);
        PlayerPrefs.SetInt(Prefix + "difficulty", Mathf.Clamp(difficulty, 0, 2));
        PlayerPrefs.SetInt(Prefix + "qualified", 0);
        for (int slot = 0; slot < RacerSlots; slot++)
        {
            PlayerPrefs.SetInt(Prefix + "points." + slot, 0);
            PlayerPrefs.SetInt(Prefix + "place." + slot, 0);
            PlayerPrefs.SetInt(Prefix + "award." + slot, 0);
            PlayerPrefs.SetInt(Prefix + "wins." + slot, 0);
        }
        PlayerPrefs.Save();
    }

    public static void Record(RaceDirector director)
    {
        if (!Active || ResultRecorded || director == null || director.Racers == null) return;
        int[] order = new int[director.Racers.Length];
        for (int slot = 0; slot < order.Length; slot++) order[slot] = slot;
        System.Array.Sort(order, (a, b) => director.GetPlace(director.Racers[a])
            .CompareTo(director.GetPlace(director.Racers[b])));
        for (int place = 0; place < order.Length; place++)
        {
            int slot = order[place];
            int award = place < Awards.Length ? Awards[place] : 0;
            PlayerPrefs.SetInt(Prefix + "points." + slot, Points(slot) + award);
            PlayerPrefs.SetInt(Prefix + "place." + slot, place + 1);
            PlayerPrefs.SetInt(Prefix + "award." + slot, award);
            if (place == 0)
                PlayerPrefs.SetInt(Prefix + "wins." + slot,
                    PlayerPrefs.GetInt(Prefix + "wins." + slot, 0) + 1);
        }
        PlayerPrefs.SetInt(Prefix + "recorded", RaceIndex);
        PlayerPrefs.SetInt(Prefix + "unlocked_tracks",
            Mathf.Max(UnlockedTrackCount, Mathf.Min(Scenes.Length, RaceIndex + 2)));
        if (RaceIndex == Scenes.Length - 1)
        {
            int playerRank = OverallRank(0);
            int qualifyingRank = Difficulty == 0 ? 3 : Difficulty == 1 ? 2 : 1;
            bool qualified = playerRank <= qualifyingRank;
            PlayerPrefs.SetInt(Prefix + "qualified", qualified ? 1 : 0);
            if (qualified) PlayerPrefs.SetInt(Prefix + "ever_qualified", 1);
        }
        PlayerPrefs.Save();
    }

    public static int OverallRank(int slot)
    {
        int rank = 1;
        for (int other = 0; other < RacerSlots; other++)
        {
            if (other == slot) continue;
            if (Points(other) > Points(slot) ||
                (Points(other) == Points(slot) && Wins(other) > Wins(slot)) ||
                (Points(other) == Points(slot) && Wins(other) == Wins(slot) &&
                 LastPlace(other) > 0 &&
                 (LastPlace(slot) == 0 || LastPlace(other) < LastPlace(slot))) ||
                (Points(other) == Points(slot) && Wins(other) == Wins(slot) &&
                 LastPlace(other) == LastPlace(slot) && other < slot)) rank++;
        }
        return rank;
    }

    private static int Wins(int slot) => PlayerPrefs.GetInt(Prefix + "wins." + slot, 0);

    public static void Advance()
    {
        if (!Active || !ResultRecorded || CupFinished) return;
        PlayerPrefs.SetInt(Prefix + "race", RaceIndex + 1);
        PlayerPrefs.Save();
    }

    public static void Exit()
    {
        PlayerPrefs.SetInt(Prefix + "active", 0);
        PlayerPrefs.Save();
    }
}
