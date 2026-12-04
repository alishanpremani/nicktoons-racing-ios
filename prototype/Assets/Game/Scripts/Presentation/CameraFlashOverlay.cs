using UnityEngine;

/// <summary>Darkens only the 3D view; race controls and HUD draw above it.</summary>
public sealed class CameraFlashOverlay : MonoBehaviour
{
    public RaceDirector Director;
    public ItemHolder Item;

    private void OnGUI()
    {
        if (Director == null || Director.State != RaceState.Racing ||
            Item == null || Item.FlashRemaining <= 0f) return;

        // Unity draws lower GUI.depth values on top. The normal HUD and
        // controls use depth zero, so this layer covers the world behind them.
        int oldDepth = GUI.depth;
        Color oldColor = GUI.color;
        GUI.depth = 100;
        float remaining = Item.FlashRemaining;
        GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(remaining / 3f));
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height),
            Texture2D.whiteTexture);

        float age = 3.25f - remaining;
        if (age >= 0f && age < 0.55f)
        {
            float progress = age / 0.55f;
            float alpha = Mathf.Sin(progress * Mathf.PI) * 0.90f;
            float size = Mathf.Max(5f, Screen.height * 0.012f) *
                (1f - progress * 0.55f);
            Vector2 center = new Vector2(Screen.width * 0.5f,
                Screen.height * 0.47f);
            for (int i = 0; i < 12; i++)
            {
                float angle = i * Mathf.PI * 2f / 12f + 0.16f;
                float radius = Screen.height * (0.04f + progress * 0.13f);
                Vector2 point = center + new Vector2(Mathf.Cos(angle),
                    Mathf.Sin(angle)) * radius;
                GUI.color = new Color(1f, i % 3 == 0 ? 0.78f : 0.96f,
                    i % 3 == 0 ? 0.32f : 0.80f, alpha);
                GUI.DrawTexture(new Rect(point.x - size * 0.5f,
                    point.y - size * 0.5f, size * 0.45f, size * 1.6f),
                    Texture2D.whiteTexture);
            }
        }
        GUI.color = oldColor;
        GUI.depth = oldDepth;
    }
}
