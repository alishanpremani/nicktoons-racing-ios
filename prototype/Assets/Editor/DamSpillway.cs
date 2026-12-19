using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

public static partial class PlayableRaceBootstrap
{
    // One static mesh per finish. Supports, falls and cliffs are checked
    // against the entire spline, including the inside of the hairpin.
    private static void BuildSpillway(Transform root)
    {
        string[] names = {"Basalt", "Shale", "Sunlit Stone", "Oak", "Heartwood",
            "Painted Steel", "Iron", "Lantern", "Torrent", "Ice", "Spray"};
        int[] rgb = {0x303546,0x56566a,0x858191,0xb25531,0x683624,
            0xdd3d24,0x253040,0xffbc42,0x118da9,0x43ddea,0xe1fffa};
        var verts = new List<Vector3>[names.Length];
        var faces = new List<int>[names.Length];
        for(int i=0;i<names.Length;i++)
        {
            verts[i]=new List<Vector3>();
            faces[i]=new List<int>();
        }
        void Face(int m, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            var v=verts[m];
            int k=v.Count;
            v.Add(a);v.Add(b);v.Add(c);v.Add(d);
            faces[m].AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
        }
        // Local X crosses the road. Local Z follows the race direction.
        Vector3 center=default,right=default,forward=default;
        Vector3 At(float x,float y,float z) => center+right*x+Vector3.up*y+forward*z;
        void Box(int m,float x,float y,float z,float w,float h,float depth,float roll=0f)
        {
            Vector3 p=At(x,y,z);
            float a=roll*Mathf.Deg2Rad;
            Vector3 r=(right*Mathf.Cos(a)+Vector3.up*Mathf.Sin(a))*w*.5f;
            Vector3 u=(Vector3.up*Mathf.Cos(a)-right*Mathf.Sin(a))*h*.5f;
            Vector3 f=forward*depth*.5f;
            Face(m,p-r-u-f,p-r+u-f,p+r+u-f,p+r-u-f);
            Face(m,p-r-u+f,p+r-u+f,p+r+u+f,p-r+u+f);
            Face(m,p+r-u-f,p+r+u-f,p+r+u+f,p+r-u+f);
            Face(m,p-r-u-f,p-r-u+f,p-r+u+f,p-r+u-f);
            Face(m,p-r+u-f,p-r+u+f,p+r+u+f,p+r+u-f);
            Face(m,p-r-u-f,p+r-u-f,p+r-u+f,p-r-u+f);
        }
        // Tapered octagonal rock strata and irregular foam caps.
        void Drum(int m,float x,float y,float z,float w,float h,float depth,float taper)
        {
            Vector3 p=At(x,y,z);
            Vector3 u=Vector3.up*h;
            Vector3 Rim(int i)
            {
                float angle=i*Mathf.PI/4;
                return Mathf.Cos(angle)*right*w + Mathf.Sin(angle)*forward*depth;
            }
            for(int i=0;i<8;i++)
            {
                Vector3 a=Rim(i),b=Rim(i+1);
                Face(m,p+a,p+u+a*taper,p+u+b*taper,p+b);
            }
            for(int i=1;i<7;i+=2)
                Face(m,p+u+Rim(0)*taper,p+u+Rim(i+2)*taper,p+u+Rim(i+1)*taper,p+u+Rim(i)*taper);
        }
        void Frame(int t)
        {
            float angle=Angle(t,1000);
            center=Center(angle);
            center.y=0;
            right=Normal(angle);
            forward=Vector3.Cross(right,Vector3.up);
        }
        var random=new System.Random(19151);
        float Range(float a,float b) => Mathf.Lerp(a,b,(float)random.NextDouble());
        for(int i=0;i<34;i++)
        {
            Frame(333+i*6);
            for(int side=-1;side<=1;side+=2)
            {
                float rad=Range(4.5f,6.5f);
                float x=side*(RoadHalfWidth+rad+Range(4,6));
                if(!DamClear(At(x,0,0),rad)) continue;
                float height=Range(12,24);
                Drum(i%2,x,-1,0,rad,height,rad,.82f);
                Drum(2,x,height-1,0,rad*.83f,Range(.45f,1.6f),rad*.83f,.83f);
                Drum(i%2,x-side*2,-.9f,0,rad*.65f,Range(3,9),rad*.7f,.79f);
            }
        }
        const string art = "Assets/Game/Art/Falls/";
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(art+"Cascade.shader");
        if (!shader) throw new FileNotFoundException("Cascade shader missing");
        // Blender X points out of the gate and Z is vertical. Keep both
        // banks right-handed when turning the local frame toward the road.
        var shapes = new Vector3[2][];
        var indices = new int[2][];
        using (var source = new BinaryReader(File.OpenRead(art+"Cascade.bytes")))
        {
            for (int k=0;k<2;k++)
            {
                shapes[k]=new Vector3[source.ReadInt32()];
                indices[k]=new int[source.ReadInt32()*3];
                for (int j=0;j<shapes[k].Length;j++)
                    shapes[k][j]=new Vector3(source.ReadSingle(),source.ReadSingle(),source.ReadSingle());
                for (int j=0;j<indices[k].Length;j++) indices[k][j]=source.ReadInt32();
            }
        }
        for(int i=0;i<15;i++)
        {
            Frame(345+i*11);
            for(int s=-1;s<=1;s+=2)
            {
                if(!DamClear(At(s*20,0,0),4.9f)) continue;
                Box(8,s*20,.04f,0,6,.25f,7);
                float high=Range(8.7f,13);
                Box(4,s*21,high+.6f,0,3,1.3f,6.7f);
                Box(3,s*19.5f,high+1.15f,0,.32f,.26f,6.75f);
                for (int k=0;k<2;k++)
                {
                    int first=verts[9+k].Count;
                    foreach(var p in shapes[k])
                        verts[9+k].Add(At(s*(19.8f-p.x),k==0?p.z*high*.1f:p.z,s*p.y));
                    foreach(int index in indices[k]) faces[9+k].Add(first+index);
                }
            }
        }
        for(int i=0;i<6;i++)
        {
            Frame(345+i*32);
            bool gate=i==0||i==5;
            float span=17.6f;
            while(span<24 && (!DamClear(At(-span,0,0),2.1f)||!DamClear(At(span,0,0),2.1f))) span+=.5f;
            if(span>=24) continue;
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*span;
                Box(4,x,5,0,2,12,2);
                for(int j=-1;j<=1;j++)
                    Box(3,x+j*.59f,5,-1.02f,.54f,11,.12f);
                for(int j=0;j<4;j++)
                    Box(6,x,1+j*2.5f,0,2.24f,.35f,2.24f);
                Box(2,x,.83f,0,2.82f,2.6f,2.82f);
                Box(4,x-s*2.45f,6.6f,0,6.8f,.84f,.9f,s*-35);
                Box(7,x-s*1.2f,5.25f,-.65f,.48f,1.1f,.5f);
                if(!gate) continue;
                Box(6,x,11,0,2.65f,1.3f,2.65f);
                Box(7,x,12,0,1.8f,.8f,1.8f);
                Box(5,x,12.6f,0,2.65f,.45f,2.65f);
            }
            Box(4,0,8.6f,0,span*2+2,.9f,1.6f);
            Box(3,0,8.8f,-.84f,span*2+.5f,.34f,.14f);
            Box(6,0,9.38f,0,span*2+2,.75f,3);
            Box(gate?5:3,0,11.32f,0,span*2+2,.36f,.64f);
            for(int k=-8;k<=8;k++)
            {
                Box(6,k*span/8,10.45f,0,.16f,1.75f,.18f);
                if(k!=8) Box(gate?5:3,(k+.5f)*span/8,10.47f,0,span/8+.45f,.23f,.26f,k%2==0?34:-34);
            }
            for(int k=-2;k<=2;k++)
            {
                Box(6,k*5,8.08f,0,1.49f,.29f,1.05f);
                Box(7,k*5,7.86f,0,1.17f,.22f,.77f);
            }
        }
        for(int i=0;i<names.Length;i++)
        {
            if(verts[i].Count==0) continue;
            string label="Spillway "+names[i];
            var mesh=new Mesh{name=label};
            mesh.SetVertices(verts[i]);
            mesh.SetTriangles(faces[i],0);
            var go=new GameObject(label);
            go.transform.SetParent(root,false);
            go.AddComponent<MeshFilter>().sharedMesh=SaveBikiniMesh("Spillway"+i+".asset",mesh);
            int c=rgb[i];
            var material=MaterialAsset(label,new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255));
            if(i>=9)
            {
                material.shader=shader;
                material.SetFloat("_Foam",i==10?1f:0f);
                if(i==9) material.color=new Color(.03f,.39f,.54f);
                EditorUtility.SetDirty(material);
            }
            material.SetFloat("_Glossiness",i>=8?.48f:.12f);
            if(i==7 || i>=8)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor",material.color*(i==7?1.8f:.28f));
            }
            go.AddComponent<MeshRenderer>().sharedMaterial=material;
        }
    }
}
