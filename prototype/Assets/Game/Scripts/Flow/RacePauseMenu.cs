using UnityEngine;

/// <summary>Small pause overlay for the playable race. Uses unscaled UI time.</summary>
public sealed class RacePauseMenu : MonoBehaviour
{
    public RaceDirector Director;

    private GUIStyle buttonStyle;
    private GUIStyle titleStyle;
    private GUIStyle panelStyle;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (Director == null) Director = FindFirstObjectByType<RaceDirector>();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (IsPaused) Resume();
        else Pause();
    }

    private void OnApplicationPause(bool pausedBySystem)
    {
        if (pausedBySystem) Pause();
    }

    private void OnDisable()
    {
        // Scene reload must never leave the next race with physics frozen.
        Time.timeScale = 1f;
    }

    public void Pause()
    {
        if (IsPaused || Director == null || Director.State == RaceState.Results ||
            Director.State == RaceState.Menu) return;
        IsPaused = true;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        Resume();
        Director.RestartCurrentRace();
    }

    public void Home()
    {
        Resume();
        Director.ReturnToMenu();
    }

    private void OnGUI()
    {
        if (Director == null || Director.State == RaceState.Results ||
            Director.State == RaceState.Menu) return;
        InitializeStyles();
        GUI.depth = -100;

        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        float unit = Mathf.Max(18f, Screen.height * 0.05f);
        buttonStyle.fontSize = Mathf.RoundToInt(unit * 0.78f);
        titleStyle.fontSize = Mathf.RoundToInt(unit * 1.28f);

        if (!IsPaused)
        {
            Rect pauseButton = new Rect(safe.xMin + safe.width * 0.82f,
                top + safe.height * 0.18f, safe.width * 0.15f, unit * 1.1f);
            if (GUI.Button(pauseButton, "PAUSE", buttonStyle)) Pause();
            return;
        }

        float padding = unit * .36f;
        float buttonWidth = Mathf.Min(safe.width * .6f, unit * 8.2f);
        float buttonHeight = unit * 1.85f;
        float gap = unit * .22f;
        float title = unit * 1.6f;
        float height = padding * 2 + title + 3 * (buttonHeight + gap);
        float x = safe.center.x - buttonWidth * .5f;
        float y = top + (safe.height - height) * .5f;
        GUI.Box(new Rect(x - padding, y, buttonWidth + padding * 2, height), GUIContent.none, panelStyle);
        GUI.Label(new Rect(x, y + padding, buttonWidth, title), "PAUSED", titleStyle);
        Rect Row(int index) => new Rect(x, y + padding + title + gap + index * (buttonHeight + gap),
            buttonWidth, buttonHeight);
        if (GUI.Button(Row(0), "RESUME", buttonStyle)) Resume();
        if (GUI.Button(Row(1), "RESTART RACE", buttonStyle)) Restart();
        if (GUI.Button(Row(2), "HOME", buttonStyle)) Home();
    }

    private void InitializeStyles()
    {
        if (buttonStyle != null) return;
        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        buttonStyle.normal.textColor = Color.white;
        PressedButtonTheme.Apply(buttonStyle);
        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = Color.white;
        panelStyle = new GUIStyle(GUI.skin.box);
    }
}
