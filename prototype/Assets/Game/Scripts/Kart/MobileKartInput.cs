using UnityEngine;

/// <summary>Auto-accelerating landscape controls, with touch and Editor keyboard input.</summary>
[RequireComponent(typeof(KartMotor))]
public sealed class MobileKartInput : MonoBehaviour
{
    public KartMotor Motor;
    public BoostReserve BoostReserve;
    public ItemHolder ItemHolder;
    public RaceDirector RaceDirector;
    public FollowKartCamera CameraRig;

    private const string SteeringKey = "Controls.UseJoystick";
    public static bool UseJoystick
    {
        get => PlayerPrefs.GetInt(SteeringKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(SteeringKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    private int? stickFinger;
    private Vector2 stickOffset;
    private const float StickTravel = 0.30f;
#if UNITY_EDITOR
    private bool mouseOnStick;
#endif

    private float steer;
    private float throttle;
    private float brake;
    private bool boostHeld;
    private bool jumpHeld;
    private bool reverseHeld;
    private bool rearFireWasHeld;
    private bool leftHeld;
    private bool rightHeld;
    private bool itemHeld;
    private GUIStyle buttonStyle;
    private GUIStyle captionStyle;
    private GUIStyle faceCaptionStyle;
    private Texture2D arrow, arrowPressed, ellipse, ellipsePressed;
    private Texture2D faceCircle;
    private Texture2D faceCirclePressed;

    // Exposed to the development HUD so a device screenshot shows whether
    // touch input reached the kart, independently of physics movement.
    public float ThrottleInput => throttle;
    public float BrakeInput => brake;
    public float SteerInput => steer;
    public int TouchCount { get; private set; }
    public bool RaceAllowsDrive => RaceDirector == null || RaceDirector.RaceActive;
    public bool LookBehindHeld { get; private set; }
    public bool RearFireHeld { get; private set; }

    private void Awake()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
        if (BoostReserve == null) BoostReserve = GetComponent<BoostReserve>();
        if (ItemHolder == null) ItemHolder = GetComponent<ItemHolder>();
        if (RaceDirector == null) RaceDirector = FindFirstObjectByType<RaceDirector>();
        if (CameraRig == null && Camera.main != null)
            CameraRig = Camera.main.GetComponent<FollowKartCamera>();
    }

    private void Update()
    {
        if (CameraRig == null && Camera.main != null)
            CameraRig = Camera.main.GetComponent<FollowKartCamera>();
        Rect left = LeftRect();
        Rect right = RightRect();
        // Rear fire is above steering; reverse sits with LOOK BACK on the right.
        Rect rearFireButton = RearFireRect();
        Rect reverseButton = ReverseRect();
        Rect brakeButton = BrakeRect();
        Rect jumpButton = JumpRect();
        Rect itemButton = FireRect();
        Rect boostButton = BoostRect();
        // LOOK BACK and REVERSE sit above the face buttons on the right.
        Rect lookButton = LookRect();

        // Steering reads current touches directly. IMGUI's mouse-style repeat
        // control can remain held after fingers swap during multi-touch play.
        bool leftDown = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool rightDown = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        bool brakeDown = Input.GetKey(KeyCode.S);
        bool reverseDown = Input.GetKey(KeyCode.DownArrow);
        bool boostDown = Input.GetKey(KeyCode.Space);
        bool jumpDown = Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift) ||
            Input.GetKey(KeyCode.JoystickButton0);
        bool itemDown = Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Q);
        bool itemPressed = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Q);
        bool lookDown = Input.GetKey(KeyCode.R);
        bool rearFireDown = Input.GetKey(KeyCode.F);
        bool rearFirePressed = Input.GetKeyDown(KeyCode.F);

        bool joystick = UseJoystick;
        Rect pad = StickRect();
        bool allowStick = joystick && Time.timeScale > 0f &&
            (RaceDirector == null || (RaceDirector.State != RaceState.Menu &&
                                      RaceDirector.State != RaceState.Results));
        stickOffset = Vector2.zero;
        TouchCount = Input.touchCount;
        // Capture by ID, not touch index. A second thumb can press any action
        // while the steering thumb moves outside the pad without firing.
        if (!allowStick || !IsFingerActive(stickFinger)) stickFinger = null;
        for (int i = 0; i < TouchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
            Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y);
            if (allowStick && !stickFinger.HasValue && touch.phase == TouchPhase.Began &&
                pad.Contains(point))
                stickFinger = touch.fingerId;
            if (stickFinger == touch.fingerId)
            {
                MoveStick(point, pad);
                continue;
            }
            if (touch.phase == TouchPhase.Began)
            {
                itemPressed |= InsideFireButton(itemButton, point);
                rearFirePressed |= InsideFireButton(rearFireButton, point);
            }
            leftDown |= !joystick && left.Contains(point);
            rightDown |= !joystick && right.Contains(point);
            brakeDown |= brakeButton.Contains(point);
            reverseDown |= reverseButton.Contains(point);
            boostDown |= boostButton.Contains(point);
            jumpDown |= jumpButton.Contains(point);
            itemDown |= InsideFireButton(itemButton, point);
            lookDown |= lookButton.Contains(point);
            rearFireDown |= InsideFireButton(rearFireButton, point);
        }
        // Unity can synthesize mouse state from iOS touches. Keep the mouse
        // fallback in the Editor only so a stale pointer cannot steer a phone.
#if UNITY_EDITOR
        Vector2 mouse = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
        if (!allowStick || TouchCount > 0 || !Input.GetMouseButton(0)) mouseOnStick = false;
        else if (Input.GetMouseButtonDown(0)) mouseOnStick = pad.Contains(mouse);
        if (mouseOnStick) MoveStick(mouse, pad);
        else if (Input.GetMouseButton(0) && Input.touchCount == 0)
        {
            Vector2 point = mouse;
            leftDown |= !joystick && left.Contains(point);
            rightDown |= !joystick && right.Contains(point);
            brakeDown |= brakeButton.Contains(point);
            reverseDown |= reverseButton.Contains(point);
            boostDown |= boostButton.Contains(point);
            jumpDown |= jumpButton.Contains(point);
            itemDown |= InsideFireButton(itemButton, point);
            lookDown |= lookButton.Contains(point);
            rearFireDown |= InsideFireButton(rearFireButton, point);
        }
        if (!mouseOnStick && Input.GetMouseButtonDown(0) && Input.touchCount == 0)
        {
            Vector2 point = new Vector2(Input.mousePosition.x,
                Screen.height - Input.mousePosition.y);
            itemPressed |= InsideFireButton(itemButton, point);
            rearFirePressed |= InsideFireButton(rearFireButton, point);
        }
#endif

        // Only a fresh press can spend an item. Crossing FIRE while dragging
        // from another control, holding through a shuffle, or resuming cannot.

        steer = (rightDown ? 1f : 0f) - (leftDown ? 1f : 0f);
        if (joystick && !leftDown && !rightDown)
            steer = Mathf.Sign(stickOffset.x) * Mathf.InverseLerp(0.09f, 1f, Mathf.Abs(stickOffset.x));
        leftHeld = leftDown;
        rightHeld = rightDown;
        itemHeld = itemDown;
        reverseHeld = RaceAllowsDrive && reverseDown;
        brake = RaceAllowsDrive && (brakeDown || reverseDown) ? 1f : 0f;
        throttle = RaceAllowsDrive && !brakeDown && !reverseDown ? 1f : 0f;
        if (boostDown && !boostHeld && Motor.Pace) Motor.Pace.TapBoost();
        boostHeld = boostDown;
        jumpHeld = jumpDown && RaceAllowsDrive && Time.timeScale > 0f;
        Motor.SetJumpHeld(jumpHeld);
        LookBehindHeld = lookDown && RaceAllowsDrive && Time.timeScale > 0f;
        bool canUseItem = Time.timeScale > 0f && RaceAllowsDrive && ItemHolder != null;
        RearFireHeld = rearFireDown && canUseItem && ItemHolder.CanFireBackward;
        if (CameraRig != null) CameraRig.LookBehind = LookBehindHeld;
        // Deploy on press, including rear traps. Waiting for finger-up could
        // silently discard a preview when iOS canceled a touch or changed
        // the touch set during a multi-touch race.
        bool rearFiredThisFrame = rearFirePressed && canUseItem &&
            ItemHolder.CanFireBackward;
        if (rearFiredThisFrame)
            ItemHolder.FireBackward();
        else if (itemPressed && canUseItem)
            ItemHolder.UseHeldItem();
        rearFireWasHeld = rearFireDown;
    }

    private bool IsFingerActive(int? id)
    {
        if (!id.HasValue) return false;
        for (int i = 0; i < TouchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.fingerId == id && touch.phase != TouchPhase.Ended &&
                touch.phase != TouchPhase.Canceled) return true;
        }
        return false;
    }

    private void MoveStick(Vector2 point, Rect pad)
    {
        // Ignore vertical drift for steering, even on a diagonal swipe.
        Vector2 delta = (point - pad.center) / (pad.width * StickTravel);
        float x = Mathf.Clamp(delta.x, -1f, 1f);
        float maxY = Mathf.Sqrt(1f - x * x);
        stickOffset = new Vector2(x, Mathf.Clamp(delta.y, -maxY, maxY));
    }

    private void OnDisable()
    {
        stickFinger = null;
        stickOffset = Vector2.zero;
        steer = 0f;
#if UNITY_EDITOR
        mouseOnStick = false;
#endif
        LookBehindHeld = false;
        RearFireHeld = false;
        rearFireWasHeld = false;
        leftHeld = false;
        rightHeld = false;
        itemHeld = false;
        jumpHeld = false;
        reverseHeld = boostHeld = false;
        if (Motor != null) Motor.SetJumpHeld(false);
        if (CameraRig != null) CameraRig.LookBehind = false;
    }

    private void OnDestroy()
    {
        Destroy(arrow);
        Destroy(arrowPressed);
        Destroy(ellipse);
        Destroy(ellipsePressed);
        if (faceCircle != null) Destroy(faceCircle);
        if (faceCirclePressed != null) Destroy(faceCirclePressed);
    }

    private void FixedUpdate()
    {
        // Post-finish route following owns the motor while the results panel
        // is up. Do not overwrite its commands with a stop command.
        if (RaceDirector != null && RaceDirector.State == RaceState.Results) return;
        if (RaceDirector != null && !RaceDirector.RaceActive)
        {
            Motor.SetCommand(0f, 0f, 0f, false);
            Motor.SetJumpHeld(false);
            return;
        }
        bool boosting = !Motor.TurboDisabled && !Motor.IsAirborne && !Motor.IsStunned && !Motor.IsSliding && Motor.DriftTurboLevel == 0 &&
            brake < 0.5f && boostHeld && BoostReserve != null &&
            BoostReserve.TrySpend(Time.fixedDeltaTime);
        Motor.SetCommand(steer, brake > 0f ? 0f : 1f, brake, boosting,
            reverseHeld);
    }

    private void OnGUI()
    {
        if (Time.timeScale == 0f ||
            (RaceDirector != null && (RaceDirector.State == RaceState.Results ||
                                      RaceDirector.State == RaceState.Menu))) return;
        EnsureControlArt();
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.037f));
        // Passive drawing keeps iOS touch polling authoritative during multi-touch.
        if (UseJoystick) DrawStick();
        else
        {
            DrawArrow(LeftRect(),leftHeld,true);
            DrawArrow(RightRect(),rightHeld,false);
        }
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.025f));
        if (RaceDirector == null || RaceDirector.Mode != RaceMode.TimeTrial)
        {
            DrawTextControl(RearFireRect(), "FIRE BACK", rearFireWasHeld,
                (ItemHolder != null && ItemHolder.CanFireBackward) || rearFireWasHeld);
        }
        DrawTextControl(LookRect(), "LOOK BACK", LookBehindHeld);
        DrawFaceControl(ReverseRect(), "REVERSE", reverseHeld);
        DrawFaceControl(JumpRect(), "JUMP\nSLIDE", jumpHeld);
        if (RaceDirector == null || RaceDirector.Mode != RaceMode.TimeTrial)
            DrawFaceControl(FireRect(), "FIRE", itemHeld);
        DrawFaceControl(BrakeRect(), "BRAKE", brake > 0f && !reverseHeld);
        DrawFaceControl(BoostRect(), Motor && Motor.TurboDisabled ? "LOCKED" : "BOOST", boostHeld && !Motor.TurboDisabled);
    }

    private static Rect StickRect()
    {
        Rect zone = ControlRect(0.03f, 0.635f, 0.25f, 0.35f);
        float side = Mathf.Min(zone.width, zone.height);
        return new Rect(zone.center.x - side * 0.5f, zone.center.y - side * 0.5f, side, side);
    }

    private void DrawStick()
    {
        Rect pad = StickRect();
        bool active = stickFinger.HasValue;
#if UNITY_EDITOR
        active |= mouseOnStick;
#endif
        GUI.DrawTexture(pad, faceCircle);
        captionStyle.fontSize = Mathf.RoundToInt(pad.width * 0.115f);
        Rect arrow = new Rect(pad.x + pad.width * 0.09f, pad.y, pad.width * 0.20f, pad.height);
        GUI.Label(arrow, "◀", captionStyle);
        arrow.x += pad.width * 0.62f;
        GUI.Label(arrow, "▶", captionStyle);
        float knob = pad.width * 0.40f;
        Vector2 center = pad.center + stickOffset * (pad.width * StickTravel);
        GUI.DrawTexture(new Rect(center.x - knob * 0.5f, center.y - knob * 0.5f, knob, knob),
            active ? faceCirclePressed : faceCircle);
    }

    private void DrawTextControl(Rect rect, string text, bool pressed, bool enabled = true)
    {
        Color beforeColor = GUI.color;
        if (!enabled) GUI.color = new Color(1f, 1f, 1f, 0.38f);
        GUI.DrawTexture(rect, pressed ? ellipsePressed : ellipse);
        captionStyle.fontSize = buttonStyle.fontSize;
        Color before = GUI.contentColor;
        GUI.contentColor = pressed ? new Color(0.12f, 0.15f, 0.17f) : Color.white;
        GUI.Label(rect, text, captionStyle);
        GUI.contentColor = before;
        GUI.color = beforeColor;
    }

    private void DrawFaceControl(Rect rect, string caption, bool pressed)
    {
        GUI.DrawTexture(rect, pressed ? faceCirclePressed : faceCircle);
        string[] lines = caption.Split('\n');
        float availableWidth = rect.width * 0.73f;
        int fontSize = Mathf.Max(15, Mathf.RoundToInt(rect.height *
            (lines.Length > 1 ? 0.18f : 0.23f)));
        faceCaptionStyle.fontSize = fontSize;
        // IMGUI otherwise wraps the last letter of REVERSE or BOOST into an
        // extra line on the iPhone 17. Fit the longest explicit line inside
        // the circle, leaving space around its rim.
        foreach (string line in lines)
        {
            while (fontSize > 15 &&
                   faceCaptionStyle.CalcSize(new GUIContent(line)).x > availableWidth)
            {
                fontSize--;
                faceCaptionStyle.fontSize = fontSize;
            }
        }
        Color beforeContent = GUI.contentColor;
        GUI.contentColor = pressed ? new Color(0.11f, 0.13f, 0.14f) : Color.white;
        GUI.Label(new Rect(rect.x + rect.width * 0.12f,
            rect.y + rect.height * 0.16f,
            rect.width * 0.76f, rect.height * 0.68f),
            caption, faceCaptionStyle);
        GUI.contentColor = beforeContent;
    }

    private void DrawArrow(Rect rect, bool held, bool left)
    {
        GUI.DrawTextureWithTexCoords(rect, held ? arrowPressed : arrow,
            left ? new Rect(1,0,-1,1) : new Rect(0,0,1,1));
    }

    // Bake the bevel and double chevrons once. Mirroring keeps the pair identical.
    private static Texture2D MakeKey(bool oval, bool held)
    {
        const int width=256, height=144;
        var result = new Texture2D(width,height,TextureFormat.RGBA32,false)
            { wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Bilinear };
        var pixels = new Color32[width*height];
        Color rim = held ? new Color32(255,247,159,255) : new Color32(98,219,253,235);
        Color ink = new Color32(9,23,48,255);
        for (int y=0;y<height;y++)
        for (int x=0;x<width;x++)
        {
            float u=(x+.5f)*2/width-1, v=(y+.5f)*2/height-1;
            float a=Mathf.Abs(u), b=Mathf.Abs(v);
            float d=oval ? Mathf.Sqrt(u*u+v*v) :
                Mathf.Max(Mathf.Max(a,b),a*.81f+b*.55f-.19f);
            Color c=held ? Color.Lerp(new Color32(255,160,15,250),rim,(v+1)*.42f) :
                Color.Lerp(new Color32(6,16,36,211),new Color32(30,75,109,222),(v+1)*.5f);
            if (d>.88f) c=d>.96f ? ink : rim;
            if (!oval && b<.51f)
            {
                float chevron=u+b*.66f;
                if (Mathf.Abs(chevron-.36f)<.124f) c=held?ink:Color.white;
                else if (Mathf.Abs(chevron+.02f)<.078f) c=held?ink:rim;
            }
            c.a*=Mathf.Clamp01((1-d)*53);
            pixels[y*width+x]=c;
        }
        result.SetPixels32(pixels);
        result.Apply(false,true);
        return result;
    }

    private void EnsureControlArt()
    {
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            buttonStyle.normal.textColor = Color.white;
            captionStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            captionStyle.normal.textColor = Color.white;
            faceCaptionStyle = new GUIStyle(captionStyle);
            faceCaptionStyle.wordWrap = false;
            faceCaptionStyle.clipping = TextClipping.Clip;
        }
        if (!arrow)
        {
            arrow=MakeKey(false,false);
            arrowPressed=MakeKey(false,true);
            ellipse=MakeKey(true,false);
            ellipsePressed=MakeKey(true,true);
        }
        if (faceCircle == null) faceCircle = CreateFaceCircle(false);
        if (faceCirclePressed == null) faceCirclePressed = CreateFaceCircle(true);
    }

    private static Texture2D CreateFaceCircle(bool pressed)
    {
        const int size = 128;
        Texture2D icon = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            name = pressed ? "Face Button Yellow Circle" : "Face Button Dark Circle"
        };
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float px = (x + 0.5f) * 2f / size - 1f;
            float py = (y + 0.5f) * 2f / size - 1f;
            float radius = Mathf.Sqrt(px * px + py * py);
            float alpha = Mathf.Clamp01((0.99f - radius) * 42f);
            bool rim = radius > 0.84f;
            Color fill = pressed
                ? (rim ? new Color(1f, 0.96f, 0.53f) :
                    new Color(1f, 0.79f, 0.22f))
                : (rim ? new Color(0.57f, 0.78f, 0.86f) :
                    new Color(0.08f, 0.14f, 0.20f, 0.84f));
            fill.a *= alpha;
            pixels[y * size + x] = fill;
        }
        icon.SetPixels(pixels);
        icon.Apply(false, true);
        return icon;
    }

    // The invisible corners of the texture are not part of either fire button.
    private static bool InsideFireButton(Rect rect, Vector2 point)
    {
        if (!rect.Contains(point)) return false;
        Vector2 delta = point - rect.center;
        float x = delta.x / rect.width;
        float y = delta.y / rect.height;
        return x*x + y*y <= .25f;
    }

    private static Rect LeftRect() => ControlRect(.025f,.68f,.158f,.244f);
    private static Rect RightRect() => ControlRect(.19f,.68f,.158f,.244f);
    private static Rect RearFireRect() => ControlRect(.036f,.51f,.238f,.11f);
    private static Rect LookRect() => ControlRect(.687f,.261f,.226f,.10f);
    private static Rect JumpRect() => FaceRect(0,-1);
    private static Rect FireRect() => FaceRect(0,0);
    private static Rect BrakeRect() => FaceRect(-1,0);
    private static Rect BoostRect() => FaceRect(1,0);
    private static Rect ReverseRect() => FaceRect(0,1);

    private static Rect FaceRect(int column, int row)
    {
        Rect safe = Screen.safeArea;
        float scale=Mathf.Min(safe.height,safe.width*.63f);
        float side = scale * (column==0 && row==0 ? .214f : .17f);
        float x=safe.xMin+safe.width*.8f+column*scale*.211f;
        float y=Screen.height-safe.yMax+safe.height*.673f+row*scale*.211f;
        return new Rect(x-side*.5f,y-side*.5f,side,side);
    }

    private static Rect ControlRect(float x, float y, float width, float height)
    {
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        return new Rect(safe.xMin + safe.width * x, top + safe.height * y,
                        safe.width * width, safe.height * height);
    }
}
