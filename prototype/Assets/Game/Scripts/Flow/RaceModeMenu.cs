using UnityEngine;

/// <summary>Small launch menu for the private playable slice.</summary>
public sealed class RaceModeMenu : MonoBehaviour
{
    public RaceDirector Director;
    public RacerSelection Selector;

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
            panelWidth - 24f, unit * 0.8f), "REPTAR RACEWAY", detailStyle);

        float buttonWidth = panelWidth * 0.72f;
        float bx = safe.center.x - buttonWidth * 0.5f;
        if (GUI.Button(new Rect(bx, panel.y + unit * 2.35f,
            buttonWidth, unit * 1.25f), "RACE FOR FUN", buttonStyle))
            Director.BeginRace(RaceMode.RaceForFun);
        if (GUI.Button(new Rect(bx, panel.y + unit * 3.95f,
            buttonWidth, unit * 1.25f), "TIME TRIAL", buttonStyle))
            Director.BeginRace(RaceMode.TimeTrial);

        if (Selector != null)
        {
            GUI.Label(new Rect(bx, panel.y + unit * 5.55f,
                buttonWidth, unit * 0.68f), "CHOOSE RACER", detailStyle);
            float arrowWidth = buttonWidth * 0.16f;
            float rowY = panel.y + unit * 6.35f;
            if (GUI.Button(new Rect(bx, rowY, arrowWidth, unit * 1.05f),
                "◀", buttonStyle)) Selector.Cycle(-1);
            GUI.Box(new Rect(bx + arrowWidth + 5f, rowY,
                buttonWidth - arrowWidth * 2f - 10f, unit * 1.05f),
                Selector.SelectedName, buttonStyle);
            if (GUI.Button(new Rect(bx + buttonWidth - arrowWidth, rowY,
                arrowWidth, unit * 1.05f), "▶", buttonStyle)) Selector.Cycle(1);
            GUI.Label(new Rect(bx, rowY + unit * 1.18f,
                buttonWidth, unit * 0.55f), "PROTOTYPE RACER ART", detailStyle);
            if (Selector.PreviewTexture != null)
            {
                float previewSize = Mathf.Min(unit * 4.1f, safe.height * 0.24f);
                Rect preview = new Rect(safe.center.x - previewSize * 0.5f,
                    rowY + unit * 1.8f, previewSize, previewSize);
                GUI.Box(preview, GUIContent.none);
                GUI.DrawTexture(new Rect(preview.x + 4f, preview.y + 4f,
                    preview.width - 8f, preview.height - 8f), Selector.PreviewTexture,
                    ScaleMode.ScaleToFit);
            }
        }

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
