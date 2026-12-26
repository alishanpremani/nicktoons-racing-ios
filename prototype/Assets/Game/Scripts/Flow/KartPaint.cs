using UnityEngine;

/// <summary>Persistent two-tone paint. Keep shared scene materials untouched.</summary>
public static class KartPaint
{
    private const string Key = "kart.paint.";
    private static readonly (string name, Color body, Color trim)[] Finishes =
    {
        ("ORIGINAL", Color.clear, Color.clear),
        ("EMBER", new Color32(242,54,29,255), new Color32(255,198,47,255)),
        ("GLACIER", new Color32(33,212,235,255), new Color32(247,254,255,255)),
        ("ORCHID", new Color32(119,47,219,255), new Color32(255,113,198,255)),
        ("NIGHT", new Color32(36,39,53,255), new Color32(185,252,55,255))
    };

    public static int Count => Finishes.Length;
    public static string Label(int index) => Finishes[index].name;
    public static Color Primary(int index) => Finishes[index].body;
    public static Color Accent(int index) => Finishes[index].trim;

    public static int Load(int racerId) =>
        Mathf.Clamp(PlayerPrefs.GetInt(Key + racerId, 0), 0, Count - 1);

    public static void Save(int racerId, int index)
    {
        PlayerPrefs.SetInt(Key + racerId, index);
        PlayerPrefs.Save();
    }

    public static void Apply(Transform root, int index)
    {
        if (!root) return;
        var kart = root.Find("Kart Visual");
        if (!kart) return;
        var deck = kart.Find("Lagoon monocoque");
        var piping = kart.Find("Wave piping");
        if (!deck || !piping) return;
        var enamel = deck.GetComponent<MeshRenderer>().sharedMaterial;
        var trim = piping.GetComponent<MeshRenderer>().sharedMaterial;
        var block = new MaterialPropertyBlock();
        foreach (var part in kart.GetComponentsInChildren<MeshRenderer>(true))
        {
            // Some trims share their base material with lamps or the seat.
            if (part.name is "Headlamp" or "Lamp lens" or "Tail lamp" or "Seat" or "Wing lip") continue;
            bool body = part.sharedMaterial == enamel;
            if (!body && part.sharedMaterial != trim &&
                part.name is not ("Front splitter" or "Sunrise wing" or "Orange bonnet")) continue;
            if (index == 0)
            {
                part.SetPropertyBlock(null);
                continue;
            }
            part.GetPropertyBlock(block);
            block.SetColor("_Color", body ? Primary(index) : Accent(index));
            part.SetPropertyBlock(block);
        }
    }
}
