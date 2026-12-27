using UnityEngine;

/// <summary>Presentation only. Changing motion must never change driving or effect timers.</summary>
public static class MotionSettings
{
    private const string Key = "Display.ReduceMotion";
    private static bool? reduced;

    public static bool Reduced
    {
        get => reduced ??= PlayerPrefs.GetInt(Key, 0) != 0;
        set
        {
            if (value == Reduced) return;
            reduced = value;
            PlayerPrefs.SetInt(Key, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
