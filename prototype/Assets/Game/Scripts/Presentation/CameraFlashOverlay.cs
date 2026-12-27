using UnityEngine;

/// <summary>Optical effects sit behind the HUD, minimap and touch controls.</summary>
public sealed class CameraFlashOverlay : MonoBehaviour
{
    public RaceDirector Director;
    public ItemHolder Item;
    private Texture2D glint, halo, dust;

    // Small shared masks keep the effect independent of screen resolution.
    private void Awake()
    {
        glint = Mask("Shutter glint", (x, y, r) =>
        {
            float cross = Mathf.Exp(-55f * Mathf.Abs(x * y)) * Mathf.Pow(1f - r, 1.6f);
            return Mathf.Max(cross * 1.7f, Mathf.Exp(-8f * r));
        });
        halo = Mask("Lens ring", (x, y, r) =>
            Mathf.Exp(-65f * Mathf.Abs(r - .74f)) + .24f * Mathf.Exp(-12f * Mathf.Abs(r - .72f)));
        dust = Mask("Talc veil", (x, y, r) =>
        {
            float grain = Mathf.PerlinNoise(4f + 3f*x, 5f + 3f*y) * .75f +
                          Mathf.PerlinNoise(18f + 13f*x, 20f + 13f*y) * .25f;
            return (1f - r*r) * Mathf.SmoothStep(.13f, 1f, grain);
        });
    }

    static Texture2D Mask(string label, System.Func<float,float,float,float> value)
    {
        const int n = 128;
        var texture = new Texture2D(n, n, TextureFormat.RGBA32, false)
            { name = label, wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[n*n];
        for (int j=0; j<n; j++)
        for (int i=0; i<n; i++)
        {
            float x = 2f * i / (n-1) - 1f, y = 2f * j / (n-1) - 1f;
            float r = Mathf.Sqrt(x*x + y*y);
            float alpha = r < 1f ? Mathf.Clamp01(value(x,y,r)) : 0f;
            pixels[j*n+i] = new Color32(255,255,255,(byte)(alpha*255f));
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private void OnDestroy()
    {
        Destroy(glint);
        Destroy(halo);
        Destroy(dust);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !Director ||
            Director.State != RaceState.Racing || !Item ||
            (Item.FlashRemaining <= 0f && Item.PowderFogRemaining <= 0f)) return;
        int depth = GUI.depth;
        Color color = GUI.color;
        GUI.depth = 100;
        float w = Screen.width, h = Screen.height;
        if (Item.PowderFogRemaining > 0f)
        {
            // Billows drift past the lens at different depths. Leave the road
            // partially legible and let the cloud disperse over its last two seconds.
            float opacity = Mathf.SmoothStep(0f, 1f, Item.PowderFogRemaining / 2f);
            GUI.color = new Color(1f, .95f, .88f, .57f * opacity);
            for (int i=0; i<6; i++)
            {
                float phase = i*2.4f + (MotionSettings.Reduced ? 0f : Time.time * (.8f + i*.14f));
                float x = w * (.1f + i*.16f + Mathf.Cos(phase)*.09f);
                float y = h * (.48f + .17f*Mathf.Sin(phase));
                GUI.DrawTexture(new Rect(x-w*.28f,y-h*.55f,w*.56f,h*1.1f), dust);
            }
        }
        if (Item.FlashRemaining > 0f) DrawFlash(w, h, Item.FlashRemaining);
        GUI.color = color;
        GUI.depth = depth;
    }

    private void DrawFlash(float w, float h, float remaining)
    {
        float age = 3.25f - remaining;
        GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(remaining / 3f));
        GUI.DrawTexture(new Rect(0f, 0f, w, h), Texture2D.whiteTexture);
        if (age >= 1.1f || MotionSettings.Reduced) return;

        float t = Mathf.Clamp01(age / .68f);
        float fade = 1f - t;
        Vector2 center = new Vector2(w * .5f, h * .46f);
        // One brief lens flare, followed by a split cyan/gold afterimage.
        float flare = Mathf.Pow(fade, 6f);
        Stamp(glint, center, h * 1.45f, h * 1.45f, new Color(.8f,.94f,1f,flare));
        Stamp(glint, center, w * .86f, h * .09f, new Color(1f,.95f,.72f,flare));
        float ring = h * (.12f + 1.35f * (1f - fade*fade));
        Stamp(halo, center, ring, ring, new Color(.31f,.8f,1f,.67f*fade));
        Stamp(halo, center, ring*.93f, ring*.93f, new Color(1f,.64f,.23f,.55f*fade));

        var matrix = GUI.matrix;
        for (int i=0; i<18; i++)
        {
            float life = age / (.64f + .11f * (i%5));
            if (life >= 1f) continue;
            float angle = 2.39996f*i;
            Vector2 radial = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            float reach = (.31f + .085f * (i%4)) * (1f - (1f-life)*(1f-life));
            Vector2 p = center + Vector2.Scale(radial, new Vector2(w*.94f,h)) * reach;
            p.y += life*life*h*.12f;
            float size = h * (.065f + .034f*(i%3)) * (1f - life*.62f);
            Color tint = i%3 == 0 ? new Color(.55f,.92f,1f) : new Color(1f,.84f,.44f);
            tint.a = Mathf.Sin(Mathf.PI * life);
            GUIUtility.RotateAroundPivot(i*31f + life*95f, p);
            Stamp(glint, p, size, size*1.4f, tint);
            GUI.matrix = matrix;
        }
    }

    static void Stamp(Texture texture, Vector2 p, float w, float h, Color tint)
    {
        GUI.color = tint;
        GUI.DrawTexture(new Rect(p.x-w*.5f,p.y-h*.5f,w,h), texture);
    }
}
