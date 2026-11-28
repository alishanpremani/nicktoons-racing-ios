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
    private GUIStyle buttonStyle;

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

        bool leftDown = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        bool rightDown = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
        bool throttleDown = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool brakeDown = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool boostDown = Input.GetKey(KeyCode.Space);
        bool itemDown = Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Q);

        foreach (Touch touch in Input.touches)
        {
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
            Vector2 point = new Vector2(touch.position.x, Screen.height - touch.position.y);
            leftDown |= left.Contains(point);
            rightDown |= right.Contains(point);
            throttleDown |= throttleButton.Contains(point);
            brakeDown |= brakeButton.Contains(point);
            boostDown |= boostButton.Contains(point);
            itemDown |= itemButton.Contains(point);
        }

        // Useful when playing the scene with a mouse in Unity's Game view.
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
        DrawButton("◀", 0.03f, 0.66f, 0.14f, 0.28f);
        DrawButton("▶", 0.19f, 0.66f, 0.14f, 0.28f);
        DrawButton("ITEM", 0.49f, 0.66f, 0.10f, 0.28f);
        DrawButton("BRAKE", 0.61f, 0.66f, 0.11f, 0.28f);
        DrawButton("GO", 0.74f, 0.66f, 0.12f, 0.28f);
        DrawButton("BOOST", 0.88f, 0.66f, 0.11f, 0.28f);
    }

    private void DrawButton(string label, float x, float y, float width, float height)
    {
        GUI.Box(ControlRect(x, y, width, height), label, buttonStyle);
    }

    private static Rect ControlRect(float x, float y, float width, float height)
    {
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMax;
        return new Rect(safe.xMin + safe.width * x, top + safe.height * y,
                        safe.width * width, safe.height * height);
    }
}
