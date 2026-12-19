using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Keep the authored palette and shader variants on the imported model itself.
// No per-shot material allocation or shader lookup on the phone.
internal sealed class WeaponImport : AssetPostprocessor
{
    public override uint GetVersion() => 1;
    private void OnPostprocessModel(GameObject root)
    {
        if (!assetPath.StartsWith("Assets/Game/Resources/Weapons/")) return;
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            foreach (var material in renderer.sharedMaterials)
                if (material && material.name.StartsWith("W_")) ApplyPalette(material);
    }

    private void ApplyPalette(Material material)
    {
        string hex = material.name.Substring(2);
        if (!ColorUtility.TryParseHtmlString("#" + hex, out Color tint)) return;
        material.shader = Shader.Find("Standard");
        material.SetFloat("_Glossiness", 0.47f);
        if (hex == "35F2EF" || hex == "FFFCE9" || hex == "FFBC21")
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", tint * 0.34f);
        }
        if (assetPath.EndsWith("/Bubble.fbx") && hex == "2792EB")
        {
            tint.a = 0.31f;
            material.SetOverrideTag("RenderType", "Transparent");
            material.SetFloat("_Mode", 2f);
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.EnableKeyword("_ALPHABLEND_ON");
            material.renderQueue = (int)RenderQueue.Transparent;
        }
        material.color = tint;
    }
}
