using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class PlayableRaceBootstrap
{
    // Blender exports five reusable mesh templates. UV.x selects a pigment
    // and UV.y indexes baked occlusion. Only luminous paint emits light.
    private static void BuildMarshStudio()
    {
        const string folder="Assets/Game/Art/Marsh/";
        var data=AssetDatabase.LoadAssetAtPath<TextAsset>(folder+"Refinery.bytes");
        using var reader=new BinaryReader(new MemoryStream(data.bytes));
        Texture2D Table(string name)
        {
            string path=folder+name+".asset";
            var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(!tex)
            {
                tex=new Texture2D(20,32,TextureFormat.RGBA32,false)
                    {name=name,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};
                AssetDatabase.CreateAsset(tex,path);
            }
            return tex;
        }
        var diffuse=Table("WetlandPigments");
        var glow=Table("WetlandLights");
        for(int i=0;i<20;i++)
        {
            Color c=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),255);
            for(int j=0;j<32;j++)
            {
                diffuse.SetPixel(i,j,new Color(c.r*j/31,c.g*j/31,c.b*j/31));
                glow.SetPixel(i,j,i>=16?c:Color.black);
            }
        }
        diffuse.Apply();
        glow.Apply();
        EditorUtility.SetDirty(diffuse);
        EditorUtility.SetDirty(glow);
        const string finishPath=folder+"WetlandFinish.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(finishPath);
        if(!mat)
        {
            mat=new Material(Shader.Find("Standard")){name="Wetland Finish"};
            AssetDatabase.CreateAsset(mat,finishPath);
        }
        mat.mainTexture=diffuse;
        mat.SetFloat("_Glossiness",.19f);
        mat.EnableKeyword("_EMISSION");
        mat.SetTexture("_EmissionMap",glow);
        mat.SetColor("_EmissionColor",Color.white*1.35f);
        mat.enableInstancing=true;
        EditorUtility.SetDirty(mat);

        string[] names={"Reactor","Tanks","Conduit","Willow","Reeds"};
        var meshes=new Mesh[names.Length];
        var radius=new float[names.Length];
        for(int k=0;k<names.Length;k++)
        {
            int count=reader.ReadInt32(),triangles=reader.ReadInt32();
            radius[k]=reader.ReadSingle();
            Vector3[] vertices=new Vector3[count];
            Vector2[] uv=new Vector2[count];
            for(int i=0;i<count;i++)
            {
                vertices[i]=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                uv[i]=new Vector2((reader.ReadByte()+.5f)/20,(reader.ReadByte()+.5f)/32);
            }
            var indices=new int[3*triangles];
            for(int i=0;i<indices.Length;i++) indices[i]=reader.ReadUInt16();
            string path=folder+names[k]+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh)
            {
                mesh=new Mesh{name=names[k]};
                AssetDatabase.CreateAsset(mesh,path);
            }
            mesh.Clear();
            mesh.vertices=vertices;
            mesh.uv=uv;
            mesh.triangles=indices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            meshes[k]=mesh;
        }
        // Retain the corridor but replace the old ball-on-post trees.
        var landmarks=GameObject.Find("Rancid Raceway Landmarks");
        if(landmarks)
            for(int i=landmarks.transform.childCount-1;i>=0;i--)
            {
                var part=landmarks.transform.GetChild(i);
                if(part.name=="Roadside Tree Trunk" || part.name=="Dense Roadside Canopy")
                    Object.DestroyImmediate(part.gameObject);
            }
        var root=new GameObject("Wetland Refinery").transform;
        void Place(int k,Vector3 pos,Quaternion rotation,float scale)
        {
            if(k!=2 && !DamClear(pos,radius[k]*scale)) return;
            var part=new GameObject(names[k]);
            part.transform.SetParent(root,false);
            part.transform.SetPositionAndRotation(pos,rotation);
            part.transform.localScale=Vector3.one*scale;
            part.AddComponent<MeshFilter>().sharedMesh=meshes[k];
            part.AddComponent<MeshRenderer>().sharedMaterial=mat;
        }
        var random=new System.Random(443);
        float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
        for(int i=0;i<108;i++)
        {
            float angle=Angle(i,108);
            Vector3 p=Center(angle);
            p.y=0;
            Vector3 n=Normal(angle);
            float route=i/108f;
            bool factory=route>.15f && route<.704f;
            if(factory && i%2==0)
            {
                var tangent=Tangent(angle);
                tangent.y=0;
                Place(2,p+Vector3.up*8.75f,Quaternion.LookRotation(tangent),1);
            }
            for(int side=-1;side<=1;side+=2)
            {
                var outward=n*side;
                if(i%9==0 || i==16 || i==76)
                    Place(0,p+outward*Rand(34,46),Quaternion.identity,Rand(1.15f,2.1f));
                if(factory) continue;
                if(i%5==0)
                    Place(1,p+outward*21,Quaternion.LookRotation(-outward),Rand(.86f,1.42f));
                else
                    Place(3,p+outward*Rand(21,24),Quaternion.Euler(0,Rand(0,360),0),Rand(.78f,1.38f));
                if(i%2==0)
                    Place(3,p+outward*Rand(29,34),Quaternion.Euler(0,Rand(0,360),0),Rand(1.35f,2.15f));
                Place(4,p+outward*17.25f,Quaternion.Euler(0,Rand(0,360),0),Rand(.79f,1.19f));
            }
        }
    }
}
