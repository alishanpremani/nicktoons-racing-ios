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
    private float observedBoostPickupTime = -100f;
    private int boostPickupAmount;
    private float boostPickupNoticeUntil;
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
            if (Item.SuccessfulWeaponHits > observedSuccessfulHits)
            {
                observedSuccessfulHits = Item.SuccessfulWeaponHits;
                hitNoticeText = "HIT!";
                hitNoticeUntil = Time.time + 1.2f;
            }
            if (Item.BlockedWeaponHits > observedBlockedHits)
            {
                observedBlockedHits = Item.BlockedWeaponHits;
                hitNoticeText = "BLOCKED";
                hitNoticeUntil = Time.time + 1.2f;
            }
        }
        if (Boost != null)
        {
            if (Boost.LastPickupTime > observedBoostPickupTime)
            {
                boostPickupAmount = Mathf.RoundToInt(Boost.LastPickupAmount);
                boostPickupNoticeUntil = Time.time + 1f;
                observedBoostPickupTime = Boost.LastPickupTime;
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
        float hudUnit = Mathf.Max(18f, Screen.height * 0.027f);
        labelStyle.fontSize = Mathf.RoundToInt(hudUnit);
        centerStyle.fontSize = Mathf.RoundToInt(unit * 1.65f);

        int currentLap = Mathf.Min(Player.LapsCompleted + 1, Director.TotalLaps);
        int speed = Motor == null ? 0 : Mathf.RoundToInt(Motor.SpeedMetersPerSecond * 3.6f);
        int place = Director.GetPlace(Player);
        if (Director.State != RaceState.Results)
        {
            string left = "LAP " + currentLap + "/" + Director.TotalLaps;
            if (Director.Mode == RaceMode.TimeTrial)
                left += "  TIME " + Director.ElapsedRaceSeconds.ToString("0.0") + "s";
            else
                left += "  PLACE " + place + "/" + Director.ActiveRacerCount;
            GUI.Box(new Rect(safe.xMin + safe.width * 0.02f, top + 8f,
                safe.width * 0.34f, hudUnit * 1.5f), left, labelStyle);
            GUI.Box(new Rect(safe.xMin + safe.width * 0.39f, top + 8f,
                safe.width * 0.18f, hudUnit * 1.5f), speed + " km/h", labelStyle);

            float reserve = Boost == null ? 0f : Boost.Current;
            float capacity = Boost == null ? 10f : Mathf.Max(1f, Boost.Capacity);
            Rect boostPanel = new Rect(safe.xMin + safe.width * 0.67f,
                top + 8f, safe.width * 0.30f, hudUnit * 2.75f);
            string boostText = "BOOST " + reserve.ToString("0.0") + "/" + capacity.ToString("0");
            if (Time.time < boostPickupNoticeUntil)
                boostText += "  +" + boostPickupAmount;
            GUI.Box(boostPanel, boostText, labelStyle);
            DrawBoostSegments(boostPanel, reserve, capacity);

            string itemText = Director.Mode == RaceMode.TimeTrial
                ? "BEST LAP: " + (Director.BestLapSeconds > 0f
                    ? Director.BestLapSeconds.ToString("0.0") + "s" : "—")
                : "ITEM: EMPTY";
            if (Item != null && Director.Mode != RaceMode.TimeTrial)
            {
                if (Item.HeldItem == HeldItemKind.Coconut) itemText = "ITEM: COCONUT";
                else if (Item.HeldItem == HeldItemKind.Shield) itemText = "ITEM: SHIELD";
                else if (Item.HeldItem == HeldItemKind.Bubble) itemText = "ITEM: BUBBLE";
                else if (Item.HeldItem == HeldItemKind.Jellyfish) itemText = "ITEM: JELLYFISH";
                else if (Item.HeldItem == HeldItemKind.Powder) itemText = "ITEM: POWDER";
                else if (Item.ShieldRemaining > 0f)
                    itemText = "SHIELD " + Item.ShieldRemaining.ToString("0.0") + "s";
                else if (Item.SlowRemaining > 0f)
                    itemText = "POWDERED " + Item.SlowRemaining.ToString("0.0") + "s";
            }
            GUI.Box(new Rect(safe.xMin + safe.width * 0.02f,
                top + hudUnit * 1.82f, safe.width * 0.34f,
                hudUnit * 1.32f), itemText, labelStyle);
            if (Director.State == RaceState.Racing)
            {
                GUI.Box(new Rect(safe.xMin + safe.width * 0.39f,
                    top + hudUnit * 1.82f, safe.width * 0.18f,
                    hudUnit * 1.32f),
                    "LAP " + Player.CurrentLapSeconds.ToString("0.0") + "s", labelStyle);
            }
    #if UNITY_EDITOR
            if (Input != null && Director.State == RaceState.Racing)
            {
                string inputText = "TOUCH " + Input.TouchCount + "  AUTO " +
                    Input.ThrottleInput.ToString("0") + "  BRAKE " +
                    Input.BrakeInput.ToString("0") + "  STEER " +
                    Input.SteerInput.ToString("0");
                labelStyle.fontSize = Mathf.RoundToInt(hudUnit * 0.65f);
                GUI.Box(new Rect(safe.xMin + safe.width * 0.39f,
                    top + hudUnit * 3.18f, safe.width * 0.36f,
                    hudUnit * 0.86f), inputText, labelStyle);
            }
    #endif
        }
        labelStyle.fontSize = Mathf.RoundToInt(unit);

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

    private void DrawBoostSegments(Rect panel, float reserve, float capacity)
    {
        // The PS1 display uses blue segmented speed storage. These ten crisp
        // segments make the same one-token steps readable at iPhone resolution.
        const int segments = 10;
        float gap = Mathf.Max(2f, panel.width * 0.008f);
        float margin = Mathf.Max(9f, panel.width * 0.025f);
        float width = (panel.width - 2f * margin - gap * (segments - 1)) / segments;
        float height = Mathf.Max(6f, panel.height * 0.16f);
        float y = panel.yMax - height - margin;
        Color old = GUI.color;
        for (int i = 0; i < segments; i++)
        {
            float fill = Mathf.Clamp01(reserve - i * capacity / segments);
            GUI.color = fill > 0.01f
                ? new Color(0.13f, 0.77f, 1f, 0.92f)
                : new Color(0.08f, 0.2f, 0.34f, 0.88f);
            GUI.DrawTexture(new Rect(panel.x + margin + i * (width + gap),
                y, width, height), Texture2D.whiteTexture);
        }
        if (Time.time < boostPickupNoticeUntil && boostPickupAmount == 5)
        {
            GUI.color = new Color(1f, 0.22f, 0.18f, 0.9f);
            GUI.DrawTexture(new Rect(panel.xMax - margin - height,
                panel.y + margin * 0.5f, height, height), Texture2D.whiteTexture);
        }
        GUI.color = old;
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
