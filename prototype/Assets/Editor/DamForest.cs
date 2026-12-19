using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static partial class PlayableRaceBootstrap
{
    // Each grove is one culled mesh. UVs sample a shared palette so tree
    // variation and darker branch undersides do not cost extra draw calls.
    private static void BuildAutumnForest(Transform root)
    {
        int[] swatches = {
            0x53362b,0x815034,0x123e3b,0x195449,0x26725b,0x63924e,
            0xa43524,0xd84a20,0xef7521,0xffac26,0xf9d45d,
            0x805435,0xb07b39,0xc49942,0x63545a,0x948079
        };
        const string palettePath = GeneratedFolder + "/DamGrovePalette.asset";
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(palettePath);
        if (!atlas)
        {
            atlas = new Texture2D(swatches.Length, 1, TextureFormat.RGBA32, false)
                { name = "Dam grove pigments", wrapMode = TextureWrapMode.Clamp };
            AssetDatabase.CreateAsset(atlas, palettePath);
        }
        for (int i = 0; i < swatches.Length; i++)
        {
            int c = swatches[i];
            atlas.SetPixel(i, 0, new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255));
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
            Ring(p,.047f*height,7,0,0,0,true);
            Ring(p+Vector3.up*(height*.23f),.029f*height,7,0,.55f,0,false);
            Ring(p+Vector3.up*(height*.74f),.011f*height,7,0,1,0,false);
            if (maple)
            {
                int shade = random.Next(6,9);
                for (int j=0; j<3; j++)
                {
                    Vector3 branch=Radial(j*2.094f+height)*(.153f*height);
                    Vector3 fork=p+Vector3.up*(height*.32f);
                    Ring(fork,.021f*height,5,0,.3f,0,true);
                    Ring(fork+branch+Vector3.up*(height*.29f),.009f*height,5,0,1,0,false);
                    Crown(p+branch+Vector3.up*(height*Range(.43f,.57f)),.174f*height,.36f*height,shade);
                }
                Crown(p+Vector3.up*(height*.57f),height*.21f,height*.43f,shade+1,10);
                return;
            }
            for (int j=0; j<4; j++)
            {
                float r = height*(.195f-j*.027f);
                float phase = height+j*.73f;
                Vector3 basePoint = p+Vector3.up*(height*(.20f+j*.15f));
                float tint = 2f + j*.31f + Range(0,.35f);
                Ring(basePoint,0,12,phase,tint,0,true);
                Ring(basePoint,r,12,phase,tint+.28f,.34f,false);
                Ring(basePoint+Vector3.up*(height*.13f),r*.54f,12,phase,tint+1,.18f,false);
                Ring(basePoint+Vector3.up*(height*.35f),0,12,phase,tint+1.3f,0,false);
            }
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
                        if(DamClear(point,h*(maple ? .34f : .2f)))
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
