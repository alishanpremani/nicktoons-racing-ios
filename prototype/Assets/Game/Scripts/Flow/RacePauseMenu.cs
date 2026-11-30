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

        Rect panel = new Rect(safe.xMin + safe.width * 0.28f,
            top + safe.height * 0.18f, safe.width * 0.44f, safe.height * 0.60f);
        GUI.Box(panel, GUIContent.none, panelStyle);
        GUI.Label(new Rect(panel.x + unit * 0.2f, panel.y + unit * 0.2f,
            panel.width - unit * 0.4f, unit * 1.35f), "PAUSED", titleStyle);

        float buttonWidth = panel.width * 0.6f;
        float buttonX = panel.center.x - buttonWidth * 0.5f;
        float buttonHeight = unit * 1.1f;
        if (GUI.Button(new Rect(buttonX, panel.y + unit * 1.75f,
            buttonWidth, buttonHeight), "RESUME", buttonStyle)) Resume();
        if (GUI.Button(new Rect(buttonX, panel.y + unit * 3.1f,
            buttonWidth, buttonHeight), "RESTART RACE", buttonStyle)) Restart();
        if (GUI.Button(new Rect(buttonX, panel.y + unit * 4.45f,
            buttonWidth, buttonHeight), "HOME", buttonStyle)) Home();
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
