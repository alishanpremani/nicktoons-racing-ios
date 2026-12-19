using System.IO;
using UnityEngine;
using UnityEditor;

// Temporary interchange for the offline comparison. Unity forward maps
// to Blender Y. The axis swap reverses triangle winding.
static class DamReview
{
    public static void Write(Camera camera)
    {
        using var w=new BinaryWriter(File.Create("Logs/DamReview.bin"));
        void V(Vector3 p){w.Write(p.x);w.Write(p.z);w.Write(p.y);}
        V(camera.transform.position);
        V(camera.transform.forward);
        w.Write(camera.fieldOfView);
        foreach(var f in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
        {
            var renderer=f.GetComponent<MeshRenderer>();
            var mesh=f.sharedMesh;
            if(!renderer || !renderer.enabled || !mesh) continue;
            var slots=renderer.sharedMaterials;
            var uv=mesh.uv;
            var v=mesh.vertices;
            var n=mesh.normals;
            var normal=f.transform.worldToLocalMatrix.transpose;
            w.Write(v.Length);
            for(int i=0;i<v.Length;i++)
            {
                V(f.transform.TransformPoint(v[i]));
                V(n.Length==v.Length?normal.MultiplyVector(n[i]).normalized:Vector3.up);
                w.Write(uv.Length==v.Length?uv[i].x:0f);
                w.Write(uv.Length==v.Length?uv[i].y:0f);
            }
            w.Write(mesh.subMeshCount);
            for(int i=0;i<mesh.subMeshCount;i++)
            {
                Material m=slots[Mathf.Min(slots.Length-1,i)];
                var color=m.color.linear;
                w.Write(color.r);w.Write(color.g);w.Write(color.b);
                w.Write(m.mainTextureScale.x);w.Write(m.mainTextureScale.y);
                var tex=m.mainTexture as Texture2D;
                string path=tex?Path.GetFullPath(AssetDatabase.GetAssetPath(tex)):"";
                if(tex && path.EndsWith("DamGrovePalette.asset"))
                {
                    path=Path.GetFullPath("Logs/Grove.png");
                    File.WriteAllBytes(path,tex.EncodeToPNG());
                }
                var bytes=System.Text.Encoding.UTF8.GetBytes(path);
                w.Write(bytes.Length);w.Write(bytes);
                var t=mesh.GetTriangles(i);
                w.Write(t.Length);
                foreach(int index in t) w.Write(index);
            }
        }
        w.Write(0);
    }
}
