using UnityEngine;

/// <summary>Touch controls for a landscape iPhone, with keyboard controls in the Editor.</summary>
[RequireComponent(typeof(KartMotor))]
public sealed class MobileKartInput : MonoBehaviour
{
    public KartMotor Motor;
    public BoostReserve BoostReserve;
    public ItemHolder ItemHolder;
    public RaceDirector RaceDirector;

    private float steer;
    private float throttle;
    private float brake;
    private bool boostHeld;
    private bool itemWasHeld;
    private bool guiThrottleHeld;
    private bool guiBrakeHeld;
    private bool guiBoostHeld;
    private bool guiItemHeld;
    private GUIStyle buttonStyle;

    // Exposed to the development HUD so a device screenshot shows whether
    // touch input reached the kart, independently of physics movement.
    public float ThrottleInput => throttle;
    public float SteerInput => steer;
    public int TouchCount { get; private set; }
    public bool RaceAllowsDrive => RaceDirector == null || RaceDirector.RaceActive;

    private void Awake()
    {
        if (Motor == null) Motor = GetComponent<KartMotor>();
        if (BoostReserve == null) BoostReserve = GetComponent<BoostReserve>();
        if (ItemHolder == null) ItemHolder = GetComponent<ItemHolder>();
        if (RaceDirector == null) RaceDirector = FindFirstObjectByType<RaceDirector>();
    }

    private void Update()
    {
        Rect left = ControlRect(0.03f, 0.66f, 0.14f, 0.28f);
        Rect right = ControlRect(0.19f, 0.66f, 0.14f, 0.28f);
        Rect brakeButton = ControlRect(0.61f, 0.66f, 0.11f, 0.28f);
        Rect itemButton = ControlRect(0.49f, 0.66f, 0.10f, 0.28f);
        Rect throttleButton = ControlRect(0.74f, 0.66f, 0.12f, 0.28f);
        Rect boostButton = ControlRect(0.88f, 0.66f, 0.11f, 0.28f);

        // Steering reads current touches directly. IMGUI's mouse-style repeat
        // control can remain held after fingers swap during multi-touch play.
        bool leftDown = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool rightDown = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        bool throttleDown = guiThrottleHeld || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool brakeDown = guiBrakeHeld || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool boostDown = guiBoostHeld || Input.GetKey(KeyCode.Space);
        bool itemDown = guiItemHeld || Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Q);

        TouchCount = Input.touchCount;
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
            Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y);
            leftDown |= left.Contains(point);
            rightDown |= right.Contains(point);
            throttleDown |= throttleButton.Contains(point);
            brakeDown |= brakeButton.Contains(point);
            boostDown |= boostButton.Contains(point);
            itemDown |= itemButton.Contains(point);
        }

        // Unity can synthesize mouse state from iOS touches. Keep the mouse
        // fallback in the Editor only so a stale pointer cannot steer a phone.
#if UNITY_EDITOR
        if (Input.GetMouseButton(0) && Input.touchCount == 0)
        {
            Vector2 point = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
            leftDown |= left.Contains(point);
            rightDown |= right.Contains(point);
            throttleDown |= throttleButton.Contains(point);
            brakeDown |= brakeButton.Contains(point);
            boostDown |= boostButton.Contains(point);
            itemDown |= itemButton.Contains(point);
        }
#endif

        steer = (rightDown ? 1f : 0f) - (leftDown ? 1f : 0f);
        throttle = throttleDown ? 1f : 0f;
        brake = brakeDown ? 1f : 0f;
        boostHeld = boostDown;
        if (itemDown && !itemWasHeld && ItemHolder != null &&
            (RaceDirector == null || RaceDirector.RaceActive))
            ItemHolder.UseHeldItem();
        itemWasHeld = itemDown;
    }

    private void FixedUpdate()
    {
        if (RaceDirector != null && !RaceDirector.RaceActive)
        {
            Motor.SetCommand(0f, 0f, 0f, false);
            return;
        }
        bool boosting = boostHeld && BoostReserve != null &&
            BoostReserve.TrySpend(Time.fixedDeltaTime);
        Motor.SetCommand(steer, throttle, brake, boosting);
    }

    private void OnGUI()
    {
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.box);
            buttonStyle.alignment = TextAnchor.MiddleCenter;
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.normal.textColor = Color.white;
        }
        buttonStyle.fontSize = Mathf.Max(18, Mathf.RoundToInt(Screen.height * 0.055f));
        // Steering uses only current touch positions so it cannot latch after
        // a different finger takes over as the primary IMGUI pointer.
        GUI.Box(ControlRect(0.03f, 0.66f, 0.14f, 0.28f), "◀", buttonStyle);
        GUI.Box(ControlRect(0.19f, 0.66f, 0.14f, 0.28f), "▶", buttonStyle);
        guiItemHeld = DrawButton("ITEM", 0.49f, 0.66f, 0.10f, 0.28f);
        guiBrakeHeld = DrawButton("BRAKE", 0.61f, 0.66f, 0.11f, 0.28f);
        guiThrottleHeld = DrawButton(throttle > 0f ? "GO ✓" : "GO", 0.74f, 0.66f, 0.12f, 0.28f);
        guiBoostHeld = DrawButton("BOOST", 0.88f, 0.66f, 0.11f, 0.28f);
    }

    private bool DrawButton(string label, float x, float y, float width, float height)
    {
        return GUI.RepeatButton(ControlRect(x, y, width, height), label, buttonStyle);
    }

    private static Rect ControlRect(float x, float y, float width, float height)
    {
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        return new Rect(safe.xMin + safe.width * x, top + safe.height * y,
                        safe.width * width, safe.height * height);
    }
}
