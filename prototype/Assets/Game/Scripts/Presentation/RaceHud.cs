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
    private GUIStyle gaugeStyle;
    private Texture2D pineappleIcon;
    private string boostPickupText;
    private static readonly Color[] DriftColors =
    {
        new Color32(55, 218, 255, 255),
        new Color32(255, 182, 46, 255),
        new Color32(255, 85, 200, 255)
    };
    private static readonly string[] Charging = { "DRIFT", "DRIFT I", "DRIFT II", "DRIFT III" };
    private static readonly string[] Released = { "", "TURBO I", "TURBO II", "TURBO III" };
    private float boostPickupNoticeUntil;
    private RaceState previousState = RaceState.Menu;
    private float resultsEnteredAt = -100f;
    private float previousBestRace;
    private WrongWayDetector wrongWay;
    private readonly RaceMinimap minimap = new RaceMinimap();
    private readonly Dictionary<HeldItemKind, Texture2D> goldIcons = new Dictionary<HeldItemKind, Texture2D>();
    private readonly Dictionary<HeldItemKind, Texture2D> itemIcons =
        new Dictionary<HeldItemKind, Texture2D>();

    private void OnDestroy()
    {
        minimap.Dispose();
        if (pineappleIcon) Destroy(pineappleIcon);
    }

    private string LapSummary(int index)
    {
        string label = "LAP " + (index + 1) + "    ";
        float seconds = Player.LapTimes[index];
        if (!Player.WarpedLaps[index]) return label + seconds.ToString("0.0") + "s";
        return label + (seconds < .05f ? "WARP" : seconds.ToString("0.0") + "s   WARP");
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
                boostPickupText = Boost.LastPickupAmount >= .05f
                    ? "+" + Boost.LastPickupAmount.ToString("0.#") : null;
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
        gameObject.AddComponent<IncomingWarning>();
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
            if (Event.current.type == EventType.Repaint) DrawBoostBar(safe, top);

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
                else if (Item.SlowRemaining > 0f && Item.StatusRemaining <= 0f)
                    itemText = "POWDERED " + Item.SlowRemaining.ToString("0.0") + "s";
                else if (Item.RainRemaining > 0f)
                    itemText = "RAIN " + Item.RainRemaining.ToString("0.0") + "s";
            }
            Rect itemRow = new Rect(safe.xMin + safe.width * 0.025f,
                top + hudUnit * 1.85f, safe.width * 0.36f,
                hudUnit * 5.60f);
            HeldItemKind displayItem = Item == null ? HeldItemKind.None :
                Item.DisplayItem;
            bool showFruit = Item && Director.Mode != RaceMode.TimeTrial;
            bool powered = showFruit && Item.Pineapples >= 10;
            if (displayItem != HeldItemKind.None &&
                Director.Mode != RaceMode.TimeTrial)
            {
                // The pickup preview changes rapidly during the two-second
                // shuffle, so keep each loaded pictogram for later frames.
                bool gold = powered && !Item.IsShuffling;
                var icons = gold ? goldIcons : itemIcons;
                if (!icons.TryGetValue(displayItem, out Texture2D iconTexture))
                {
                    iconTexture = Resources.Load<Texture2D>(
                        (gold ? "ItemIcons/Gold/" : "ItemIcons/") + displayItem);
                    icons.Add(displayItem, iconTexture);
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
                    if (powered && !Item.IsShuffling)
                        GUI.DrawTexture(icon, Texture2D.whiteTexture, ScaleMode.StretchToFill,
                            true, 0f, DriftColors[1], hudUnit * .12f, 0f);
                    float inset = size + hudUnit * 0.35f;
                    itemRow.x += inset;
                    itemRow.width -= inset;
                }
            }
            if (showFruit)
            {
                if (Event.current.type == EventType.Repaint)
                    DrawPineappleCount(itemRow, hudUnit, powered);
                itemRow.yMin += hudUnit * 2.05f;
            }
            if (!string.IsNullOrEmpty(itemText))
            {
                raceTextStyle.fontSize = Mathf.RoundToInt(hudUnit * 1.02f);
                FitText(itemText, raceTextStyle, itemRow.width);
                DrawRaceText(itemRow, itemText, raceTextStyle.fontSize,
                    TextAnchor.MiddleLeft, powered && Item.HasItem);
            }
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
            if (Director.RaceActive && Motor && Motor.Pace && Event.current.type == EventType.Repaint)
            {
                var wake = Motor.Pace;
                if (wake.DraftBurst || wake.DraftFraction > 0f)
                {
                    float h = hudUnit * 1.22f;
                    var rect = new Rect(safe.center.x - h * 3.2f, top + hudUnit * 3.2f, h * 6.4f, h);
                    GaugeFill(rect, new Color32(8,18,40,235), h*.48f);
                    float amount = wake.DraftBurst ? 1f : wake.DraftFraction;
                    GaugeFill(new Rect(rect.x,rect.y,rect.width*amount,h),
                        wake.DraftBurst ? new Color32(178,86,8,255) : new Color32(13,108,151,255), h*.48f);
                    GaugeLabel(rect, wake.DraftBurst ? "DRAFT BOOST" : "DRAFT", h*.61f, Color.white, TextAnchor.MiddleCenter);
                }
            }
    #if UNITY_EDITOR
            if (Input != null && Director.State == RaceState.Racing && !Motor.Pace)
            {
                string inputText = "TOUCH " + Input.TouchCount + "  AUTO " +
                    Input.ThrottleInput.ToString("0") + "  BRAKE " +
                    Input.BrakeInput.ToString("0") + "  STEER " +
                    Input.SteerInput.ToString("0");
                labelStyle.fontSize = Mathf.RoundToInt(hudUnit * 0.65f);
                FitText(inputText, labelStyle, safe.width * .22f);
                GUI.Box(new Rect(safe.xMin + safe.width * 0.39f,
                    top + hudUnit * 3.18f, safe.width * 0.22f,
                    hudUnit * 0.86f), inputText, labelStyle);
            }
    #endif
        }
        labelStyle.fontSize = Mathf.RoundToInt(unit);

        var pace = Motor ? Motor.Pace : null;
        if (Director.State == RaceState.Countdown)
        {
            if (pace)
            {
                bool ready = Director.CountdownRemaining <= KartPace.LaunchWindow;
                string prompt = pace.Armed ? "LAUNCH READY" : ready ? "TAP BOOST!" : "TAP BOOST ON GOLD";
                GaugeFill(new Rect(safe.center.x - unit * 4, top + safe.height * .403f,
                    unit * 8, unit), new Color32(7, 20, 44, 226), unit * .42f);
                GaugeLabel(new Rect(safe.center.x - unit * 4, top + safe.height * .403f,
                    unit * 8, unit), prompt, unit * .54f,
                    ready ? DriftColors[1] : Color.white, TextAnchor.MiddleCenter);
            }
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
                    ? (Player.Finished ? "FINISH" : LapSummary(observedCompletedLaps - 1))
                    : pace && pace.Launching ? "ROCKET START" : "GO!";
            if (notice.Length > 12)
                centerStyle.fontSize = Mathf.RoundToInt(unit * 0.98f);
            FitText(notice, centerStyle, safe.width * .46f);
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
                float intro = MotionSettings.Reduced ? 1f : Mathf.Clamp01(age / .36f);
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
                FitText(reveal, centerStyle, banner.width - banner.height * 2.4f);
                GUI.Label(banner,reveal,centerStyle);
                if (podium && !MotionSettings.Reduced)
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
            FitText(title, centerStyle, panel.width - unit * 4f);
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
            FitText(record, labelStyle, panel.width - 30f);
            GUI.Label(new Rect(panel.x + 15f, panel.y + unit * 2.70f,
                panel.width - 30f, unit * 0.8f), record, labelStyle);

            if (Player.LapTimes != null)
            {
                labelStyle.fontSize = Mathf.RoundToInt(unit * 0.65f);
                for (int i = 0; i < Player.LapsCompleted && i < Player.LapTimes.Length; i++)
                {
                    GUI.Label(new Rect(panel.x + 15f, panel.y + unit * (3.80f + i * 0.80f),
                        panel.width - 30f, unit * 0.79f),
                        LapSummary(i), labelStyle);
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

    private static void FitText(string text, GUIStyle style, float width)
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
        FitText(summary, labelStyle, panel.width - 24f);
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
            FitText(row, labelStyle, panel.width - 24f);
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
        FitText(outcome, labelStyle, panel.width - 24f);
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

    private void DrawPineappleCount(Rect row, float unit, bool powered)
    {
        if (!pineappleIcon) pineappleIcon = CreatePineappleIcon();
        float w = Mathf.Min(row.width, unit * (powered ? 12f : 5.2f));
        var badge = new Rect(row.x, row.y + .48f * unit, w, unit * 1.86f);
        Color navy = new Color32(8, 18, 40, 242);
        Color gold = new Color32(255, 197, 52, 255);
        GaugeFill(badge, powered ? gold : navy, unit * .55f);
        float fruit = Mathf.Min(w * .30f, unit * 1.55f);
        GUI.DrawTexture(new Rect(badge.x + .10f * unit, badge.y - .15f * unit,
            fruit, badge.height + unit * .18f), pineappleIcon, ScaleMode.ScaleToFit);
        Rect number = new Rect(badge.x + fruit + unit * .15f, badge.y,
            w - fruit - unit * .38f, badge.height);
        GaugeLabel(number, Item.Pineapples + "/10" + (powered ? "   UPGRADED" : ""),
            unit * .95f, powered ? navy : Color.white, TextAnchor.MiddleCenter);
    }

    // Small, cached fruit silhouette with a diamond skin and a fanned crown.
    private static Texture2D CreatePineappleIcon()
    {
        const int w = 64, h = 80;
        var icon = new Texture2D(w, h, TextureFormat.RGBA32, true)
            { name = "Pineapple HUD", wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float u = x - 31.5f;
            float v = y - 27f;
            float radius = u * u / 529f + v * v / 676f;
            Color ink = new Color32(22, 38, 58, 255);
            if (radius <= 1f)
            {
                bool cross = (x + y) % 18 < 3 || (x - y + 90) % 18 < 3;
                Color peel = Color.Lerp(new Color32(255,128,22,255),
                    new Color32(255,242,88,255), .5f + (v - u) / 54f);
                pixels[y*w+x] = radius > .79f ? ink :
                    cross ? (Color)new Color32(211,102,24,255) : peel;
            }
            if (y < 45) continue;
            float t = (y - 45f) / 34f;
            float edge = Mathf.Min(Mathf.Abs(u) - 7f * (1f - t),
                Mathf.Abs(Mathf.Abs(u) - 4f - 34f*t) - 10f * (1f - 1.65f*t));
            if (edge < 2f) pixels[y*w+x] = edge > 0f ? ink :
                Color.Lerp(new Color32(19,162,87,255), new Color32(170,255,74,255), t);
        }
        icon.SetPixels32(pixels);
        icon.Apply(true, true);
        return icon;
    }

    private static void GaugeFill(Rect area, Color color, float radius)
    {
        GUI.DrawTexture(area, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
            color, 0f, Mathf.Min(radius, area.width * .5f));
    }

    private void GaugeLabel(Rect area, string text, float size, Color color, TextAnchor align)
    {
        gaugeStyle.fontSize = Mathf.RoundToInt(size);
        gaugeStyle.alignment = align;
        gaugeStyle.normal.textColor = color;
        FitText(text, gaugeStyle, area.width);
        GUI.Label(area, text, gaugeStyle);
    }

    private void DrawBoostBar(Rect safe, float top)
    {
        // Align to the pause button and leave the central speed readout clear.
        float h = safe.height * .125f;
        float right = safe.xMax - safe.height * .158f;
        float w = Mathf.Min(safe.width * .27f, right - safe.xMin - safe.width * .625f);
        if (w <= 0f) return;
        Rect frame = new Rect(right - w, top + safe.height * .017f, w, h);
        Rect rail = new Rect(frame.x + h * .14f, frame.y + h * .56f, w - h * .28f, h * .30f);
        float reserve = Boost ? Boost.Current : 0f;
        float capacity = Boost ? Mathf.Max(1f, Boost.Capacity) : 10f;
        float fill = Mathf.Clamp01(reserve / capacity);
        bool active = Motor && Motor.IsBoosting;
        int turbo = Motor ? Motor.DriftTurboLevel : 0;
        bool charging = Motor && Motor.IsSliding;
        bool locked = Motor && Motor.TurboDisabled;
        Color accent = locked ? new Color32(255, 122, 83, 255) : turbo > 0 ? DriftColors[turbo - 1] :
            active || fill >= 1f ? DriftColors[1] : DriftColors[0];
        float pickup = Mathf.Clamp01(boostPickupNoticeUntil - Time.time);
        Color rim = Color.Lerp(accent, Color.white, pickup * pickup);
        Color navy = new Color32(8, 18, 40, 242);
        Color empty = new Color32(41, 63, 96, 255);
        GaugeFill(frame, navy, h * .23f);
        GUI.DrawTexture(frame, Texture2D.whiteTexture, ScaleMode.StretchToFill, true,
            0f, rim, h * .025f, h * .23f);

        // Three swept strokes pulse in sequence when the kart is under power.
        float y = frame.y + h * .09f;
        float em = Mathf.Min(h, w / 4f);
        var matrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(21f, new Vector2(rail.x + .19f * em, y + h * .2f));
        for (int i = 0; i < 3; i++)
        {
            float shine = active ? Mathf.Repeat(Time.time * 2.5f - i / 3f, 1f) : 0f;
            GaugeFill(new Rect(rail.x + em * (.04f + .125f * i), y + h * .08f,
                em * .08f, h * .24f), Color.Lerp(accent, Color.white, shine), em * .02f);
        }
        GUI.matrix = matrix;
        float inset = em * .50f;
        GaugeLabel(new Rect(rail.x + inset, y, rail.width * .42f - inset, h * .4f),
            locked ? "LOCK" : "BOOST", em * .29f, accent, TextAnchor.MiddleLeft);
        if (pickup > 0f && boostPickupText != null)
            GaugeLabel(new Rect(rail.x + rail.width * .42f, y, rail.width * .21f, h * .4f),
                boostPickupText, em * .27f, new Color(1f, .85f, .36f, Mathf.Clamp01(pickup * 4f)),
                TextAnchor.MiddleCenter);
        GaugeLabel(new Rect(rail.x + rail.width * .63f, y, rail.width * .37f, h * .4f),
            reserve.ToString("0.0") + " / " + capacity.ToString("0"), em * .29f,
            Color.white, TextAnchor.MiddleRight);

        // The upper rail shows spendable fuel only, even during a free drift burst.
        GaugeFill(rail, empty, rail.height * .5f);
        float length = rail.width * fill;
        if (length > .5f)
        {
            GaugeFill(new Rect(rail.x, rail.y, length, rail.height), accent, rail.height * .5f);
            if (length > rail.height)
                GaugeFill(new Rect(rail.x + h * .09f, rail.y + h * .04f,
                    length - h * .18f, h * .075f), new Color(1f,1f,1f,.48f), h * .04f);
        }

        if (!charging && turbo == 0) return;
        int level = charging ? Motor.DriftLevel : turbo;
        Color tier = DriftColors[Mathf.Max(0, level - 1)];
        float lower = frame.yMax + h * .04f;
        GaugeFill(new Rect(frame.x, lower, w, h * .52f), navy, h * .18f);
        GaugeLabel(new Rect(rail.x, lower, rail.width * .33f, h * .52f),
            charging ? Charging[level] : Released[level], em * .235f,
            level == 0 ? Color.white : tier, TextAnchor.MiddleLeft);
        // Each filled stage is a banked tier. On release the same space
        // becomes a countdown, separate from the persistent boost reserve.
        int cells = charging ? 3 : 1;
        float gap = h * .04f;
        float width = (rail.width * .65f - (cells - 1) * gap) / cells;
        for (int i = 0; i < cells; i++)
        {
            Rect cell = new Rect(rail.x + rail.width * .35f + i * (width + gap),
                lower + h * .17f, width, h * .18f);
            GaugeFill(cell, empty, h * .055f);
            cell.width *= charging ? Mathf.Clamp01(Motor.DriftProgress * 3f - i) :
                Mathf.Clamp01(Motor.DriftTurboFraction);
            if (cell.width > .5f)
                GaugeFill(cell, charging ? DriftColors[i] : tier, h * .055f);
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
        gaugeStyle = new GUIStyle(raceTextStyle) { padding = new RectOffset() };
        raceShadowStyle = new GUIStyle(raceTextStyle);
        raceShadowStyle.normal.textColor = new Color(0.05f, 0.08f, 0.17f);
    }
}
