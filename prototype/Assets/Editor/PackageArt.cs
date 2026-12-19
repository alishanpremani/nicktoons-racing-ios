using UnityEditor;
using UnityEngine;

public static partial class PlayableRaceBootstrap
{
    internal enum PackageStyle { Ribbon, Pulse, Cargo }

    internal static void InstallPackage(Transform parent,PackageStyle style)
    {
        var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Art/Pickups/"+style+".fbx");
        var art=Object.Instantiate(model,parent,false);
        var renderer=art.GetComponentInChildren<MeshRenderer>();
        var slots=renderer.sharedMaterials;
        for(int i=0;i<slots.Length;i++)
        {
            string name=slots[i].name;
            string hex=name.Replace("Pickup_","");
            if(!ColorUtility.TryParseHtmlString("#"+hex,out Color color))
                throw new System.InvalidOperationException("Missing package pigment "+name);
            var m=MaterialAsset(name,color);
            m.SetFloat("_Glossiness",.48f);
            if(hex=="59FFEE" || hex=="FFF8D0")
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor",color*.85f);
            }
            slots[i]=m;
        }
        renderer.sharedMaterials=slots;
    }
}
