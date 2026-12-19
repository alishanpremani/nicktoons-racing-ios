using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;

public static partial class PlayableRaceBootstrap
{
    private sealed class ReefForm
    {
        public Vector3[] points;
        public Color32[] colors;
        public int[] triangles;
        public float radius;

        public ReefForm(BinaryReader r)
        {
            points=new Vector3[r.ReadInt32()];
            colors=new Color32[points.Length];
            triangles=new int[r.ReadInt32()];
            for(int i=0;i<points.Length;i++)
            {
                var v=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                points[i]=v;
                radius=Mathf.Max(radius,new Vector2(v.x,v.z).magnitude);
                colors[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),255);
            }
            for(int i=0;i<triangles.Length;i++) triangles[i]=r.ReadInt32();
        }
    }

    private static void BuildReefStudio()
    {
        const string art="Assets/Game/Art/Reef/";
        var forms=new ReefForm[7];
        using(var reader=new BinaryReader(File.OpenRead(art+"Reef.bytes")))
            for(int i=0;i<forms.Length;i++) forms[i]=new ReefForm(reader);

        var mat=MaterialAsset("Reef pigments",Color.white);
        mat.shader=AssetDatabase.LoadAssetAtPath<Shader>(art+"Reef.shader");
        EditorUtility.SetDirty(mat);
        var root=new GameObject("Drift gardens");
        var random=new System.Random(3766);
        float Range(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
        var positions=new List<Vector3>();
        var colors=new List<Color32>();
        var motion=new List<Vector2>();
        var indices=new List<int>();
        void Place(int id,Vector3 point,float size)
        {
            var form=forms[id];
            bool bell=id>=5;
            // DamClear samples the currently selected spline. Allow for the
            // maximum lateral excursion of a swaying tip on top of the mesh.
            if(!DamClear(point,form.radius*size+.24f)) return;
            int start=positions.Count;
            Quaternion spin=Quaternion.Euler(0,Range(0,360),0);
            float phase=Range(0,6.28f);
            for(int i=0;i<form.points.Length;i++)
            {
                Vector3 v=form.points[i];
                positions.Add(point+spin*v*size);
                colors.Add(form.colors[i]);
                motion.Add(new Vector2(bell?-1f:Mathf.Clamp01(v.y)*(id<3?.24f:1f),phase));
            }
            foreach(int index in form.triangles) indices.Add(start+index);
        }
        for(int sector=0;sector<12;sector++)
        {
            positions.Clear(); colors.Clear(); motion.Clear(); indices.Clear();
            for(int i=sector*8;i<sector*8+8;i++)
            {
                float t=i/96f;
                float angle=Angle(i,96);
                bool cave=t>=.335f && t<.518f;
                bool town=t>=.783f;
                Vector3 middle=Center(angle);
                middle.y=0;
                for(int s=-1;s<=1;s+=2)
                {
                    Vector3 lateral=Normal(angle)*s;
                    if(!town || i%2==0)
                    {
                        var position=middle+lateral*(RoadHalfWidth+(town?1.88f:cave?2.19f:Range(3.55f,5.72f)));
                        Place(cave?2:(i+sector+(s<0?1:0))%3,position,town?2.55f:cave?3.2f:Range(4,8.6f));
                    }
                    if(!town && (i+s+1)%3==0)
                        Place(cave?4:3,middle+lateral*(RoadHalfWidth+2.58f)+Tangent(angle)*2.32f,3.44f);
                    if(!cave && !town && (i+(s==1?3:0))%8==0)
                    {
                        var anchor=middle+lateral*Range(20,27)+Vector3.up*Range(10,15);
                        Place(i%2==0?5:6,anchor,Range(4.6f,7.8f));
                        Place(6,anchor+Tangent(angle)*5+Vector3.up*2,3.25f);
                    }
                }
            }
            if(positions.Count==0) continue;
            string path=GeneratedFolder+"/ReefGarden"+sector+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh)
            {
                mesh=new Mesh{name="Garden "+sector};
                AssetDatabase.CreateAsset(mesh,path);
            }
            mesh.Clear();
            mesh.SetVertices(positions);
            mesh.SetColors(colors);
            mesh.SetUVs(0,motion);
            mesh.SetTriangles(indices,0);
            mesh.RecalculateNormals();
            var bounds=mesh.bounds;
            bounds.Expand(1.2f);
            mesh.bounds=bounds;
            EditorUtility.SetDirty(mesh);
            var garden=new GameObject("Garden "+sector);
            garden.transform.SetParent(root.transform,false);
            garden.AddComponent<MeshFilter>().sharedMesh=mesh;
            garden.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
    }
}
