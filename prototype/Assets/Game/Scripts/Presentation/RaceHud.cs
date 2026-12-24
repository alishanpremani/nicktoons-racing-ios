using System.Collections.Generic;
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
    private GUIStyle raceTextStyle;
    private GUIStyle raceShadowStyle;
    private int observedCompletedLaps;
    private float lapNoticeUntil;
    private float goNoticeUntil;
    private float hitNoticeUntil;
    private string hitNoticeText;
    private float observedItemResultTime = float.NegativeInfinity;
    private float observedBoostPickupTime = -100f;
    private int boostPickupAmount;
    private float boostPickupNoticeUntil;
    private RaceState previousState = RaceState.Menu;
    private float resultsEnteredAt = -100f;
    private float previousBestRace;
    private WrongWayDetector wrongWay;
    private readonly RaceMinimap minimap = new RaceMinimap();
    private readonly Dictionary<HeldItemKind, Texture2D> itemIcons =
        new Dictionary<HeldItemKind, Texture2D>();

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
        CameraFlashOverlay flashOverlay = gameObject.AddComponent<CameraFlashOverlay>();
        flashOverlay.Director = Director;
        flashOverlay.Item = Item;
    }

    private void OnGUI()
    {
        if (Director == null || Player == null || Director.State == RaceState.Menu || Time.timeScale == 0f) return;
        InitializeStyles();
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        float unit = Mathf.Max(16f, Screen.height * 0.045f);
        float hudUnit = Mathf.Max(18f, Screen.height * 0.027f);
        labelStyle.fontSize = Mathf.RoundToInt(hudUnit);
        centerStyle.fontSize = Mathf.RoundToInt(unit * 1.65f);
        centerStyle.normal.textColor = Color.white;

        int currentLap = Mathf.Min(Player.LapsCompleted + 1, Director.TotalLaps);
        if (Director.State == RaceState.Countdown || Director.State == RaceState.Racing)
            minimap.Draw(Director, safe, top, currentLap);

        int speed = Motor == null ? 0 : Mathf.RoundToInt(Motor.SpeedMetersPerSecond * 2.236936f);
        int place = Director.State == RaceState.Results && Director.PlayerFinishPlace > 0
            ? Director.PlayerFinishPlace : Director.GetPlace(Player);
        if (Director.State != RaceState.Results)
        {
            int minutes = Mathf.FloorToInt(Director.ElapsedRaceSeconds / 60f);
            float seconds = Director.ElapsedRaceSeconds - minutes * 60f;
            string clock = minutes.ToString("00") + ":" + seconds.ToString("00.00");
            DrawRaceText(new Rect(safe.xMin + safe.width * 0.025f, top + 4f,
                safe.width * 0.32f, hudUnit * 1.7f), "TIME  " + clock,
                hudUnit * 1.08f, TextAnchor.MiddleLeft, true);
            string placeText = Director.Mode == RaceMode.TimeTrial ? "SOLO" :
                place + (place == 1 ? "st" : place == 2 ? "nd" : place == 3 ? "rd" : "th");
            DrawRaceText(new Rect(safe.xMin + safe.width * 0.40f, top + 2f,
                safe.width * 0.20f, hudUnit * 1.75f), placeText,
                hudUnit * 1.55f, TextAnchor.MiddleCenter, true);
            float reserve = Boost == null ? 0f : Boost.Current;
            float capacity = Boost == null ? 10f : Mathf.Max(1f, Boost.Capacity);
            // Reserve the far right of the top row for the pause control.
            Rect boostPanel = new Rect(safe.xMin + safe.width * 0.61f,
                top + hudUnit * 1.65f, safe.width * 0.27f, hudUnit * 2.40f);
            string boostText = "BOOST " + reserve.ToString("0.0") + "/" + capacity.ToString("0");
            if (Time.time < boostPickupNoticeUntil)
                boostText += "  +" + boostPickupAmount;
            DrawRaceText(new Rect(boostPanel.x, boostPanel.y,
                boostPanel.width, hudUnit * 1.05f), boostText,
                hudUnit * 0.78f, TextAnchor.MiddleCenter, false);
            DrawBoostBar(boostPanel, reserve, capacity);

            string itemText = Director.Mode == RaceMode.TimeTrial
                ? "BEST LAP: " + (Director.BestLapSeconds > 0f
                    ? Director.BestLapSeconds.ToString("0.0") + "s" : "—")
                : "ITEM: EMPTY";
            if (Item != null && Director.Mode != RaceMode.TimeTrial)
            {
                if (Item.IsShuffling)
                    itemText = "";
                else if (Item.HasItem)
                    itemText = "ITEM: " + Item.HeldItem.ToString().ToUpperInvariant();
                else if (Item.ShieldRemaining > 0f)
                    itemText = "SHIELD " + Item.ShieldRemaining.ToString("0.0") + "s";
                else if (Item.SlowRemaining > 0f)
                    itemText = "POWDERED " + Item.SlowRemaining.ToString("0.0") + "s";
            }
            Rect itemRow = new Rect(safe.xMin + safe.width * 0.025f,
                top + hudUnit * 1.85f, safe.width * 0.36f,
                hudUnit * 5.60f);
            HeldItemKind displayItem = Item == null ? HeldItemKind.None :
                Item.DisplayItem;
            if (displayItem != HeldItemKind.None &&
                Director.Mode != RaceMode.TimeTrial)
            {
                // The pickup preview changes rapidly during the two-second
                // shuffle, so keep each loaded pictogram for later frames.
                if (!itemIcons.TryGetValue(displayItem, out Texture2D iconTexture))
                {
                    iconTexture = Resources.Load<Texture2D>(
                        "ItemIcons/" + displayItem);
                    itemIcons.Add(displayItem, iconTexture);
                }
                if (iconTexture != null)
                {
                    float size = hudUnit * 5.50f;
                    Rect icon = new Rect(itemRow.x, itemRow.center.y - size * 0.5f,
                        size, size);
                    Color beforeIcon = GUI.color;
                    GUI.color = new Color(0.05f, 0.13f, 0.20f, 0.72f);
                    GUI.DrawTexture(new Rect(icon.x - 2f, icon.y - 2f,
                        size + 4f, size + 4f), Texture2D.whiteTexture);
                    GUI.color = beforeIcon;
                    GUI.DrawTexture(icon, iconTexture, ScaleMode.ScaleToFit, true);
                    float inset = size + hudUnit * 0.20f;
                    itemRow.x += inset;
                    itemRow.width -= inset;
                }
            }
            if (!string.IsNullOrEmpty(itemText))
                DrawRaceText(itemRow, itemText,
                    hudUnit * 1.02f, TextAnchor.MiddleLeft, false);
            if (Item != null && Director.State == RaceState.Racing &&
                (Item.StatusRemaining > 0f || Item.FlashRemaining > 0f))
            {
                string status = Item.FlashRemaining > 0f ? "CAMERA FLASH" :
                    Item.ActiveStatus.ToString().ToUpperInvariant();
                float remaining = Item.FlashRemaining > 0f ?
                    Item.FlashRemaining : Item.StatusRemaining;
                DrawRaceText(new Rect(safe.xMin + safe.width * 0.025f,
                    top + hudUnit * 7.60f, safe.width * 0.33f,
                    hudUnit * 0.60f),
                    status + " " + remaining.ToString("0.0") + "s",
                    hudUnit * 0.59f, TextAnchor.MiddleLeft, false);
            }
            if (Director.State == RaceState.Racing)
            {
                DrawRaceText(new Rect(safe.xMin + safe.width * 0.39f,
                    top + hudUnit * 1.80f, safe.width * 0.22f,
                    hudUnit * 1.20f),
                    speed + " mph  ·  " + Player.CurrentLapSeconds.ToString("0.0") + "s",
                    hudUnit * 0.72f, TextAnchor.MiddleCenter, false);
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
            bool ranked = Director.Mode != RaceMode.TimeTrial;
            bool win = ranked && place == 1;
            bool podium = ranked && place <= 3;
            Color tone = !podium ? new Color32(138,211,255,255) :
                win ? new Color32(255,206,58,255) : place == 2 ?
                new Color32(225,240,255,255) : new Color32(255,159,91,255);
            float age = Time.unscaledTime - resultsEnteredAt;
            if (age < FollowKartCamera.FinishRevealSeconds)
            {
                string reveal = !ranked ? "TIME TRIAL FINISHED" : win ? "1ST   /   VICTORY!" :
                    place == 2 ? "2ND   /   SILVER" : place == 3 ? "3RD   /   BRONZE" :
                    place + "TH   /   NEXT TIME!";
                float intro = Mathf.Clamp01(age / .36f);
                float bounce = Mathf.Sin(intro * Mathf.PI);
                var banner = new Rect(safe.center.x-safe.width*.24f, top+safe.height*
                    (.065f-.19f*(1-intro)+.026f*bounce), safe.width*.48f,unit*2.45f);
                GUI.DrawTexture(banner, Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                    new Color32(8,22,50,230),0,unit*.55f);
                GUI.DrawTexture(banner, Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,
                    tone,unit*.075f,unit*.55f);
                DrawFinishChecks(banner, tone);
                centerStyle.normal.textColor = tone;
                centerStyle.fontSize = Mathf.RoundToInt(unit * (win ? 1.48f : 1.12f) * (1+.12f*bounce));
                FitFinishText(reveal, centerStyle, banner.width - banner.height * 2.4f);
                GUI.Label(banner,reveal,centerStyle);
                if (podium)
                {
                    var before=GUI.color;
                    var matrix=GUI.matrix;
                    for(int i=0;i<(win?44:22);i++)
                    {
                        float t=age-i%6*.09f-(i%4<2 ? 0f : 1.14f);
                        if(t<0) continue;
                        float x=safe.center.x + (i%2==0?-1:1)*safe.width*
                            (.5f-t*(.14f+.18f*Mathf.Repeat(i*.618f,1)));
                        float y=top+safe.height*(.55f-t*(1.1f+.48f*Mathf.Repeat(i*.37f,1))+.91f*t*t);
                        if(y>top+safe.height || banner.Contains(new Vector2(x,y))) continue;
                        GUI.color=i%3==0 ? Color.white : i%3==1 ? tone : new Color32(60,225,224,255);
                        GUIUtility.RotateAroundPivot(i*23+t*260,new Vector2(x,y));
                        GUI.DrawTexture(new Rect(x,y,unit*.23f,unit*.46f),Texture2D.whiteTexture);
                        GUI.matrix=matrix;
                    }
                    GUI.color=before;
                }
                return;
            }
            // The pan ends with the driver in the left quarter of the screen.
            // Keep the complete results and both actions on the right.
            Rect card = new Rect(safe.x + safe.width * .515f, top, safe.width * .47f, safe.height);
            unit = Mathf.Min(unit, Mathf.Min(card.width / 16f, card.height / 21f));
            if (Director.Mode == RaceMode.Cup)
            {
                DrawCupResults(card, unit, tone);
                return;
            }
            float h = unit * (7f + Mathf.Max(0, Director.TotalLaps - 3) * .80f);
            Rect panel = new Rect(card.x, card.center.y - h * .5f - unit, card.width, h);
            FinishCard(panel, unit, tone);
            centerStyle.normal.textColor = tone;
            centerStyle.fontSize = Mathf.RoundToInt(unit * 1.35f);
            string title = Director.Mode == RaceMode.TimeTrial ? "TIME TRIAL FINISHED" :
                place == 1 ? "VICTORY!" : place <= 3 ? "PODIUM FINISH" : "RACE FINISHED";
            FitFinishText(title, centerStyle, panel.width - unit * 4f);
            GUI.Label(new Rect(panel.x, panel.y, panel.width, unit * 1.64f), title, centerStyle);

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
            FitFinishText(record, labelStyle, panel.width - 30f);
            GUI.Label(new Rect(panel.x + 15f, panel.y + unit * 2.70f,
                panel.width - 30f, unit * 0.8f), record, labelStyle);

            if (Player.LapTimes != null)
            {
                labelStyle.fontSize = Mathf.RoundToInt(unit * 0.65f);
                for (int i = 0; i < Player.LapsCompleted && i < Player.LapTimes.Length; i++)
                {
                    GUI.Label(new Rect(panel.x + 15f, panel.y + unit * (3.80f + i * 0.80f),
                        panel.width - 30f, unit * 0.79f),
                        "LAP " + (i + 1) + "    " + Player.LapTimes[i].ToString("0.0") + "s", labelStyle);
                }
            }

            Rect retry = new Rect(panel.x,
                panel.yMax + unit * 0.32f, panel.width * .49f, unit * 2f);
            labelStyle.fontSize = Mathf.RoundToInt(unit * 0.85f);
            buttonStyle.fontSize = Mathf.RoundToInt(unit * 0.85f);
            if (GUI.Button(retry, "RACE AGAIN", buttonStyle))
                Director.RestartCurrentRace();
            Rect menu = new Rect(panel.x + panel.width * .51f,
                panel.yMax + unit * 0.32f, panel.width * .49f, unit * 2f);
            if (GUI.Button(menu, "HOME", buttonStyle))
                Director.ReturnToMenu();
        }
    }

    private static void FitFinishText(string text, GUIStyle style, float width)
    {
        float measured = style.CalcSize(new GUIContent(text)).x;
        if (measured > width)
            style.fontSize = Mathf.Max(1, Mathf.FloorToInt(style.fontSize * width / measured));
    }

    private static void DrawFinishChecks(Rect banner, Color tone)
    {
        float tile = banner.height * .15f;
        for (int row = 0; row < 4; row++)
        for (int col = row % 2; col < 5; col += 2)
        {
            float inset = (2f + col) * tile;
            float y = banner.center.y + (row - 2) * tile;
            GUI.DrawTexture(new Rect(banner.x + inset, y, tile, tile), Texture2D.whiteTexture,
                ScaleMode.StretchToFill, true, 0f, tone, 0f, 0f);
            GUI.DrawTexture(new Rect(banner.xMax - inset - tile, y, tile, tile), Texture2D.whiteTexture,
                ScaleMode.StretchToFill, true, 0f, tone, 0f, 0f);
        }
    }

    private static void FinishCard(Rect panel, float unit, Color tone)
    {
        GUI.DrawTexture(panel, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
            new Color32(8,22,50,242), 0, unit * .55f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
            tone, unit * .075f, unit * .55f);
        DrawFinishChecks(new Rect(panel.x, panel.y, panel.width, unit * 1.64f), tone);
    }

    private void DrawCupResults(Rect card, float unit, Color tone)
    {
        var panel = new Rect(card.x, card.y + card.height * .06f, card.width, card.height * .76f);
        FinishCard(panel, unit, tone);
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
        FitFinishText(summary, labelStyle, panel.width - 24f);
        GUI.Label(new Rect(panel.x + 12f, panel.y + unit * 1.10f,
            panel.width - 24f, unit * 0.73f), summary, labelStyle);

        float rowY = panel.y + unit * 1.85f;
        float rowHeight = (panel.height - unit * 4.2f) / CupProgression.RacerSlots;
        int standingsCount = Mathf.Min(Director.ActiveRacerCount, CupProgression.RacerSlots);
        for (int rank = 1; rank <= standingsCount; rank++)
        {
            int slot = 0;
            for (int candidate = 0; candidate < standingsCount; candidate++)
                if (CupProgression.OverallRank(candidate) == rank) { slot = candidate; break; }
            RacerVisualIdentity identity = Director.Racers != null &&
                slot < Director.Racers.Length && Director.Racers[slot] != null
                    ? Director.Racers[slot].GetComponent<RacerVisualIdentity>() : null;
            string name = slot == 0 ? "YOU" : identity != null
                ? identity.DisplayName.ToUpperInvariant() : "RACER " + (slot + 1);
            string row = rank + ". " + name + "     " + CupProgression.Points(slot) +
                " PTS     LAST " + CupProgression.LastPlace(slot) +
                "  +" + CupProgression.LastAward(slot);
            labelStyle.fontSize = Mathf.RoundToInt(unit * .69f);
            FitFinishText(row, labelStyle, panel.width - 24f);
            labelStyle.normal.textColor = slot == 0 ? tone : Color.white;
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
        labelStyle.normal.textColor = Color.white;
        labelStyle.fontSize = Mathf.RoundToInt(unit * .65f);
        FitFinishText(outcome, labelStyle, panel.width - 24f);
        GUI.Label(new Rect(panel.x + 12f, panel.yMax - unit * 1.40f,
            panel.width - 24f, unit * 0.68f), outcome, labelStyle);

        buttonStyle.fontSize = Mathf.RoundToInt(unit * 0.66f);
        Rect next = new Rect(panel.x,
            panel.yMax + unit * 0.10f, panel.width * .49f, unit * 2f);
        Rect home = new Rect(panel.x + panel.width * .51f,
            panel.yMax + unit * 0.10f, panel.width * .49f, unit * 2f);
        if (GUI.Button(next, CupProgression.CupFinished ? "CUP HOME" : "NEXT RACE", buttonStyle))
            Director.ContinueCup();
        if (GUI.Button(home, "HOME", buttonStyle)) Director.ReturnToMenu();
    }

    private void DrawRaceText(Rect rect, string content, float fontSize,
        TextAnchor alignment, bool primary)
    {
        int size = Mathf.RoundToInt(fontSize);
        raceTextStyle.fontSize = size;
        raceShadowStyle.fontSize = size;
        raceTextStyle.alignment = alignment;
        raceShadowStyle.alignment = alignment;
        raceTextStyle.normal.textColor = primary
            ? new Color(1f, 0.79f, 0.17f)
            : new Color(0.98f, 0.94f, 0.75f);
        const float offset = 2f;
        GUI.Label(new Rect(rect.x - offset, rect.y, rect.width, rect.height),
            content, raceShadowStyle);
        GUI.Label(new Rect(rect.x + offset, rect.y, rect.width, rect.height),
            content, raceShadowStyle);
        GUI.Label(new Rect(rect.x, rect.y - offset, rect.width, rect.height),
            content, raceShadowStyle);
        GUI.Label(new Rect(rect.x, rect.y + offset, rect.width, rect.height),
            content, raceShadowStyle);
        GUI.Label(rect, content, raceTextStyle);
    }

    private void DrawBoostBar(Rect panel, float reserve, float capacity)
    {
        // A continuous fill exposes partial reserve, including the last fraction.
        float margin = Mathf.Max(9f, panel.width * 0.025f);
        float width = panel.width - 2f * margin;
        float height = Mathf.Max(12f, panel.height * 0.30f);
        float y = panel.yMax - height - margin;
        Color old = GUI.color;
        float x = panel.x + margin;
        GUI.color = new Color(0.08f, 0.2f, 0.34f, 0.88f);
        GUI.DrawTexture(new Rect(x, y, width, height), Texture2D.whiteTexture);
        float filledWidth = width * Mathf.Clamp01(reserve / capacity);
        if (filledWidth > 0.5f)
        {
            GUI.color = new Color(0.13f, 0.77f, 1f, 0.96f);
            GUI.DrawTexture(new Rect(x, y, filledWidth, height), Texture2D.whiteTexture);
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
        raceTextStyle = new GUIStyle(GUI.skin.label)
        {
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false
        };
        raceShadowStyle = new GUIStyle(raceTextStyle);
        raceShadowStyle.normal.textColor = new Color(0.05f, 0.08f, 0.17f);
    }
}
