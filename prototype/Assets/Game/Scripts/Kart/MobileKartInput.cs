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
    private bool rearFireWasHeld;
    private GUIStyle buttonStyle;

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
        Rect left = ControlRect(0.03f, 0.72f, 0.12f, 0.12f);
        Rect right = ControlRect(0.16f, 0.72f, 0.12f, 0.12f);
        // This is an item-direction modifier, not reverse throttle or camera.
        // It sits directly beneath the paired steering arrows.
        Rect rearFireButton = ControlRect(0.03f, 0.86f, 0.25f, 0.09f);
        Rect brakeButton = ControlRect(0.68f, 0.75f, 0.17f, 0.19f);
        Rect jumpButton = ControlRect(0.31f, 0.75f, 0.21f, 0.19f);
        Rect itemButton = ControlRect(0.55f, 0.75f, 0.11f, 0.19f);
        Rect boostButton = ControlRect(0.87f, 0.75f, 0.11f, 0.19f);
        // LOOK BACK sits above steering, clear of the road apex and top HUD.
        Rect lookButton = ControlRect(0.03f, 0.60f, 0.17f, 0.09f);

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

        TouchCount = Input.touchCount;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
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
        brake = RaceAllowsDrive && brakeDown ? 1f : 0f;
        throttle = RaceAllowsDrive && !brakeDown ? 1f : 0f;
        boostHeld = boostDown;
        jumpHeld = jumpDown && RaceAllowsDrive && Time.timeScale > 0f;
        Motor.SetJumpHeld(jumpHeld);
        LookBehindHeld = lookDown && RaceAllowsDrive && Time.timeScale > 0f;
        RearFireHeld = rearFireDown && RaceAllowsDrive && Time.timeScale > 0f;
        if (CameraRig != null) CameraRig.LookBehind = LookBehindHeld;
        bool canUseItem = Time.timeScale > 0f && RaceAllowsDrive && ItemHolder != null;
        if (!canUseItem && itemPressAccepted)
        {
            ItemHolder.CancelItemUse();
            itemPressAccepted = false;
        }
        if (itemDown && !itemWasHeld && canUseItem)
        {
            // Requiring the arrow to be held on the preceding frame means
            // tapping ITEM first never retroactively changes its direction.
            ItemHolder.BeginItemUse(RearFireHeld && rearFireWasHeld);
            itemPressAccepted = true;
        }
        if (!itemDown && itemWasHeld && itemPressAccepted)
        {
            ItemHolder.EndItemUse();
            itemPressAccepted = false;
        }
        itemWasHeld = itemDown;
        rearFireWasHeld = RearFireHeld;
    }

    private void OnDisable()
    {
        LookBehindHeld = false;
        RearFireHeld = false;
        rearFireWasHeld = false;
        itemWasHeld = false;
        jumpHeld = false;
        if (Motor != null) Motor.SetJumpHeld(false);
        if (itemPressAccepted && ItemHolder != null) ItemHolder.CancelItemUse();
        itemPressAccepted = false;
        if (CameraRig != null) CameraRig.LookBehind = false;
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
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.box);
            buttonStyle.alignment = TextAnchor.MiddleCenter;
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.normal.textColor = Color.white;
        }
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.037f));
        // Passive drawing keeps iOS touch polling authoritative during multi-touch.
        GUI.Box(ControlRect(0.03f, 0.72f, 0.12f, 0.12f), "◀", buttonStyle);
        GUI.Box(ControlRect(0.16f, 0.72f, 0.12f, 0.12f), "▶", buttonStyle);
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.025f));
        GUI.Box(ControlRect(0.03f, 0.60f, 0.17f, 0.09f), "LOOK BACK", buttonStyle);
        if (RaceDirector == null || RaceDirector.Mode != RaceMode.TimeTrial)
        {
            Color previousColor = GUI.color;
            bool canAimBackward = ItemHolder != null &&
                (ItemHolder.HeldItem == HeldItemKind.Coconut ||
                 ItemHolder.HeldItem == HeldItemKind.Bubble);
            GUI.color = !canAimBackward ? new Color(0.48f, 0.48f, 0.48f) :
                RearFireHeld ? new Color(0.55f, 0.9f, 1f) : previousColor;
            GUI.Box(ControlRect(0.03f, 0.86f, 0.25f, 0.09f), "▼  FIRE BACK", buttonStyle);
            GUI.color = previousColor;
        }
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.035f));
        GUI.Box(ControlRect(0.31f, 0.75f, 0.21f, 0.19f),
            jumpHeld ? "SLIDE" : "JUMP\nSLIDE", buttonStyle);
        if (RaceDirector == null || RaceDirector.Mode != RaceMode.TimeTrial)
            GUI.Box(ControlRect(0.55f, 0.75f, 0.11f, 0.19f), "ITEM", buttonStyle);
        GUI.Box(ControlRect(0.68f, 0.75f, 0.17f, 0.19f), "BRAKE\nREVERSE", buttonStyle);
        GUI.Box(ControlRect(0.87f, 0.75f, 0.11f, 0.19f), "BOOST", buttonStyle);
    }

    private static Rect ControlRect(float x, float y, float width, float height)
    {
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        return new Rect(safe.xMin + safe.width * x, top + safe.height * y,
                        safe.width * width, safe.height * height);
    }
}
