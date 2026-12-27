using UnityEngine;

/// <summary>Live race pause control and a frozen snapshot of the current run.</summary>
public sealed class RacePauseMenu : MonoBehaviour
{
    public RaceDirector Director;
    public bool IsPaused { get; private set; }

    private static readonly Color Navy = new Color32(8, 18, 40, 255);
    private static readonly Color Tile = new Color32(29, 54, 88, 255);
    private static readonly Color Ice = new Color32(118, 225, 255, 255);
    private static readonly Color Gold = new Color32(255, 192, 59, 255);
    private static readonly string[] Options = { "RESUME", "RESTART RACE", "REDUCE MOTION", "HOME" };

    private GUIStyle type;
    private Texture2D landscape;
    private string course, mode, lap, elapsed, place;
    private int pressed = -1, finger = -1;

    private void Awake()
    {
        if (!Director) Director = FindFirstObjectByType<RaceDirector>();
    }

    private static Rect PauseButton()
    {
        Rect safe = Screen.safeArea;
        float size = safe.height * .125f;
        return new Rect(safe.xMax - size - .015f * safe.height,
            Screen.height - safe.yMax + safe.height * .017f, size, size);
    }

    // One coordinate system for drawing, editor clicks and direct multitouch.
    private readonly struct Layout
    {
        private readonly float x, y, scale;

        public Layout(Rect safe)
        {
            scale = Mathf.Min(safe.height, safe.width / 1.40f);
            x = safe.center.x - scale * .625f;
            y = Screen.height - safe.center.y - scale * .31f;
        }

        public Rect Box(float left, float top, float w, float h) =>
            new Rect(x + left * scale, y + top * scale, w * scale, h * scale);

        public Rect Row(int i) => Box(.702f, .142f + i * .113f, .51f, .103f);
    }

    private void Update()
    {
        if (!Director || Director.State == RaceState.Results || Director.State == RaceState.Menu) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) Resume();
            else Pause();
            return;
        }
        // IMGUI emulates a single mouse. Accept a second thumb while steering
        // and require a fresh press and release on the same action to leave.
        Layout layout = new Layout(Screen.safeArea);
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y);
            if (!IsPaused)
            {
                if (touch.phase == TouchPhase.Began && PauseButton().Contains(point))
                {
                    Pause();
                    return;
                }
                continue;
            }
            if (pressed < 0 && touch.phase == TouchPhase.Began)
            {
                for (int row = 0; row < Options.Length; row++)
                    if (layout.Row(row).Contains(point))
                    {
                        pressed = row;
                        finger = touch.fingerId;
                        break;
                    }
            }
            if (pressed < 0 || touch.fingerId != finger) continue;
            if (touch.phase == TouchPhase.Canceled || !layout.Row(pressed).Contains(point))
                pressed = finger = -1;
            else if (touch.phase == TouchPhase.Ended)
            {
                Choose(pressed);
                return;
            }
        }
        if (Input.touchCount == 0) pressed = finger = -1;
    }

    private void OnApplicationPause(bool pausedBySystem)
    {
        if (!pausedBySystem) return;
        pressed = finger = -1;
        Pause();
    }

    private void OnDisable()
    {
        Resume();
    }

    public void Pause()
    {
        if (IsPaused || Director == null || Director.State == RaceState.Results ||
            Director.State == RaceState.Menu) return;
        IsPaused = true;
        Time.timeScale = 0f;
        int track = System.Array.IndexOf(CupProgression.TrackIds, Director.TrackId);
        course = track >= 0 ? CupProgression.TrackNames[track] : "PRACTICE TRACK";
        if (track >= 0 && !landscape) landscape = Resources.Load<Texture2D>("Garage/Track" + track);
        mode = Director.Mode == RaceMode.TimeTrial ? "TIME TRIAL" :
            Director.Mode == RaceMode.Cup ? "CUP 1   /   RACE " + Director.CupRaceNumber : "RACE FOR FUN";
        int ticks = Mathf.FloorToInt(Director.ElapsedRaceSeconds * 100);
        elapsed = $"{ticks / 6000:00}:{ticks / 100 % 60:00}.{ticks % 100:00}";
        var player = Director.Racers == null ? null :
            System.Array.Find(Director.Racers, r => r && r.IsPlayer);
        lap = (player ? Mathf.Min(player.LapsCompleted + 1, Director.TotalLaps) : 1) + " / " + Director.TotalLaps;
        place = Director.Mode == RaceMode.TimeTrial ? "SOLO" :
            Director.GetPlace(player) + " / " + Director.ActiveRacerCount;
    }

    public void Resume()
    {
        if (!IsPaused) return;
        pressed = finger = -1;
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

    private void Choose(int index)
    {
        if (index == 0) Resume();
        else if (index == 1) Restart();
        else if (index == 2)
        {
            MotionSettings.Reduced = !MotionSettings.Reduced;
            pressed = finger = -1;
        }
        else Home();
    }

    private static void Fill(Rect r, Color c, float rounding = 0f)
    {
        GUI.DrawTexture(r, Texture2D.whiteTexture, ScaleMode.StretchToFill, true,
            0f, c, 0f, rounding * r.height);
    }

    private static void Bars(Rect rect)
    {
        float d = rect.height;
        Fill(new Rect(rect.x + .30f*d, rect.y + .27f*d, .145f*d, .46f*d), Gold, .09f);
        Fill(new Rect(rect.x + .555f*d, rect.y + .27f*d, .145f*d, .46f*d), Gold, .09f);
    }

    private void Label(Rect r, string text, Color color, float size, TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        type.alignment = anchor;
        type.normal.textColor = color;
        type.fontSize = Mathf.RoundToInt(r.height * size);
        GUIContent content = new GUIContent(text);
        float width = type.CalcSize(content).x;
        if (width > r.width) type.fontSize = Mathf.Max(1, Mathf.FloorToInt(type.fontSize * r.width / width));
        GUI.Label(r, content, type);
    }

    private void OnGUI()
    {
        if (!Director || Director.State == RaceState.Results || Director.State == RaceState.Menu) return;
        GUI.depth = -100;
        if (!IsPaused)
        {
            Rect r = PauseButton();
            Fill(r, Ice, .3f);
            float edge = .044f * r.height;
            Fill(new Rect(r.x + edge, r.y + edge, r.width - edge * 2, r.height - edge * 2), Navy, .27f);
            Bars(r);
            if (Input.touchCount == 0 && GUI.Button(r, GUIContent.none, GUIStyle.none)) Pause();
            return;
        }

        if (type == null) type = new GUIStyle(GUIStyle.none) { font = GUI.skin.font, fontStyle = FontStyle.Bold };
        var l = new Layout(Screen.safeArea);
        Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(.015f, .04f, .11f, .69f));
        Fill(l.Box(0, .012f, 1.25f, .62f), new Color(0f, 0f, 0f, .46f), .064f);
        Fill(l.Box(0, 0, 1.25f, .62f), Tile, .064f);
        Fill(l.Box(.004f, .004f, 1.242f, .612f), Navy, .059f);
        Bars(l.Box(.018f, .019f, .116f, .116f));
        Label(l.Box(.125f, .019f, .44f, .116f), "PAUSED", Color.white, .59f, TextAnchor.MiddleLeft);
        Label(l.Box(.702f, .041f, .35f, .072f), mode, Ice, .39f, TextAnchor.MiddleLeft);
        for (int row = 0; row < 3; row++)
            for (int column = row % 2; column < 8; column += 2)
                Fill(l.Box(1.06f + column * .019f, .049f + row * .019f, .019f, .019f), Ice);

        // Track postcard, with separate solid fields so busy art never obscures text.
        Fill(l.Box(.038f, .154f, .626f, .312f), Tile, .065f);
        if (landscape) GUI.DrawTexture(l.Box(.038f, .154f, .626f, .223f), landscape, ScaleMode.ScaleAndCrop);
        Label(l.Box(.055f, .377f, .592f, .089f), course, Color.white, .4f);
        void Stat(float x, float w, string key, string value)
        {
            Label(l.Box(x, .48f, w, .043f), key, Ice, .55f);
            Label(l.Box(x, .518f, w, .064f), value, Color.white, .57f);
        }
        Stat(.038f, .18f, "LAP", lap);
        Stat(.218f, .18f, "PLACE", place);
        Stat(.398f, .266f, "TIME", elapsed);

        for (int i = 0; i < Options.Length; i++)
        {
            Rect r = l.Row(i);
            bool clicked = Input.touchCount == 0 && GUI.Button(r, GUIContent.none, GUIStyle.none);
            bool held = i == pressed || (GUIUtility.hotControl != 0 && r.Contains(Event.current.mousePosition));
            Rect shadow = r;
            shadow.y += .046f * r.height;
            Fill(shadow, i == 0 ? new Color32(189, 103, 21, 255) : new Color32(15, 34, 60, 255), .18f);
            if (held) r = shadow;
            bool reduced = MotionSettings.Reduced;
            bool selected = i == 2 && reduced;
            Fill(r, held ? Color.yellow : i == 0 ? Gold : selected ? Ice : Tile, .18f);
            string label = i == 2 ? (reduced ? "REDUCE MOTION   ON" : "REDUCE MOTION   OFF") : Options[i];
            Label(r, label, held || i == 0 || selected ? Navy : Color.white, i == 0 ? .39f : .295f);
            if (clicked)
            {
                Choose(i);
                return;
            }
        }
    }
}
