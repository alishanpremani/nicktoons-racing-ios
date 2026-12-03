using UnityEngine;

/// <summary>Small north-up course trace with distinct player and rival markers.</summary>
public sealed class RaceMinimap
{
    private Transform[] route;
    private Texture2D rivalDot;
    private GUIStyle legendStyle;
    private float minX, maxX, minZ, maxZ;

    public void Dispose()
    {
        if (rivalDot != null) Object.Destroy(rivalDot);
        rivalDot = null;
    }

    public static Rect PanelRect(Rect safe, float top)
    {
        return new Rect(safe.xMin + safe.width * 0.022f,
            top + safe.height * 0.135f, safe.width * 0.155f,
            safe.height * 0.255f);
    }

    public void Draw(RaceDirector director, Rect safe, float top, int currentLap)
    {
        if (director == null || director.Racers == null || director.Racers.Length == 0)
            return;
        if (route == null || route.Length < 3) CacheRoute(director);
        if (route == null || route.Length < 3) return;
        EnsureArt();

        // The two existing top-left information bars end above this panel.
        Rect panel = PanelRect(safe, top);
        Color old = GUI.color;
        GUI.color = new Color(0.07f, 0.15f, 0.22f, 0.66f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = new Color(0.45f, 0.76f, 0.86f, 0.92f);
        DrawOutline(panel, 2f);
        GUI.color = old;

        float titleHeight = Mathf.Max(14f, panel.height * 0.13f);
        legendStyle.fontSize = Mathf.Clamp(Mathf.RoundToInt(panel.height * 0.095f), 12, 24);
        legendStyle.alignment = TextAnchor.MiddleLeft;
        legendStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(panel.x + 12f, panel.y + 2f,
            panel.width * 0.40f, titleHeight), "TRACK", legendStyle);
        legendStyle.alignment = TextAnchor.MiddleRight;
        legendStyle.normal.textColor = new Color(1f, 0.82f, 0.22f);
        GUI.Label(new Rect(panel.x + panel.width * 0.40f, panel.y + 2f,
            panel.width * 0.57f, titleHeight),
            "LAP " + currentLap + "/" + director.TotalLaps, legendStyle);
        Rect map = new Rect(panel.x + panel.width * 0.12f,
            panel.y + titleHeight + panel.height * 0.035f,
            panel.width * 0.76f, panel.height - titleHeight - panel.height * 0.12f);

        GUI.color = new Color(0.05f, 0.14f, 0.20f, 0.85f);
        for (int i = 0; i < route.Length; i++)
            DrawLine(ToMap(route[i].position, map),
                ToMap(route[(i + 1) % route.Length].position, map), 8f);
        GUI.color = new Color(0.87f, 0.94f, 0.99f, 0.97f);
        for (int i = 0; i < route.Length; i++)
            DrawLine(ToMap(route[i].position, map),
                ToMap(route[(i + 1) % route.Length].position, map), 3.5f);

        for (int i = 0; i < director.Racers.Length; i++)
        {
            RacerProgress racer = director.Racers[i];
            if (racer == null || !racer.gameObject.activeInHierarchy || racer.IsPlayer)
                continue;
            Vector2 position = ToMap(racer.transform.position, map);
            float diameter = Mathf.Clamp(panel.width * 0.044f, 9f, 16f);
            GUI.color = new Color(0.99f, 0.41f, 0.63f, 1f);
            GUI.DrawTexture(new Rect(position.x - diameter * 0.5f,
                position.y - diameter * 0.5f, diameter, diameter), rivalDot);
        }
        for (int i = 0; i < director.Racers.Length; i++)
        {
            RacerProgress racer = director.Racers[i];
            if (racer == null || !racer.IsPlayer) continue;
            Vector2 position = ToMap(racer.transform.position, map);
            float size = Mathf.Clamp(panel.width * 0.060f, 13f, 21f);
            DrawDiamond(position, size + 5f, new Color(0.08f, 0.13f, 0.18f));
            DrawDiamond(position, size, new Color(1f, 0.84f, 0.20f));
            break;
        }
        GUI.color = old;
    }

    private void CacheRoute(RaceDirector director)
    {
        if (director.Racers != null)
        {
            foreach (RacerProgress racer in director.Racers)
            {
                if (racer == null || racer.IsPlayer) continue;
                AIDriver ai = racer.GetComponent<AIDriver>();
                if (ai != null && ai.Waypoints != null && ai.Waypoints.Length >= 3)
                {
                    route = ai.Waypoints;
                    break;
                }
            }
        }
        if (route == null || route.Length < 3) route = director.Checkpoints;
        if (route == null || route.Length < 3) return;
        minX = minZ = float.PositiveInfinity;
        maxX = maxZ = float.NegativeInfinity;
        foreach (Transform point in route)
        {
            if (point == null) continue;
            Vector3 position = point.position;
            minX = Mathf.Min(minX, position.x);
            maxX = Mathf.Max(maxX, position.x);
            minZ = Mathf.Min(minZ, position.z);
            maxZ = Mathf.Max(maxZ, position.z);
        }
        if (float.IsInfinity(minX) || float.IsInfinity(minZ)) route = null;
    }

    private Vector2 ToMap(Vector3 position, Rect map)
    {
        float width = Mathf.Max(1f, maxX - minX);
        float height = Mathf.Max(1f, maxZ - minZ);
        float scale = Mathf.Min(map.width / width, map.height / height) * 0.90f;
        float centerX = (minX + maxX) * 0.5f;
        float centerZ = (minZ + maxZ) * 0.5f;
        return new Vector2(map.center.x + (position.x - centerX) * scale,
            map.center.y - (position.z - centerZ) * scale);
    }

    private static void DrawLine(Vector2 a, Vector2 b, float thickness)
    {
        Vector2 segment = b - a;
        if (segment.sqrMagnitude < 0.01f) return;
        Matrix4x4 before = GUI.matrix;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(segment.y, segment.x) * Mathf.Rad2Deg, a);
        GUI.DrawTexture(new Rect(a.x, a.y - thickness * 0.5f,
            segment.magnitude, thickness), Texture2D.whiteTexture);
        GUI.matrix = before;
    }

    private static void DrawOutline(Rect rect, float thickness)
    {
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, rect.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), Texture2D.whiteTexture);
    }

    private static void DrawDiamond(Vector2 center, float size, Color color)
    {
        Matrix4x4 before = GUI.matrix;
        Color old = GUI.color;
        GUI.color = color;
        GUIUtility.RotateAroundPivot(45f, center);
        GUI.DrawTexture(new Rect(center.x - size * 0.36f, center.y - size * 0.36f,
            size * 0.72f, size * 0.72f), Texture2D.whiteTexture);
        GUI.matrix = before;
        GUI.color = old;
    }

    private void EnsureArt()
    {
        if (legendStyle == null)
        {
            legendStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            legendStyle.normal.textColor = Color.white;
        }
        if (rivalDot != null) return;
        const int size = 24;
        rivalDot = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "Race Map Opponent Dot",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x + 0.5f - size * 0.5f;
            float dy = y + 0.5f - size * 0.5f;
            pixels[y * size + x] = dx * dx + dy * dy < 0.23f * size * size
                ? Color.white : Color.clear;
        }
        rivalDot.SetPixels(pixels);
        rivalDot.Apply(false, true);
    }
}
