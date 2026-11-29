using UnityEngine;

/// <summary>Scene-side visual identity; kart movement and item rules stay shared.</summary>
public sealed class RacerVisualIdentity : MonoBehaviour
{
    public int RacerId;
    public Transform VisualRoot;

    public static readonly string[] Names =
    {
        "SPONGEBOB", "PATRICK", "TOMMY", "ANGELICA", "DARWIN", "CATDOG",
        "ARNOLD", "HELGA", "ELIZA", "DAGGETT & NORBERT", "ICKIS",
        "STIMPY", "MYSTERY RIDER"
    };

    public string DisplayName => Names[Mathf.Clamp(RacerId, 0, Names.Length - 1)];
}
