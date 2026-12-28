using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The sting crown and electrical trail are each a single draw. No dynamic
// lights or particle emitters; collision and pickups use the original sphere.
internal static class StingWake
{
    static Mesh crown;
    static readonly Material[] paints = new Material[2];

    public static void Mount(Transform shot, bool powered)
    {
        var mat = paints[powered ? 1 : 0];
        if (!mat)
        {
            var shader = Resources.Load<Shader>("StingWake");
            if (!shader) return;
            mat = paints[powered ? 1 : 0] = new Material(shader);
            mat.SetFloat("_Gold", powered ? 1 : 0);
        }
        var fin = new GameObject("Sting crown");
        fin.transform.SetParent(shot,false);
        fin.transform.localScale = new Vector3(1,.9f/.55f,1);
        if (!crown) crown=MakeCrown();
        fin.AddComponent<MeshFilter>().sharedMesh = crown;
        var renderer=fin.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=mat;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        var wake = shot.gameObject.AddComponent<TrailRenderer>();
        wake.sharedMaterial=mat;
        wake.minVertexDistance=.12f;
        wake.time=MotionSettings.Reduced ? .057f : powered ? .22f : .16f;
        wake.startWidth=powered ? 1.7f : 1.32f;
        wake.endWidth=.15f;
        wake.numCornerVertices=2;
        wake.shadowCastingMode=ShadowCastingMode.Off;
        wake.receiveShadows=false;
        wake.textureMode=LineTextureMode.Stretch;
    }

    private static Mesh MakeCrown()
    {
        // Six tapered forks wrap around the bell. Negative UV separates
        // the energized edges from the speed trail in the shared shader.
        var vertices = new List<Vector3>();
        var uv = new List<Vector2>();
        var triangles = new List<int>();
        for (int k=0; k<6; ++k)
        {
            float a=k*Mathf.PI/3f;
            Vector3 normal=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
            Vector3 side=Vector3.Cross(normal,Vector3.forward);
            int root=vertices.Count;
            void Pair(float r,float z,float twist,float width)
            {
                Vector3 center=normal*r+Vector3.forward*z+side*twist;
                vertices.Add(center-side*width);
                vertices.Add(center+side*width);
                uv.Add(new Vector2(-1,0));
                uv.Add(new Vector2(-1,1));
            }
            Pair(.41f,.48f,0,.016f);
            Pair(.76f,.16f,.07f,.105f);
            Pair(.89f,-.34f,-.025f,.096f);
            Pair(.73f,-.54f,.086f,.058f);
            Pair(1.08f,-1.49f,.16f,.006f);
            for (int j=root;j<root+8;j+=2)
            {
                triangles.Add(j); triangles.Add(j+1); triangles.Add(j+2);
                triangles.Add(j+2); triangles.Add(j+1); triangles.Add(j+3);
            }
        }
        var mesh=new Mesh{name="Sting forks"};
        mesh.SetVertices(vertices);
        mesh.SetUVs(0,uv);
        mesh.SetTriangles(triangles,0);
        mesh.UploadMeshData(true);
        return mesh;
    }
}
