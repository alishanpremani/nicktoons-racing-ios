using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Landscape launch menu and live racer selection for the private slice.</summary>
public sealed class RaceModeMenu : MonoBehaviour
{
    public RaceDirector Director;
    public RacerSelection Selector;

    private GUIStyle titleStyle;
    private GUIStyle buttonStyle;
    private GUIStyle detailStyle;
    private GUIStyle racerStyle;

    private void OnGUI()
    {
        if (Director == null || Director.State != RaceState.Menu) return;
        InitializeStyles();
        GUI.depth = -110;
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        float scale = safe.height / 1000f;
        titleStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(48f * scale, 26f, 68f));
        buttonStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(38f * scale, 22f, 56f));
        detailStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(25f * scale, 16f, 36f));
        racerStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(43f * scale, 24f, 64f));

        Rect panel = new Rect(safe.x + safe.width * 0.08f,
            top + safe.height * 0.07f, safe.width * 0.84f, safe.height * 0.86f);
        GUI.Box(panel, GUIContent.none);

        Rect title = new Rect(panel.x + panel.width * 0.04f,
            panel.y + panel.height * 0.035f, panel.width * 0.92f,
            panel.height * 0.095f);
        GUI.Label(title, "NICKTOONS RACING", titleStyle);

        float leftX = panel.x + panel.width * 0.055f;
        float leftWidth = panel.width * 0.46f;
        float rightX = panel.x + panel.width * 0.55f;
        float rightWidth = panel.width * 0.395f;
        float bodyY = panel.y + panel.height * 0.15f;
        float bodyHeight = panel.height * 0.69f;

        if (Selector != null)
        {
            GUI.Label(new Rect(leftX, bodyY, leftWidth, bodyHeight * 0.075f),
                "CHOOSE RACER", detailStyle);

            float previewSize = Mathf.Min(leftWidth * 0.81f, bodyHeight * 0.70f);
            Rect preview = new Rect(leftX + (leftWidth - previewSize) * 0.5f,
                bodyY + bodyHeight * 0.08f, previewSize, previewSize);
            GUI.Box(preview, GUIContent.none);
            if (Selector.PreviewTexture != null)
                GUI.DrawTexture(new Rect(preview.x + 4f, preview.y + 4f,
                    preview.width - 8f, preview.height - 8f),
                    Selector.PreviewTexture, ScaleMode.ScaleToFit);

            float selectorY = preview.yMax + bodyHeight * 0.025f;
            float selectorHeight = bodyHeight * 0.13f;
            float arrowWidth = leftWidth * 0.17f;
            float nameWidth = leftWidth - arrowWidth * 2f;
            while (racerStyle.fontSize > 16 &&
                racerStyle.CalcSize(new GUIContent(Selector.SelectedName)).x > nameWidth)
                racerStyle.fontSize--;
            if (GUI.Button(new Rect(leftX, selectorY, arrowWidth, selectorHeight),
                "◀", buttonStyle)) Selector.Cycle(-1);
            GUI.Label(new Rect(leftX + arrowWidth, selectorY,
                nameWidth, selectorHeight),
                Selector.SelectedName, racerStyle);
            if (GUI.Button(new Rect(leftX + leftWidth - arrowWidth,
                selectorY, arrowWidth, selectorHeight),
                "▶", buttonStyle)) Selector.Cycle(1);
            GUI.Label(new Rect(leftX, selectorY + selectorHeight,
                leftWidth, bodyHeight * 0.08f),
                (Selector.SelectedId + 1) + " / " + RacerVisualIdentity.Names.Length,
                detailStyle);
        }

        bool onDamPrix = Director.TrackId.StartsWith("dam_prix");
        float trackY = bodyY + bodyHeight * 0.035f;
        float trackArrowWidth = rightWidth * 0.14f;
        if (GUI.Button(new Rect(rightX, trackY, trackArrowWidth,
            bodyHeight * 0.12f), "◀", buttonStyle))
        {
            SceneManager.LoadScene(onDamPrix ? "PlayableRace" : "DamPrix");
            return;
        }
        GUI.Label(new Rect(rightX + trackArrowWidth, trackY,
            rightWidth - trackArrowWidth * 2f, bodyHeight * 0.12f),
            onDamPrix ? "DAM PRIX" : "REPTAR RACEWAY", racerStyle);
        if (GUI.Button(new Rect(rightX + rightWidth - trackArrowWidth,
            trackY, trackArrowWidth, bodyHeight * 0.12f), "▶", buttonStyle))
        {
            SceneManager.LoadScene(onDamPrix ? "PlayableRace" : "DamPrix");
            return;
        }
        GUI.Label(new Rect(rightX, bodyY + bodyHeight * 0.17f,
            rightWidth, bodyHeight * 0.07f),
            onDamPrix ? "TRACK 2 / 2  •  SELECT A MODE" :
                        "TRACK 1 / 2  •  SELECT A MODE", detailStyle);
        if (GUI.Button(new Rect(rightX, bodyY + bodyHeight * 0.28f,
            rightWidth, bodyHeight * 0.18f), "RACE FOR FUN", buttonStyle))
            Director.BeginRace(RaceMode.RaceForFun);
        if (GUI.Button(new Rect(rightX, bodyY + bodyHeight * 0.52f,
            rightWidth, bodyHeight * 0.18f), "TIME TRIAL", buttonStyle))
            Director.BeginRace(RaceMode.TimeTrial);
        GUI.Label(new Rect(rightX, bodyY + bodyHeight * 0.76f,
            rightWidth, bodyHeight * 0.08f),
            "ALL RACERS SHARE THE SAME HANDLING", detailStyle);

        float bestRace = PlayerPrefs.GetFloat(
            "nicktoons_private.best_race." + Director.TrackId, 0f);
        float bestLap = PlayerPrefs.GetFloat(
            "nicktoons_private.best_time_trial_lap." + Director.TrackId, 0f);
        string records = "RACE BEST: " + (bestRace > 0f ? bestRace.ToString("0.0") + "s" : "—") +
            "     TIME TRIAL LAP: " + (bestLap > 0f ? bestLap.ToString("0.0") + "s" : "—");
        GUI.Label(new Rect(panel.x + panel.width * 0.04f,
            panel.yMax - panel.height * 0.11f,
            panel.width * 0.92f, panel.height * 0.07f), records, detailStyle);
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
        racerStyle = new GUIStyle(detailStyle);
    }
}
