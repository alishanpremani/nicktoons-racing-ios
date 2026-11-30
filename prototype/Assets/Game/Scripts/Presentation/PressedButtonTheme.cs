using UnityEngine;

/// <summary>Shared yellow pressed state for interactive IMGUI menu buttons.</summary>
public static class PressedButtonTheme
{
    private static Texture2D pressedTexture;

    public static void Apply(GUIStyle style)
    {
        if (style == null) return;
        if (pressedTexture == null)
        {
            pressedTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                name = "Pressed Button Yellow",
                filterMode = FilterMode.Point
            };
            pressedTexture.SetPixel(0, 0, new Color(1f, 0.82f, 0.24f));
            pressedTexture.Apply(false, true);
        }
        style.active.background = pressedTexture;
        style.onActive.background = pressedTexture;
        style.active.textColor = new Color(0.12f, 0.15f, 0.17f);
        style.onActive.textColor = style.active.textColor;
    }
}
