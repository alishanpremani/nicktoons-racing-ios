using UnityEngine;

/// <summary>Small launch menu for the private playable slice.</summary>
public sealed class RaceModeMenu : MonoBehaviour
{
    public RaceDirector Director;

    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle detailStyle;

    private void OnGUI()
    {
        if (Director == null || Director.State != RaceState.Menu) return;
        InitializeStyles();
        GUI.depth = -110;
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        float unit = Mathf.Max(20f, Screen.height * 0.05f);
        titleStyle.fontSize = Mathf.RoundToInt(unit * 1.3f);
        buttonStyle.fontSize = Mathf.RoundToInt(unit * 0.8f);
        detailStyle.fontSize = Mathf.RoundToInt(unit * 0.48f);

        float panelWidth = safe.width * 0.54f;
        float x = safe.center.x - panelWidth * 0.5f;
        Rect panel = new Rect(x, top + safe.height * 0.12f,
            panelWidth, safe.height * 0.76f);
        GUI.Box(panel, GUIContent.none);
        GUI.Label(new Rect(x + 12f, panel.y + unit * 0.2f,
            panelWidth - 24f, unit * 1.4f), "NICKTOONS RACING", titleStyle);
        GUI.Label(new Rect(x + 12f, panel.y + unit * 1.32f,
            panelWidth - 24f, unit * 0.8f), "PRIVATE PLAYABLE PROTOTYPE", detailStyle);

        float buttonWidth = panelWidth * 0.72f;
        float bx = safe.center.x - buttonWidth * 0.5f;
        if (GUI.Button(new Rect(bx, panel.y + unit * 2.35f,
            buttonWidth, unit * 1.25f), "RACE FOR FUN", buttonStyle))
            Director.BeginRace(RaceMode.RaceForFun);
        if (GUI.Button(new Rect(bx, panel.y + unit * 3.95f,
            buttonWidth, unit * 1.25f), "TIME TRIAL", buttonStyle))
            Director.BeginRace(RaceMode.TimeTrial);

        float bestRace = PlayerPrefs.GetFloat(
            "nicktoons_private.best_race." + Director.TrackId, 0f);
        float bestLap = PlayerPrefs.GetFloat(
            "nicktoons_private.best_time_trial_lap." + Director.TrackId, 0f);
        string records = "RACE BEST: " + (bestRace > 0f ? bestRace.ToString("0.0") + "s" : "—") +
            "     TIME TRIAL LAP: " + (bestLap > 0f ? bestLap.ToString("0.0") + "s" : "—");
        GUI.Label(new Rect(x + 12f, panel.yMax - unit * 1.03f,
            panelWidth - 24f, unit * 0.8f), records, detailStyle);
    }

    private void InitializeStyles()
    {
        if (titleStyle != null) return;
        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = Color.white;
        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        buttonStyle.normal.textColor = Color.white;
        detailStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        detailStyle.normal.textColor = Color.white;
    }
}
