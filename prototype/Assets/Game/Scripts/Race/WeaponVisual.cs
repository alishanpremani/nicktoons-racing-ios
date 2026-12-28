using UnityEngine;

// Authored weapons have unit bounds. Only animate the visual child, never
// the trigger or rigidbody carrying it.
public sealed class WeaponVisual : MonoBehaviour
{
    private static readonly GameObject[] Models = new GameObject[2 * ((int)HeldItemKind.TimeMachine + 1)];
    private HeldItemKind item;
    private float start;
    private float size;
    private float duration;
    private Vector3 origin;

    public static Transform Mount(Transform parent, HeldItemKind kind, float diameter,
        float height = 0f, float castSeconds = 0f, bool powered = false)
    {
        int index = (int)kind + (powered ? Models.Length / 2 : 0);
        if (Models[index] == null)
            Models[index] = Resources.Load<GameObject>((powered ? "Weapons/Gold/" : "Weapons/") + kind);
        if (Models[index] == null)
        {
            Debug.LogError("Missing deployment model for " + kind);
            return null;
        }
        Transform pivot = new GameObject(kind + " Visual").transform;
        pivot.SetParent(parent, false);
        pivot.localPosition = Vector3.up * height;
        pivot.localScale = Vector3.one * diameter;
        Transform model = Instantiate(Models[index], pivot, false).transform;
        model.localRotation = Quaternion.Euler(0f, 180f, 0f) * model.localRotation;
        if (castSeconds > 0f || kind == HeldItemKind.Bubble ||
            kind == HeldItemKind.Jellyfish || kind == HeldItemKind.Powder ||
            kind == HeldItemKind.Goooze || kind == HeldItemKind.Stumpy)
        {
            WeaponVisual motion = model.gameObject.AddComponent<WeaponVisual>();
            motion.item = kind;
            motion.start = Time.time;
            motion.size = diameter;
            motion.duration = castSeconds;
            motion.origin = pivot.localPosition;
        }
        return pivot;
    }

    private void Update()
    {
        float age = Time.time - start;
        Transform pivot = transform.parent;
        if (duration > 0f)
        {
            float t = Mathf.Clamp01(age / duration);
            float envelope = Mathf.SmoothStep(0f, 1f, t * 6f) *
                Mathf.SmoothStep(0f, 1f, (1f - t) * 4f);
            float lift = Mathf.Sin(t * Mathf.PI);
            pivot.localScale = Vector3.one * (size * envelope * (1f + 0.18f * lift));
            pivot.localPosition = origin + Vector3.up * (0.38f * lift);
            float turn = item == HeldItemKind.TimeMachine ? t * 360f : 0f;
            float roll = item == HeldItemKind.CameraFlash ?
                -15f * Mathf.Exp(-age * 7f) : Mathf.Sin(t * Mathf.PI * 2f) * 11f;
            pivot.localRotation = Quaternion.Euler(-12f, turn, roll);
            if (t >= 1f) Destroy(pivot.gameObject);
            return;
        }
        if (item == HeldItemKind.Stumpy || item == HeldItemKind.Powder)
        {
            float tilt = item == HeldItemKind.Powder ? 22f : 0f;
            pivot.localRotation = Quaternion.Euler(0f, 0f, tilt + Mathf.Sin(age * 13f) * 11f);
            pivot.localPosition = origin + Vector3.up * (0.09f * Mathf.Abs(Mathf.Sin(age * 8f)));
            return;
        }
        float pulse = Mathf.Sin(age * (item == HeldItemKind.Jellyfish ? 16f : 9f));
        float squash = pulse * (item == HeldItemKind.Bubble ? 0.055f : 0.12f);
        pivot.localScale = size * new Vector3(1f - 0.5f * squash, 1f + squash, 1f - 0.5f * squash);
        if (item == HeldItemKind.Jellyfish)
            pivot.localPosition = origin + Vector3.up * (0.11f * pulse);
    }
}
