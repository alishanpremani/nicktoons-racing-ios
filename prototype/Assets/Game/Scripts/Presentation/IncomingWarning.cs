using UnityEngine;

// A single compact warning for the soonest threat, above the driver's helmet.
// Bearing is kart-relative, so REAR stays REAR while holding Look Back.
public sealed class IncomingWarning : MonoBehaviour
{
    private RaceHud hud;
    private Rigidbody body;
    private ProjectileThreat danger;
    private GUIStyle label;
    private Texture2D coconut, jelly, bubble, toast;
    private bool visible;
    private bool Racing => hud && hud.isActiveAndEnabled && hud.Director &&
        hud.Director.RaceActive && hud.Player && !hud.Player.Finished && Time.timeScale > 0f;

    private void Start()
    {
        hud = GetComponent<RaceHud>();
        if (!hud || !hud.Player) return;
        body = hud.Player.GetComponent<Rigidbody>();
        coconut = Resources.Load<Texture2D>("ItemIcons/Coconut");
        jelly = Resources.Load<Texture2D>("ItemIcons/Jellyfish");
        bubble = Resources.Load<Texture2D>("ItemIcons/Bubble");
        toast = Resources.Load<Texture2D>("ItemIcons/Crouton");
    }

    private void LateUpdate()
    {
        visible = Racing && ProjectileThreat.TryFind(hud.Item, body, out danger);
    }

    private void OnGUI()
    {
        if (!visible || !Racing || Event.current.type != EventType.Repaint) return;
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label) {
                alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold,
                padding = new RectOffset(), clipping = TextClipping.Clip
            };
            label.normal.textColor = Color.white;
        }
        var bearing = hud.Player.transform.InverseTransformDirection(danger.Direction);
        string direction = Mathf.Abs(bearing.x) > Mathf.Abs(bearing.z) ?
            (bearing.x > 0f ? "RIGHT" : "LEFT") : (bearing.z > 0f ? "AHEAD" : "REAR");
        Texture2D icon = danger.Kind == HeldItemKind.Coconut ? coconut :
            danger.Kind == HeldItemKind.Jellyfish ? jelly : danger.Kind == HeldItemKind.Bubble ? bubble : toast;
        float h = Screen.height * .068f;
        float y = Screen.height * .508f;
        var panel = new Rect(Screen.safeArea.center.x - 2.25f*h, y - h*.5f, h*4.5f, h);
        float urgency = Mathf.InverseLerp(1.25f, .18f, danger.Seconds);
        Color edge = Color.Lerp(new Color32(255,205,66,255), new Color32(255,76,52,255), urgency);
        GUI.DrawTexture(panel, Texture2D.whiteTexture, ScaleMode.StretchToFill, true,
            0f, new Color32(13,24,47,238), 0f, h*.48f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture, ScaleMode.StretchToFill, true,
            0f, edge, h*(.035f + urgency*.025f), h*.48f);
        if (icon) GUI.DrawTexture(new Rect(panel.x + .1f*h,y-.43f*h,.86f*h,.86f*h),icon,ScaleMode.ScaleToFit);
        label.fontSize = Mathf.RoundToInt(h * .39f);
        GUI.Label(new Rect(panel.x + h,panel.y,h * 2.5f,h),direction,label);

        var pivot = new Vector2(panel.xMax - .64f*h,y);
        var matrix = GUI.matrix;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(bearing.x,bearing.z)*Mathf.Rad2Deg,pivot);
        // A rotating arrow and a word convey direction independently of color.
        for (int i=0; i<2; i++)
        {
            GUIUtility.RotateAroundPivot(i == 0 ? -45f : 90f,pivot);
            GUI.DrawTexture(new Rect(pivot.x - .055f*h,pivot.y - h*.28f,.11f*h,.39f*h),
                Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0f,edge,0f,.05f*h);
        }
        GUI.matrix = matrix;
    }
}
