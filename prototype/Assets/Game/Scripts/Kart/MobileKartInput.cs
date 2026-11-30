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

    private float steer;
    private float throttle;
    private float brake;
    private bool boostHeld;
    private bool jumpHeld;
    private bool itemWasHeld;
    private bool itemPressAccepted;
    private int itemTouchFingerId = -1;
    private bool rearFireWasHeld;
    private bool leftHeld;
    private bool rightHeld;
    private bool itemHeld;
    private GUIStyle buttonStyle;
    private GUIStyle captionStyle;
    private GUIStyle faceSymbolStyle;
    private GUIStyle faceCaptionStyle;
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
        // This direct rear attack sits beneath the paired steering arrows.
        Rect rearFireButton = RearFireRect();
        Rect brakeButton = BrakeRect();
        Rect jumpButton = JumpRect();
        Rect itemButton = FireRect();
        Rect boostButton = BoostRect();
        // LOOK BACK sits above steering, clear of the road apex and top HUD.
        Rect lookButton = LookRect();

        // Steering reads current touches directly. IMGUI's mouse-style repeat
        // control can remain held after fingers swap during multi-touch play.
        bool leftDown = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool rightDown = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        bool brakeDown = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool boostDown = Input.GetKey(KeyCode.Space);
        bool jumpDown = Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift) ||
            Input.GetKey(KeyCode.JoystickButton0);
        bool itemDown = Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Q);
        bool lookDown = Input.GetKey(KeyCode.R);
        bool rearFireDown = Input.GetKey(KeyCode.F);
        bool itemTouchEnded = false;
        bool itemTouchCanceled = false;
        bool trackedItemTouchSeen = false;

        TouchCount = Input.touchCount;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.fingerId == itemTouchFingerId)
            {
                trackedItemTouchSeen = true;
                itemTouchEnded = touch.phase == TouchPhase.Ended;
                itemTouchCanceled = touch.phase == TouchPhase.Canceled;
            }
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
            Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y);
            leftDown |= left.Contains(point);
            rightDown |= right.Contains(point);
            brakeDown |= brakeButton.Contains(point);
            boostDown |= boostButton.Contains(point);
            jumpDown |= jumpButton.Contains(point);
            itemDown |= itemButton.Contains(point);
            lookDown |= lookButton.Contains(point);
            rearFireDown |= rearFireButton.Contains(point);
        }
        // The finger that began ITEM owns its release. This remains true if it
        // drifts outside the button or another finger lands over ITEM.
        if (itemTouchFingerId >= 0)
            itemDown = trackedItemTouchSeen && !itemTouchEnded && !itemTouchCanceled;

        // Unity can synthesize mouse state from iOS touches. Keep the mouse
        // fallback in the Editor only so a stale pointer cannot steer a phone.
#if UNITY_EDITOR
        if (Input.GetMouseButton(0) && Input.touchCount == 0)
        {
            Vector2 point = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
            leftDown |= left.Contains(point);
            rightDown |= right.Contains(point);
            brakeDown |= brakeButton.Contains(point);
            boostDown |= boostButton.Contains(point);
            jumpDown |= jumpButton.Contains(point);
            itemDown |= itemButton.Contains(point);
            lookDown |= lookButton.Contains(point);
            rearFireDown |= rearFireButton.Contains(point);
        }
#endif

        steer = (rightDown ? 1f : 0f) - (leftDown ? 1f : 0f);
        leftHeld = leftDown;
        rightHeld = rightDown;
        itemHeld = itemDown;
        brake = RaceAllowsDrive && brakeDown ? 1f : 0f;
        throttle = RaceAllowsDrive && !brakeDown ? 1f : 0f;
        boostHeld = boostDown;
        jumpHeld = jumpDown && RaceAllowsDrive && Time.timeScale > 0f;
        Motor.SetJumpHeld(jumpHeld);
        LookBehindHeld = lookDown && RaceAllowsDrive && Time.timeScale > 0f;
        bool canUseItem = Time.timeScale > 0f && RaceAllowsDrive && ItemHolder != null;
        RearFireHeld = rearFireDown && canUseItem && ItemHolder.CanFireBackward;
        if (CameraRig != null) CameraRig.LookBehind = LookBehindHeld;
        // Handle finger-up before other race-state checks. The finish gate can
        // switch RaceActive off on the same frame the player releases a trap.
        if (itemTouchCanceled && itemPressAccepted && Time.timeScale <= 0f)
        {
            ItemHolder.CancelItemUse();
            itemPressAccepted = false;
        }
        else if (!itemDown && itemWasHeld && itemPressAccepted)
        {
            ItemHolder.EndItemUse();
            itemPressAccepted = false;
        }
        if (itemTouchEnded || itemTouchCanceled ||
            (itemTouchFingerId >= 0 && !trackedItemTouchSeen))
            itemTouchFingerId = -1;
        if (Time.timeScale <= 0f && itemPressAccepted)
        {
            ItemHolder.CancelItemUse();
            itemPressAccepted = false;
        }
        // FIRE BACK is its own action. A held rear preview is deployed now;
        // an eligible projectile or rear hazard fires directly on press.
        bool rearFiredThisFrame = RearFireHeld && !rearFireWasHeld;
        if (rearFiredThisFrame)
        {
            ItemHolder.FireBackward();
            itemPressAccepted = false;
        }
        if (itemDown && !itemWasHeld && canUseItem)
        {
            if (!rearFiredThisFrame)
            {
                ItemHolder.BeginItemUse();
                itemPressAccepted = true;
            }
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
                Vector2 point = new Vector2(touch.position.x,
                    Screen.height - touch.position.y);
                if (!itemButton.Contains(point)) continue;
                itemTouchFingerId = touch.fingerId;
                break;
            }
        }
        itemWasHeld = itemDown;
        rearFireWasHeld = rearFireDown;
    }

    private void OnDisable()
    {
        LookBehindHeld = false;
        RearFireHeld = false;
        rearFireWasHeld = false;
        itemWasHeld = false;
        itemTouchFingerId = -1;
        leftHeld = false;
        rightHeld = false;
        itemHeld = false;
        jumpHeld = false;
        if (Motor != null) Motor.SetJumpHeld(false);
        if (itemPressAccepted && ItemHolder != null) ItemHolder.CancelItemUse();
        itemPressAccepted = false;
        if (CameraRig != null) CameraRig.LookBehind = false;
    }

    private void OnDestroy()
    {
        if (faceCircle != null) Destroy(faceCircle);
        if (faceCirclePressed != null) Destroy(faceCirclePressed);
    }

    private void FixedUpdate()
    {
        if (RaceDirector != null && !RaceDirector.RaceActive)
        {
            Motor.SetCommand(0f, 0f, 0f, false);
            Motor.SetJumpHeld(false);
            return;
        }
        bool boosting = brake < 0.5f && boostHeld && BoostReserve != null &&
            BoostReserve.TrySpend(Time.fixedDeltaTime);
        Motor.SetCommand(steer, brake > 0f ? 0f : 1f, brake, boosting);
    }

    private void OnGUI()
    {
        if (Time.timeScale == 0f ||
            (RaceDirector != null && (RaceDirector.State == RaceState.Results ||
                                      RaceDirector.State == RaceState.Menu))) return;
        EnsureControlArt();
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.037f));
        // Passive drawing keeps iOS touch polling authoritative during multi-touch.
        DrawTextControl(LeftRect(), "◀", leftHeld);
        DrawTextControl(RightRect(), "▶", rightHeld);
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.025f));
        DrawTextControl(LookRect(), "LOOK BACK", LookBehindHeld);
        if (RaceDirector == null || RaceDirector.Mode != RaceMode.TimeTrial)
        {
            DrawTextControl(RearFireRect(), "▼  FIRE BACK", rearFireWasHeld,
                (ItemHolder != null && ItemHolder.CanFireBackward) || rearFireWasHeld);
        }
        DrawFaceControl(JumpRect(), "△", "JUMP / SLIDE", jumpHeld,
            new Color(0.50f, 0.96f, 0.63f));
        if (RaceDirector == null || RaceDirector.Mode != RaceMode.TimeTrial)
            DrawFaceControl(FireRect(), "×", "FIRE", itemHeld,
                new Color(0.48f, 0.77f, 1f));
        DrawFaceControl(BrakeRect(), "□", "BRAKE / REV", brake > 0f,
            new Color(0.95f, 0.65f, 1f));
        DrawFaceControl(BoostRect(), "○", "BOOST", boostHeld,
            new Color(1f, 0.58f, 0.51f));
    }

    private void DrawTextControl(Rect rect, string text, bool pressed, bool enabled = true)
    {
        Color beforeColor = GUI.color;
        if (!enabled) GUI.color = new Color(1f, 1f, 1f, 0.38f);
        DrawControlBackground(rect, pressed);
        captionStyle.fontSize = buttonStyle.fontSize;
        Color before = GUI.contentColor;
        GUI.contentColor = pressed ? new Color(0.12f, 0.15f, 0.17f) : Color.white;
        GUI.Label(rect, text, captionStyle);
        GUI.contentColor = before;
        GUI.color = beforeColor;
    }

    private void DrawFaceControl(Rect rect, string symbol, string caption,
        bool pressed, Color symbolColor)
    {
        GUI.DrawTexture(rect, pressed ? faceCirclePressed : faceCircle);
        faceSymbolStyle.fontSize = Mathf.RoundToInt(rect.height * 0.47f);
        faceCaptionStyle.fontSize = Mathf.Max(12, Mathf.RoundToInt(rect.height * 0.13f));
        Color beforeContent = GUI.contentColor;
        GUI.contentColor = pressed ? new Color(0.11f, 0.13f, 0.14f) : symbolColor;
        GUI.Label(new Rect(rect.x, rect.y + rect.height * 0.06f,
            rect.width, rect.height * 0.65f), symbol, faceSymbolStyle);
        GUI.contentColor = pressed ? new Color(0.11f, 0.13f, 0.14f) : Color.white;
        GUI.Label(new Rect(rect.x + 3f, rect.y + rect.height * 0.67f,
            rect.width - 6f, rect.height * 0.20f), caption, faceCaptionStyle);
        GUI.contentColor = beforeContent;
    }

    private void DrawControlBackground(Rect rect, bool pressed)
    {
        GUI.Box(rect, GUIContent.none, buttonStyle);
        if (!pressed) return;
        Color before = GUI.color;
        GUI.color = new Color(1f, 0.82f, 0.24f, 0.80f);
        GUI.DrawTexture(new Rect(rect.x + 2f, rect.y + 2f,
            rect.width - 4f, rect.height - 4f), Texture2D.whiteTexture);
        GUI.color = before;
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
            faceSymbolStyle = new GUIStyle(captionStyle);
            faceCaptionStyle = new GUIStyle(captionStyle);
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

    private static Rect LeftRect() => ControlRect(0.03f, 0.72f, 0.12f, 0.12f);
    private static Rect RightRect() => ControlRect(0.16f, 0.72f, 0.12f, 0.12f);
    private static Rect LookRect() => ControlRect(0.03f, 0.60f, 0.25f, 0.09f);
    private static Rect RearFireRect() => ControlRect(0.03f, 0.86f, 0.25f, 0.09f);
    private static Rect JumpRect() => FaceRect(0.79f, 0.605f);
    private static Rect FireRect() => FaceRect(0.79f, 0.915f);
    private static Rect BrakeRect() => FaceRect(0.70f, 0.76f);
    private static Rect BoostRect() => FaceRect(0.88f, 0.76f);

    private static Rect FaceRect(float centerX, float centerY)
    {
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        float side = Mathf.Min(safe.width * 0.075f, safe.height * 0.15f);
        return new Rect(safe.xMin + safe.width * centerX - side * 0.5f,
            top + safe.height * centerY - side * 0.5f, side, side);
    }

    private static Rect ControlRect(float x, float y, float width, float height)
    {
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        return new Rect(safe.xMin + safe.width * x, top + safe.height * y,
                        safe.width * width, safe.height * height);
    }
}
