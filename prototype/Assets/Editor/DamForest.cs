using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static partial class PlayableRaceBootstrap
{
    [System.Serializable]
    private class CrownTemplate
    {
        public float[] points;
        public int[] indices;
    }

    [System.Serializable]
    private class CrownLibrary
    {
        public CrownTemplate[] trees;
    }

    // Each grove is one culled mesh. UVs sample a shared palette so tree
    // variation and darker branch undersides do not cost extra draw calls.
    private static void BuildAutumnForest(Transform root)
    {
        var source = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Game/Art/Grove/Crowns.json");
        var trees = JsonUtility.FromJson<CrownLibrary>(source.text).trees;
        int[] swatches = {
            0x53362b,0x815034,0x123e3b,0x195449,0x26725b,0x63924e,
            0xa43524,0xd84a20,0xef7521,0xffac26,0xf9d45d,
            0x805435,0xb07b39,0xc49942,0x63545a,0x948079
        };
        const string palettePath = GeneratedFolder + "/DamGrovePalette.asset";
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(palettePath);
        if (!atlas)
        {
            atlas = new Texture2D(swatches.Length, 16, TextureFormat.RGBA32, false)
                { name = "Dam grove pigments", wrapMode = TextureWrapMode.Clamp };
            AssetDatabase.CreateAsset(atlas, palettePath);
        }
        if (atlas.height != 16) atlas.Reinitialize(swatches.Length,16);
        for (int i = 0; i < swatches.Length; i++)
        {
            int c = swatches[i];
            Color color = new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
            // Horizontal axis selects pigment. Vertical axis stores the baked
            // sky visibility from Blender while retaining neutral bank colors.
            for (int row=0; row<16; row++)
            {
                float gain = .55f + row * .06f;
                atlas.SetPixel(i,row,new Color(color.r*gain,color.g*gain,color.b*gain));
            }
        }
        atlas.Apply();
        EditorUtility.SetDirty(atlas);
        var mat = MaterialAsset("Dam Autumn Grove", Color.white);
        mat.mainTexture = atlas;
        mat.SetFloat("_Glossiness", .04f);
        mat.SetFloat("_GlossyReflections", 0f);
        mat.SetFloat("_SpecularHighlights", 0f);
        mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
        mat.EnableKeyword("_GLOSSYREFLECTIONS_OFF");

        var random = new System.Random(2789);
        float Range(float lo, float hi) => Mathf.Lerp(lo, hi, (float)random.NextDouble());
        Vector3 Radial(float a) => new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
        var vertices = new List<Vector3>();
        var uv = new List<Vector2>();
        var faces = new List<int>();
        void Ring(Vector3 p, float radius, int count, float phase, float shade, float scallop, bool first)
        {
            int start = vertices.Count;
            for (int k = 0; k < count; k++)
            {
                float a = phase + k * Mathf.PI * 2 / count;
                float tooth = (k % 2) * scallop;
                float length = radius * (1 - tooth) * Range(.91f, 1f);
                vertices.Add(p + Radial(a) * length + Vector3.up * (tooth * radius * .54f));
                uv.Add(new Vector2((shade + .5f) / swatches.Length, .5f));
                if (first) continue;
                int b = start + k;
                int c = start + (k + 1) % count;
                faces.Add(b-count); faces.Add(c-count); faces.Add(b);
                faces.Add(b); faces.Add(c-count); faces.Add(c);
            }
        }
        void Crown(Vector3 p, float radius, float height, int shade, int sides = 8)
        {
            float a = Range(0,6);
            Ring(p,0,sides,a,shade,0,true);
            Ring(p + Vector3.up*(height*.26f),radius*.91f,sides,a,shade+.1f,.09f,false);
            Ring(p + Vector3.up*(height*.59f),radius,sides,a+.19f,shade+.62f,.08f,false);
            Ring(p + Vector3.up*(height*.89f),radius*.62f,sides,a,shade+1,.05f,false);
            Ring(p + Vector3.up*height,0,sides,a,shade+1,0,false);
        }
        void Tree(Vector3 p, float height, bool maple)
        {
            CrownTemplate tree=trees[(maple ? 2 : 0)+random.Next(2)];
            int start=vertices.Count;
            var rotation=Quaternion.Euler(0,Range(0,360),0);
            float hue=maple ? Range(-.23f,1.42f) : Range(-.13f,.42f);
            for(int i=0;i<tree.points.Length;i+=5)
            {
                float[] q=tree.points;
                vertices.Add(p+rotation*new Vector3(q[i],q[i+1],q[i+2])*height);
                float shade=q[i+3];
                if(shade>1f) shade=Mathf.Min(10,shade+hue);
                uv.Add(new Vector2((shade+.5f)/swatches.Length,q[i+4]));
            }
            foreach(int index in tree.indices) faces.Add(start+index);
        }

        for (int sector=0; sector<10; sector++)
        {
            vertices.Clear(); uv.Clear(); faces.Clear();
            for (int i=sector*16; i<(sector+1)*16; i++)
            {
                float t = i / 160f;
                if (t >= .33f && t <= .53f) continue;
                float angle=Angle(i,160);
                var middle=Center(angle);
                middle.y=0;
                for (int side=-1; side<=1; side+=2)
                {
                    var outward=Normal(angle)*side;
                    Vector3 edge=middle+outward*RoadHalfWidth;
                    if (t >= .845f && t <= .99f)
                    {
                        Vector3 skyline = edge + outward * Range(23f,29f);
                        if (DamClear(skyline,4.2f))
                            Tree(skyline,Range(14f,21f),false);
                        continue;
                    }
                    var bank=edge+outward*Range(6.5f,8.5f);
                    if (DamClear(bank,5.65f))
                        Crown(bank-Vector3.up*.85f,5.6f,Range(1.7f,3.95f),i%5==0?11:12,10);
                    for (int tier=0; tier<2; tier++)
                    {
                        if (tier==1 && i%2!=0) continue;
                        float h= Range(7.5f,14.5f)+tier*6f;
                        bool maple=tier==0 && Mathf.Sin(i*.33f+side)>-.18f;
                        var point=edge+outward*Range(6f+tier*10,10f+tier*13);
                        if(DamClear(point,h*(maple ? .37f : .22f)))
                            Tree(point-Vector3.up*.14f,h,maple);
                    }
                    for(int j=0;j<3;j++)
                    {
                        var bush=edge+outward*Range(1.9f,4.9f)+Radial(i+j*1.58f)*.96f;
                        float r=Range(.46f,1.35f);
                        if(!DamClear(bush,r)) continue;
                        int shade = (i+j)%6==0?14:(i+j)%4==0?8:4;
                        Crown(bush-Vector3.up*.22f,r,r*Range(.9f,1.55f),shade,6);
                    }
                }
            }
            if (vertices.Count == 0) continue;
            string path = GeneratedFolder + "/DamGrove" + sector + ".asset";
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (!mesh)
            {
                mesh = new Mesh { name = "Autumn grove " + sector };
                AssetDatabase.CreateAsset(mesh,path);
            }
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetUVs(0,uv);
            mesh.SetTriangles(faces,0);
            mesh.RecalculateNormals();
            EditorUtility.SetDirty(mesh);
            var group = new GameObject("Autumn grove " + sector);
            group.transform.SetParent(root,false);
            group.AddComponent<MeshFilter>().sharedMesh=mesh;
            group.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
    }
}
