using UnityEngine;

public sealed class RaceHud : MonoBehaviour
{
    public RaceDirector Director;
    public RacerProgress Player;
    public KartMotor Motor;
    public MobileKartInput Input;
    public BoostReserve Boost;
    public ItemHolder Item;

    private GUIStyle labelStyle;
    private GUIStyle centerStyle;

    private void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Application.targetFrameRate = 60;
    }

    private void OnGUI()
    {
        if (Director == null || Player == null) return;
        InitializeStyles();
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        float unit = Mathf.Max(16f, Screen.height * 0.045f);
        labelStyle.fontSize = Mathf.RoundToInt(unit);
        centerStyle.fontSize = Mathf.RoundToInt(unit * 1.65f);

        int currentLap = Mathf.Min(Player.LapsCompleted + 1, Director.TotalLaps);
        int speed = Motor == null ? 0 : Mathf.RoundToInt(Motor.SpeedMetersPerSecond * 3.6f);
        int place = Director.GetPlace(Player);
        string left = "LAP " + currentLap + "/" + Director.TotalLaps + "    PLACE " + place + "/6";
        string right = speed + " km/h    BOOST " + (Boost == null ? "0" : Boost.Current.ToString("0.0")) + "/10";
        GUI.Box(new Rect(safe.xMin + 10f, top + 8f, safe.width * 0.52f, unit * 1.6f), left, labelStyle);
        GUI.Box(new Rect(safe.xMin + safe.width * 0.54f, top + 8f,
            safe.width * 0.44f - 10f, unit * 1.6f), right, labelStyle);

        string itemText = Item != null && Item.HasItem ? "ITEM: COCONUT" : "ITEM: EMPTY";
        GUI.Box(new Rect(safe.xMin + 10f, top + unit * 1.9f,
            safe.width * 0.27f, unit * 1.4f), itemText, labelStyle);
        if (Input != null)
        {
            string inputText = "INPUT " + Input.TouchCount + " TOUCH  GO " +
                Input.ThrottleInput.ToString("0") + "  STEER " +
                Input.SteerInput.ToString("0") + "  DRIVE " +
                (Input.RaceAllowsDrive ? "ON" : "OFF");
            GUI.Box(new Rect(safe.xMin + safe.width * 0.29f, top + unit * 1.9f,
                safe.width * 0.65f, unit * 1.4f), inputText, labelStyle);
        }

        if (Director.State == RaceState.Countdown)
        {
            string count = Mathf.CeilToInt(Director.CountdownRemaining).ToString();
            GUI.Box(new Rect(safe.xMin + safe.width * 0.38f, top + safe.height * 0.28f,
                safe.width * 0.24f, unit * 2.4f), count, centerStyle);
        }
        else if (Director.State == RaceState.Results)
        {
            string best = Director.BestRaceSeconds > 0f
                ? "  •  BEST " + Director.BestRaceSeconds.ToString("0.0") + "s" : "";
            GUI.Box(new Rect(safe.xMin + safe.width * 0.2f, top + safe.height * 0.25f,
                safe.width * 0.6f, unit * 3f),
                "FINISHED  •  PLACE " + place + "  •  " + Director.ElapsedRaceSeconds.ToString("0.0") + "s" + best,
                centerStyle);
        }
    }

    private void InitializeStyles()
    {
        if (labelStyle != null) return;
        labelStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold,
            wordWrap = false
        };
        labelStyle.normal.textColor = Color.white;
        centerStyle = new GUIStyle(labelStyle);
    }
}
