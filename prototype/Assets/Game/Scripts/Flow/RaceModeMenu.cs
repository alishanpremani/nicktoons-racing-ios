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
    private GUIStyle trackStyle;
    private int cupDifficulty;

    private void Start()
    {
        cupDifficulty = CupProgression.MenuDifficulty;
    }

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
        trackStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(43f * scale, 24f, 64f));

        Rect panel = new Rect(safe.x + safe.width * 0.08f,
            top + safe.height * 0.07f, safe.width * 0.84f, safe.height * 0.86f);
        Color previousColor = GUI.color;
        GUI.color = new Color(0.035f, 0.085f, 0.15f, 0.82f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = previousColor;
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
        Rect modeBackdrop = new Rect(rightX - 12f * scale,
            bodyY - 10f * scale, rightWidth + 24f * scale,
            bodyHeight * 0.98f);
        GUI.color = new Color(0.045f, 0.12f, 0.20f, 0.88f);
        GUI.DrawTexture(modeBackdrop, Texture2D.whiteTexture);
        GUI.color = previousColor;

        if (Selector != null)
        {
            GUI.Label(new Rect(leftX, bodyY, leftWidth, bodyHeight * 0.075f),
                "CHOOSE RACER", detailStyle);

            float previewSize = Mathf.Min(leftWidth * 0.81f, bodyHeight * 0.70f);
            Rect preview = new Rect(leftX + (leftWidth - previewSize) * 0.5f,
                bodyY + bodyHeight * 0.08f, previewSize, previewSize);
            GUI.Box(preview, GUIContent.none);
            Rect previewImage = new Rect(preview.x + 4f, preview.y + 4f,
                preview.width - 8f, preview.height - 8f);
            Selector.SetPreviewInteractionRect(previewImage);
            if (Selector.PreviewTexture != null)
                GUI.DrawTexture(previewImage, Selector.PreviewTexture,
                    ScaleMode.ScaleToFit);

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

        string scene = SceneManager.GetActiveScene().name;
        int trackIndex = System.Array.IndexOf(CupProgression.Scenes, scene);
        if (trackIndex < 0) trackIndex = 0;
        float trackY = bodyY + bodyHeight * 0.015f;
        float trackArrowWidth = rightWidth * 0.14f;
        if (GUI.Button(new Rect(rightX, trackY, trackArrowWidth,
            bodyHeight * 0.12f), "◀", buttonStyle))
        {
            LoadTrackPreview((trackIndex + CupProgression.Scenes.Length - 1) %
                CupProgression.Scenes.Length);
            return;
        }
        float trackNameWidth = rightWidth - trackArrowWidth * 2f;
        while (trackStyle.fontSize > 15 &&
            trackStyle.CalcSize(new GUIContent(CupProgression.TrackNames[trackIndex])).x > trackNameWidth)
            trackStyle.fontSize--;
        GUI.Label(new Rect(rightX + trackArrowWidth, trackY,
            trackNameWidth, bodyHeight * 0.12f),
            CupProgression.TrackNames[trackIndex], trackStyle);
        if (GUI.Button(new Rect(rightX + rightWidth - trackArrowWidth,
            trackY, trackArrowWidth, bodyHeight * 0.12f), "▶", buttonStyle))
        {
            LoadTrackPreview((trackIndex + 1) % CupProgression.Scenes.Length);
            return;
        }
        GUI.Label(new Rect(rightX, bodyY + bodyHeight * 0.155f,
            rightWidth, bodyHeight * 0.055f),
            "TRACK " + (trackIndex + 1) + " / 4  •  SELECT A MODE", detailStyle);
        if (GUI.Button(new Rect(rightX, bodyY + bodyHeight * 0.235f,
            rightWidth, bodyHeight * 0.115f), "RACE FOR FUN", buttonStyle))
            Director.BeginRace(RaceMode.RaceForFun);
        if (GUI.Button(new Rect(rightX, bodyY + bodyHeight * 0.375f,
            rightWidth, bodyHeight * 0.115f), "TIME TRIAL", buttonStyle))
            Director.BeginRace(RaceMode.TimeTrial);
        bool cupInProgress = CupProgression.Active && !CupProgression.CupFinished;
        GUI.Label(new Rect(rightX, bodyY + bodyHeight * 0.535f,
            rightWidth, bodyHeight * 0.055f),
            "RACE/CUP DIFFICULTY", detailStyle);
        if (GUI.Button(new Rect(rightX, bodyY + bodyHeight * 0.61f,
            rightWidth * 0.26f, bodyHeight * 0.105f), "◀", buttonStyle))
            ChangeDifficulty(-1);
        GUI.Label(new Rect(rightX + rightWidth * 0.26f,
            bodyY + bodyHeight * 0.61f,
            rightWidth * 0.48f, bodyHeight * 0.105f),
            DifficultySpeedLabel(cupDifficulty), detailStyle);
        if (GUI.Button(new Rect(rightX + rightWidth * 0.74f,
            bodyY + bodyHeight * 0.61f,
            rightWidth * 0.26f, bodyHeight * 0.105f), "▶", buttonStyle))
            ChangeDifficulty(1);
        Rect cupButton = new Rect(rightX, bodyY + bodyHeight * 0.755f,
            rightWidth, bodyHeight * 0.115f);
        buttonStyle.fontSize = Mathf.RoundToInt(Mathf.Clamp(33f * scale, 20f, 48f));
        if (cupInProgress)
        {
            // Changing the selection prepares a new Cup without silently
            // replacing the current Cup's saved difficulty and points.
            Rect resume = new Rect(cupButton.x, cupButton.y,
                cupButton.width * 0.49f, cupButton.height);
            Rect startNew = new Rect(cupButton.x + cupButton.width * 0.51f,
                cupButton.y, cupButton.width * 0.49f, cupButton.height);
            if (GUI.Button(resume, "RESUME CUP", buttonStyle))
            {
                if (CupProgression.ResultRecorded) CupProgression.Advance();
                RaceDirector.LaunchRace(CupProgression.Scenes[CupProgression.RaceIndex],
                    RaceMode.Cup);
                return;
            }
            if (GUI.Button(startNew, "NEW CUP", buttonStyle))
            {
                CupProgression.StartNew(cupDifficulty);
                RaceDirector.LaunchRace(CupProgression.Scenes[0], RaceMode.Cup);
                return;
            }
        }
        else if (GUI.Button(cupButton, "START CUP 1", buttonStyle))
        {
            CupProgression.StartNew(cupDifficulty);
            RaceDirector.LaunchRace(CupProgression.Scenes[0], RaceMode.Cup);
            return;
        }
        GUI.Label(new Rect(rightX, bodyY + bodyHeight * 0.895f,
            rightWidth, bodyHeight * 0.06f),
            cupInProgress ? "CURRENT CUP: " + CupProgression.DifficultyName :
                CupProgression.EverQualified ? "CUP 1 QUALIFIED" :
                "CUP 1: " + CupProgression.UnlockedTrackCount + "/4 TRACKS UNLOCKED", detailStyle);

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

    private static string DifficultySpeedLabel(int difficulty)
    {
        return difficulty == 0 ? "EASY  +5 MPH" :
            difficulty == 2 ? "HARD  -5 MPH" : "MEDIUM  EVEN";
    }

    private static void LoadTrackPreview(int index)
    {
        RaceAudio.PreserveMenuPlaybackForPreview();
        SceneManager.LoadScene(CupProgression.Scenes[index]);
    }

    private void ChangeDifficulty(int direction)
    {
        cupDifficulty = (cupDifficulty + direction + 3) % 3;
        CupProgression.SetMenuDifficulty(cupDifficulty);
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
        PressedButtonTheme.Apply(buttonStyle);
        detailStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        detailStyle.normal.textColor = Color.white;
        racerStyle = new GUIStyle(detailStyle);
        trackStyle = new GUIStyle(detailStyle);
    }
}
