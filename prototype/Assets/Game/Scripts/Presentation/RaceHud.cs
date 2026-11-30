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
    private GUIStyle buttonStyle;
    private int observedCompletedLaps;
    private float lapNoticeUntil;
    private float goNoticeUntil;
    private float hitNoticeUntil;
    private string hitNoticeText;
    private int observedSuccessfulHits;
    private int observedBlockedHits;
    private float observedItemResultTime = float.NegativeInfinity;
    private float observedBoostPickupTime = -100f;
    private int boostPickupAmount;
    private float boostPickupNoticeUntil;
    private RaceState previousState = RaceState.Menu;
    private float resultsEnteredAt = -100f;
    private float previousBestRace;
    private WrongWayDetector wrongWay;
    private readonly RaceMinimap minimap = new RaceMinimap();

    private void OnDestroy()
    {
        minimap.Dispose();
    }

    private void Update()
    {
        if (Director == null || Player == null) return;
        if (Director.State == RaceState.Countdown && previousState == RaceState.Menu)
            previousBestRace = Director.BestRaceSeconds;
        if (Director.State == RaceState.Results && previousState != RaceState.Results)
            resultsEnteredAt = Time.unscaledTime;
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
            if (Item.LastItemResultTime > observedItemResultTime)
            {
                observedItemResultTime = Item.LastItemResultTime;
                hitNoticeText = Item.LastItemResult;
                hitNoticeUntil = Time.time + 1.7f;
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
        RaceAudio audio = gameObject.AddComponent<RaceAudio>();
        audio.Director = Director;
        audio.Player = Player;
        audio.Motor = Motor;
        audio.Boost = Boost;
        audio.Item = Item;
        wrongWay = gameObject.AddComponent<WrongWayDetector>();
        wrongWay.Director = Director;
        wrongWay.Player = Player;
    }

    private void OnGUI()
    {
        if (Director == null || Player == null || Director.State == RaceState.Menu) return;
        InitializeStyles();
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        if (Director.State == RaceState.Racing && Item != null &&
            Item.FlashRemaining > 0f)
        {
            // Reduced flash: briefly dim the road and keep controls visible.
            Color beforeFlash = GUI.color;
            GUI.color = new Color(0.12f, 0.14f, 0.28f,
                Mathf.Min(0.34f, Item.FlashRemaining * 0.3f));
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height),
                Texture2D.whiteTexture);
            GUI.color = beforeFlash;
        }
        float unit = Mathf.Max(16f, Screen.height * 0.045f);
        float hudUnit = Mathf.Max(18f, Screen.height * 0.027f);
        labelStyle.fontSize = Mathf.RoundToInt(hudUnit);
        centerStyle.fontSize = Mathf.RoundToInt(unit * 1.65f);

        if (Director.State == RaceState.Countdown || Director.State == RaceState.Racing)
            minimap.Draw(Director, safe, top);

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
                if (Item.HasItem)
                    itemText = "ITEM: " + Item.HeldItem.ToString().ToUpperInvariant();
                else if (Item.ShieldRemaining > 0f)
                    itemText = "SHIELD " + Item.ShieldRemaining.ToString("0.0") + "s";
                else if (Item.SlowRemaining > 0f)
                    itemText = "POWDERED " + Item.SlowRemaining.ToString("0.0") + "s";
            }
            GUI.Box(new Rect(safe.xMin + safe.width * 0.02f,
                top + hudUnit * 1.82f, safe.width * 0.34f,
                hudUnit * 1.32f), itemText, labelStyle);
            if (Item != null && Director.State == RaceState.Racing &&
                (Item.StatusRemaining > 0f || Item.FlashRemaining > 0f))
            {
                string status = Item.FlashRemaining > 0f ? "CAMERA FLASH" :
                    Item.ActiveStatus.ToString().ToUpperInvariant();
                float remaining = Item.FlashRemaining > 0f ?
                    Item.FlashRemaining : Item.StatusRemaining;
                GUI.Box(new Rect(safe.xMin + safe.width * 0.02f,
                    top + hudUnit * 3.3f, safe.width * 0.34f,
                    hudUnit * 1.25f),
                    status + " " + remaining.ToString("0.0") + "s", labelStyle);
            }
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
            float pulse = 1f + 0.16f * (1f - Director.CountdownRemaining % 1f);
            centerStyle.fontSize = Mathf.RoundToInt(unit * 1.65f * pulse);
            GUI.Box(new Rect(safe.xMin + safe.width * 0.38f, top + safe.height * 0.28f,
                safe.width * 0.24f, unit * 2.4f), count, centerStyle);
        }
        else if (Director.State == RaceState.Racing && wrongWay != null &&
                 wrongWay.IsWrongWay)
        {
            Color previousColor = GUI.contentColor;
            GUI.contentColor = new Color(1f, 0.28f, 0.23f);
            centerStyle.fontSize = Mathf.RoundToInt(unit * 1.45f);
            GUI.Box(new Rect(safe.xMin + safe.width * 0.28f,
                top + safe.height * 0.27f, safe.width * 0.44f,
                unit * 1.8f), "WRONG WAY", centerStyle);
            GUI.contentColor = previousColor;
        }
        else if (Director.State == RaceState.Racing &&
                 (Time.time < lapNoticeUntil || Time.time < goNoticeUntil ||
                  Time.time < hitNoticeUntil))
        {
            string notice = Time.time < hitNoticeUntil ? hitNoticeText :
                Time.time < lapNoticeUntil
                    ? (Player.Finished ? "FINISH" : "LAP " + observedCompletedLaps +
                       "  " + Player.LastLapSeconds.ToString("0.0") + "s")
                    : "GO!";
            if (notice.Length > 12)
                centerStyle.fontSize = Mathf.RoundToInt(unit * 0.98f);
            GUI.Box(new Rect(safe.xMin + safe.width * 0.26f,
                top + safe.height * 0.28f, safe.width * 0.48f, unit * 1.65f),
                notice, centerStyle);
        }
        else if (Director.State == RaceState.Results)
        {
            if (Time.unscaledTime - resultsEnteredAt < 1.25f)
            {
                centerStyle.fontSize = Mathf.RoundToInt(unit * 1.8f);
                GUI.Box(new Rect(safe.xMin + safe.width * 0.26f,
                    top + safe.height * 0.27f, safe.width * 0.48f,
                    unit * 2.3f), "FINISH!", centerStyle);
                return;
            }
            if (Director.Mode == RaceMode.Cup)
            {
                DrawCupResults(safe, top, unit);
                return;
            }
            Rect panel = new Rect(safe.xMin + safe.width * 0.16f, top + safe.height * 0.19f,
                safe.width * 0.68f, unit * 6.0f);
            GUI.Box(panel, "", labelStyle);
            centerStyle.fontSize = Mathf.RoundToInt(unit * 1.35f);
            GUI.Label(new Rect(panel.x + 15f, panel.y + unit * 0.18f,
                panel.width - 30f, unit * 1.4f),
                Director.Mode == RaceMode.TimeTrial ? "TIME TRIAL FINISHED" : "RACE FINISHED", centerStyle);

            string result = Director.Mode == RaceMode.TimeTrial
                ? "TIME  " + Player.FinishTime.ToString("0.0") + "s"
                : "PLACE  " + place + "/" + Director.ActiveRacerCount +
                  "       TIME  " + Player.FinishTime.ToString("0.0") + "s";
            labelStyle.fontSize = Mathf.RoundToInt(unit * 0.85f);
            GUI.Label(new Rect(panel.x + 15f, panel.y + unit * 1.65f,
                panel.width - 30f, unit * 1.25f), result, labelStyle);
            string record = previousBestRace <= 0f ||
                Player.FinishTime < previousBestRace - 0.005f
                ? "NEW RACE BEST" : "RACE BEST";
            record += "  " + Director.BestRaceSeconds.ToString("0.0") + "s";
            if (Director.Mode == RaceMode.TimeTrial && Director.BestLapSeconds > 0f)
                record += "       BEST LAP  " + Director.BestLapSeconds.ToString("0.0") + "s";
            labelStyle.fontSize = Mathf.RoundToInt(unit * 0.65f);
            GUI.Label(new Rect(panel.x + 15f, panel.y + unit * 2.70f,
                panel.width - 30f, unit * 0.8f), record, labelStyle);

            if (Player.LapTimes != null)
            {
                labelStyle.fontSize = Mathf.RoundToInt(unit * 0.65f);
                for (int i = 0; i < Player.LapsCompleted && i < Player.LapTimes.Length; i++)
                {
                    GUI.Label(new Rect(panel.x + 15f, panel.y + unit * (3.55f + i * 0.62f),
                        panel.width - 30f, unit * 0.72f),
                        "LAP " + (i + 1) + "    " + Player.LapTimes[i].ToString("0.0") + "s", labelStyle);
                }
            }

            Rect retry = new Rect(safe.xMin + safe.width * 0.2f,
                panel.yMax + unit * 0.32f, safe.width * 0.28f, unit * 1.35f);
            labelStyle.fontSize = Mathf.RoundToInt(unit * 0.85f);
            buttonStyle.fontSize = Mathf.RoundToInt(unit * 0.85f);
            if (GUI.Button(retry, "RACE AGAIN", buttonStyle))
                Director.RestartCurrentRace();
            Rect menu = new Rect(safe.xMin + safe.width * 0.52f,
                panel.yMax + unit * 0.32f, safe.width * 0.28f, unit * 1.35f);
            if (GUI.Button(menu, "HOME", buttonStyle))
                Director.ReturnToMenu();
        }
    }

    private void DrawCupResults(Rect safe, float top, float unit)
    {
        Rect panel = new Rect(safe.xMin + safe.width * 0.13f,
            top + safe.height * 0.11f, safe.width * 0.74f,
            safe.height * 0.75f);
        GUI.Box(panel, "", labelStyle);
        labelStyle.fontSize = Mathf.RoundToInt(unit * 0.96f);
        GUI.Label(new Rect(panel.x + 12f, panel.y + unit * 0.14f,
            panel.width - 24f, unit * 0.95f),
            CupProgression.CupFinished ? "CUP 1 COMPLETE" :
                "CUP 1  •  RACE " + Director.CupRaceNumber + "/4", labelStyle);
        labelStyle.fontSize = Mathf.RoundToInt(unit * 0.58f);
        string summary = CupProgression.TrackNames[CupProgression.RaceIndex] +
            "   " + CupProgression.DifficultyName +
            "   YOUR PLACE " + CupProgression.LastPlace(0) +
            "   +" + CupProgression.LastAward(0) + " PTS";
        GUI.Label(new Rect(panel.x + 12f, panel.y + unit * 1.10f,
            panel.width - 24f, unit * 0.73f), summary, labelStyle);

        float rowY = panel.y + unit * 1.85f;
        float rowHeight = unit * 0.62f;
        for (int rank = 1; rank <= 6; rank++)
        {
            int slot = 0;
            for (int candidate = 0; candidate < 6; candidate++)
                if (CupProgression.OverallRank(candidate) == rank) { slot = candidate; break; }
            RacerVisualIdentity identity = Director.Racers != null &&
                slot < Director.Racers.Length && Director.Racers[slot] != null
                    ? Director.Racers[slot].GetComponent<RacerVisualIdentity>() : null;
            string name = slot == 0 ? "YOU" : identity != null
                ? identity.DisplayName.ToUpperInvariant() : "RACER " + (slot + 1);
            string row = rank + ". " + name + "     " + CupProgression.Points(slot) +
                " PTS     LAST " + CupProgression.LastPlace(slot) +
                "  +" + CupProgression.LastAward(slot);
            GUI.Label(new Rect(panel.x + 12f, rowY + (rank - 1) * rowHeight,
                panel.width - 24f, rowHeight), row, labelStyle);
        }
        string outcome = CupProgression.CupFinished
            ? (CupProgression.Qualified ? "QUALIFIED  •  CUP 1 COMPLETE" :
                "CUP COMPLETE  •  TRY AGAIN TO QUALIFY")
            : CupProgression.RaceIndex == 2
                ? "FINAL RACE NEXT  •  QUALIFY: " +
                    (CupProgression.Difficulty == 0 ? "TOP 3" :
                        CupProgression.Difficulty == 1 ? "TOP 2" : "1ST")
                : "NEXT: " + CupProgression.TrackNames[CupProgression.RaceIndex + 1];
        GUI.Label(new Rect(panel.x + 12f, panel.yMax - unit * 1.13f,
            panel.width - 24f, unit * 0.68f), outcome, labelStyle);

        buttonStyle.fontSize = Mathf.RoundToInt(unit * 0.66f);
        Rect next = new Rect(panel.x + panel.width * 0.07f,
            panel.yMax + unit * 0.10f, panel.width * 0.39f, unit * 0.85f);
        Rect home = new Rect(panel.x + panel.width * 0.54f,
            panel.yMax + unit * 0.10f, panel.width * 0.39f, unit * 0.85f);
        if (GUI.Button(next, CupProgression.CupFinished ? "CUP HOME" : "NEXT RACE", buttonStyle))
            Director.ContinueCup();
        if (GUI.Button(home, "HOME", buttonStyle)) Director.ReturnToMenu();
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
        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        buttonStyle.normal.textColor = Color.white;
        PressedButtonTheme.Apply(buttonStyle);
    }
}
