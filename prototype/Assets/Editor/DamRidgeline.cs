using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static partial class PlayableRaceBootstrap
{
    static void BuildRidgeline(Transform root)
    {
        var verts=new List<Vector3>();
        var tris=new List<int>[5];
        for(int i=0;i<tris.Length;i++) tris[i]=new List<int>();
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int slot)
        {
            int k=verts.Count;
            verts.AddRange(new[]{a,b,c,d});
            tris[slot].AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
        }
        Vector3 Peak(int i,int layer,int band)
        {
            float t=Angle(i%180,180);
            float noise=Mathf.PerlinNoise(7+4*Mathf.Cos(t),layer*7+5+4*Mathf.Sin(t));
            float h=layer==0?14+noise*30:20+noise*61;
            float r=layer==0?154:207;
            float scale=band==0?0:band==1?.48f:band==2?.78f+.082f*Mathf.Sin(i*7):1;
            return Quaternion.Euler(0,t*Mathf.Rad2Deg,0)*new Vector3(0,-3+h*scale,r+scale*32+noise*18);
        }
        for(int layer=0;layer<2;layer++)
        for(int i=0;i<180;i++)
        for(int b=0;b<3;b++)
            Quad(Peak(i,layer,b),Peak(i,layer,b+1),Peak(i+1,layer,b+1),Peak(i+1,layer,b),
                layer==0?0:b==2?2:1);
        // Follow the actual road cross-sections, including launch ramps.
        for(int side=-1;side<=1;side+=2)
        for(int i=0;i<RoadSegments;i++)
        {
            Vector3 Edge(int n,float offset)
            {
                float a=Angle(n,RoadSegments);
                return Center(a)+Normal(a)*side*offset+Vector3.up*.057f;
            }
            float inner=RoadHalfWidth-.82f;
            Vector3 a=Edge(i,inner),b=Edge(i+1,inner),c=Edge(i+1,inner+.69f),d=Edge(i,inner+.69f);
            if(Vector3.Cross(b-a,c-a).y<0) Quad(d,c,b,a,3+i%2);
            else Quad(a,b,c,d,3+i%2);
        }
        const string path=GeneratedFolder+"/CopperRange.asset";
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if(!mesh){mesh=new Mesh{name="Copper range and curbs"};AssetDatabase.CreateAsset(mesh,path);}
        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.subMeshCount=5;
        for(int i=0;i<5;i++) mesh.SetTriangles(tris[i],i);
        mesh.RecalculateNormals();
        EditorUtility.SetDirty(mesh);
        var obj=new GameObject("Glacial skyline and kerbs");
        obj.transform.SetParent(root,false);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        obj.AddComponent<MeshRenderer>().sharedMaterials=new[]{
            MaterialAsset("Spruce range",new Color(.118f,.29f,.31f)),
            MaterialAsset("Granite blue",new Color(.3f,.403f,.55f)),
            MaterialAsset("Snow caps",new Color(.96f,.91f,.886f)),
            MaterialAsset("Enamel cream",new Color(.94f,.864f,.68f)),
            MaterialAsset("Enamel paprika",new Color(.79f,.211f,.085f))};
    }
}
