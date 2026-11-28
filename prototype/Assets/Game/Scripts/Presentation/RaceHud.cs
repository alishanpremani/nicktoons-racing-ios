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
    private int observedCompletedLaps;
    private float lapNoticeUntil;
    private float goNoticeUntil;
    private float hitNoticeUntil;
    private string hitNoticeText;
    private int observedSuccessfulHits;
    private int observedBlockedHits;
    private RaceState previousState = RaceState.Menu;

    private void Update()
    {
        if (Director == null || Player == null) return;
        if (Director.State == RaceState.Racing && previousState == RaceState.Countdown)
            goNoticeUntil = Time.time + 0.8f;
        previousState = Director.State;
        if (Player.LapsCompleted > observedCompletedLaps)
        {
            observedCompletedLaps = Player.LapsCompleted;
            lapNoticeUntil = Time.time + 2.2f;
        }
        if (Item != null)
        {
            if (Item.SuccessfulCoconutHits > observedSuccessfulHits)
            {
                observedSuccessfulHits = Item.SuccessfulCoconutHits;
                hitNoticeText = "HIT!";
                hitNoticeUntil = Time.time + 1.2f;
            }
            if (Item.BlockedCoconutHits > observedBlockedHits)
            {
                observedBlockedHits = Item.BlockedCoconutHits;
                hitNoticeText = "BLOCKED";
                hitNoticeUntil = Time.time + 1.2f;
            }
        }
    }

    private void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Application.targetFrameRate = 60;
        QualitySettings.antiAliasing = 4;
    }

    private void OnGUI()
    {
        if (Director == null || Player == null || Director.State == RaceState.Menu) return;
        InitializeStyles();
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        float unit = Mathf.Max(16f, Screen.height * 0.045f);
        labelStyle.fontSize = Mathf.RoundToInt(unit);
        centerStyle.fontSize = Mathf.RoundToInt(unit * 1.65f);

        int currentLap = Mathf.Min(Player.LapsCompleted + 1, Director.TotalLaps);
        int speed = Motor == null ? 0 : Mathf.RoundToInt(Motor.SpeedMetersPerSecond * 3.6f);
        int place = Director.GetPlace(Player);
        string left = "LAP " + currentLap + "/" + Director.TotalLaps;
        if (Director.Mode == RaceMode.TimeTrial)
            left += "    TIME " + Director.ElapsedRaceSeconds.ToString("0.0") + "s";
        else
            left += "    PLACE " + place + "/" + Director.ActiveRacerCount;
        string right = speed + " km/h    BOOST " + (Boost == null ? "0" : Boost.Current.ToString("0.0")) + "/10";
        GUI.Box(new Rect(safe.xMin + 10f, top + 8f, safe.width * 0.52f, unit * 1.6f), left, labelStyle);
        GUI.Box(new Rect(safe.xMin + safe.width * 0.54f, top + 8f,
            safe.width * 0.44f - 10f, unit * 1.6f), right, labelStyle);

        string itemText = Director.Mode == RaceMode.TimeTrial
            ? "BEST LAP: " + (Director.BestLapSeconds > 0f
                ? Director.BestLapSeconds.ToString("0.0") + "s" : "—")
            : "ITEM: EMPTY";
        if (Item != null && Director.Mode != RaceMode.TimeTrial)
        {
            if (Item.HeldItem == HeldItemKind.Coconut) itemText = "ITEM: COCONUT";
            else if (Item.HeldItem == HeldItemKind.Shield) itemText = "ITEM: SHIELD";
            else if (Item.ShieldRemaining > 0f)
                itemText = "SHIELD " + Item.ShieldRemaining.ToString("0.0") + "s";
        }
        GUI.Box(new Rect(safe.xMin + 10f, top + unit * 1.9f,
            safe.width * 0.27f, unit * 1.4f), itemText, labelStyle);
        if (Director.State == RaceState.Racing)
        {
            labelStyle.fontSize = Mathf.RoundToInt(unit * 0.68f);
            GUI.Box(new Rect(safe.xMin + safe.width * 0.41f, top + unit * 3.5f,
                safe.width * 0.19f, unit * 1.1f),
                "LAP " + Player.CurrentLapSeconds.ToString("0.0") + "s", labelStyle);
            labelStyle.fontSize = Mathf.RoundToInt(unit);
        }
        if (Input != null && Director.State == RaceState.Racing)
        {
            string inputText = "TOUCH " + Input.TouchCount + "  AUTO " +
                Input.ThrottleInput.ToString("0") + "  BRAKE " +
                Input.BrakeInput.ToString("0") + "  STEER " +
                Input.SteerInput.ToString("0");
            GUI.Box(new Rect(safe.xMin + safe.width * 0.29f, top + unit * 1.9f,
                safe.width * 0.65f, unit * 1.4f), inputText, labelStyle);
        }

        if (Director.State == RaceState.Countdown)
        {
            string count = Mathf.CeilToInt(Director.CountdownRemaining).ToString();
            GUI.Box(new Rect(safe.xMin + safe.width * 0.38f, top + safe.height * 0.28f,
                safe.width * 0.24f, unit * 2.4f), count, centerStyle);
        }
        else if (Director.State == RaceState.Racing &&
                 (Time.time < lapNoticeUntil || Time.time < goNoticeUntil ||
                  Time.time < hitNoticeUntil))
        {
            string notice = Time.time < lapNoticeUntil
                ? (Player.Finished ? "FINISH" : "LAP " + observedCompletedLaps +
                  "  " + Player.LastLapSeconds.ToString("0.0") + "s")
                : Time.time < hitNoticeUntil ? hitNoticeText : "GO!";
            GUI.Box(new Rect(safe.xMin + safe.width * 0.36f,
                top + safe.height * 0.28f, safe.width * 0.28f, unit * 1.65f),
                notice, centerStyle);
        }
        else if (Director.State == RaceState.Results)
        {
            Rect panel = new Rect(safe.xMin + safe.width * 0.16f, top + safe.height * 0.19f,
                safe.width * 0.68f, unit * 5.4f);
            GUI.Box(panel, "", labelStyle);
            centerStyle.fontSize = Mathf.RoundToInt(unit * 1.35f);
            GUI.Label(new Rect(panel.x + 15f, panel.y + unit * 0.18f,
                panel.width - 30f, unit * 1.4f),
                Director.Mode == RaceMode.TimeTrial ? "TIME TRIAL FINISHED" : "RACE FINISHED", centerStyle);

            string result = Director.Mode == RaceMode.TimeTrial
                ? "TIME " + Director.ElapsedRaceSeconds.ToString("0.0") + "s"
                : "PLACE " + place + "/" + Director.ActiveRacerCount + "    TIME " +
                  Director.ElapsedRaceSeconds.ToString("0.0") + "s";
            if (Director.BestRaceSeconds > 0f)
                result += "    BEST " + Director.BestRaceSeconds.ToString("0.0") + "s";
            if (Director.Mode == RaceMode.TimeTrial && Director.BestLapSeconds > 0f)
                result += "    LAP " + Director.BestLapSeconds.ToString("0.0") + "s";
            labelStyle.fontSize = Mathf.RoundToInt(unit * 0.85f);
            GUI.Label(new Rect(panel.x + 15f, panel.y + unit * 1.65f,
                panel.width - 30f, unit * 1.25f), result, labelStyle);

            if (Player.LapTimes != null)
            {
                labelStyle.fontSize = Mathf.RoundToInt(unit * 0.65f);
                for (int i = 0; i < Player.LapsCompleted && i < Player.LapTimes.Length; i++)
                {
                    GUI.Label(new Rect(panel.x + 15f, panel.y + unit * (2.67f + i * 0.73f),
                        panel.width - 30f, unit * 0.72f),
                        "LAP " + (i + 1) + "    " + Player.LapTimes[i].ToString("0.0") + "s", labelStyle);
                }
            }

            Rect retry = new Rect(safe.xMin + safe.width * 0.2f,
                panel.yMax + unit * 0.32f, safe.width * 0.28f, unit * 1.35f);
            labelStyle.fontSize = Mathf.RoundToInt(unit * 0.85f);
            if (GUI.Button(retry, "RACE AGAIN", labelStyle))
                Director.RestartCurrentRace();
            Rect menu = new Rect(safe.xMin + safe.width * 0.52f,
                panel.yMax + unit * 0.32f, safe.width * 0.28f, unit * 1.35f);
            if (GUI.Button(menu, "MENU", labelStyle))
                Director.ReturnToMenu();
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
