using UnityEngine;
using UnityEditor;

public static partial class PlayableRaceBootstrap
{
    [System.Serializable] private class ShoreShape { public float[] points; public int[] indices; }
    [System.Serializable] private class ShoreArt { public ShoreShape[] models; public string[] palette; }

    private static void BuildCoastStudio()
    {
        const string src="Assets/Game/Art/Coast/";
        var data=JsonUtility.FromJson<ShoreArt>(AssetDatabase.LoadAssetAtPath<TextAsset>(src+"Shore.json").text);
        var scene=new GameObject("Tidewater Promenade").transform;
        const string path=GeneratedFolder+"/ShorePigments.asset";
        var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!atlas)
        {
            atlas=new Texture2D(16,16,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            AssetDatabase.CreateAsset(atlas,path);
        }
        for(int x=0;x<16;x++)
        {
            ColorUtility.TryParseHtmlString("#"+data.palette[x],out Color c);
            for(int y=0;y<16;y++) atlas.SetPixel(x,y,Color.Lerp(new Color(.045f,.064f,.15f),c,y/15f));
        }
        atlas.Apply();
        EditorUtility.SetDirty(atlas);
        var mat=MaterialAsset("Shore baked pigments",Color.white);
        mat.mainTexture=atlas;
        mat.SetFloat("_Glossiness",.09f);
        mat.enableInstancing=true;
        var shapes=new Mesh[data.models.Length];
        for(int i=0;i<shapes.Length;i++)
        {
            string file=GeneratedFolder+"/CoastalStudy"+i+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(file);
            if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,file);}
            mesh.Clear();
            var p=data.models[i].points;
            var verts=new Vector3[p.Length/5];
            var uv=new Vector2[verts.Length];
            for(int j=0;j<verts.Length;j++)
            {
                int k=5*j;
                verts[j]=new Vector3(p[k],p[k+1],p[k+2]);
                uv[j]=new Vector2((p[k+3]+.5f)/16f,p[k+4]);
            }
            mesh.vertices=verts;
            mesh.uv=uv;
            mesh.triangles=data.models[i].indices;
            mesh.RecalculateNormals();
            EditorUtility.SetDirty(mesh);
            shapes[i]=mesh;
        }
        string[] names={"Breeze palm","Ochre headland","Coral headland","Tide beacon","Sailing dinghy","Carnival pavilion"};
        float[] radii={5,6.2f,6.2f,9,5.2f,5.2f};
        bool Place(int type,int n,float lateral,float scale,float yaw,float lift=0)
        {
            float a=Angle(n,128);
            Vector3 p=Center(a)+Normal(a)*lateral;
            if(!DamClear(p,scale*radii[type])) return false;
            p.y=lift;
            var go=new GameObject(names[type]);
            go.transform.SetParent(scene,false);
            go.transform.position=p;
            go.transform.rotation=Quaternion.Euler(0,yaw,0);
            go.transform.localScale=Vector3.one*scale;
            go.AddComponent<MeshFilter>().sharedMesh=shapes[type];
            go.AddComponent<MeshRenderer>().sharedMaterial=mat;
            return true;
        }
        for(int i=0;i<12;i++) Object.DestroyImmediate(GameObject.Find("Coastal Palm "+i.ToString("00")));
        for(int i=1;i<=21;i++)
        {
            Object.DestroyImmediate(GameObject.Find("Coastal Cliff "+i.ToString("00")));
            bool cliff=Place(1+i%2,i*2,26+i%3,.98f+i%4*.132f,i*73);
            if(cliff && i<20) Place(0,i*2,26+i%3,.72f+i%3*.164f,i*81,13.6f*(.98f+i%4*.132f));
        }
        for(int i=-14;i<29;i+=2)
        {
            Place(0,i+128,-23-i%3,1.01f+.09f*(i%4),i*71);
            Place(0,i+129,20.2f,.73f+.05f*(i%3),i*41);
        }
        Place(3,19,-51,1.25f,0);
        Place(3,121,-57,1,0);
        for(int i=-2;i<5;i++) Place(4,130+i*5,-36-5*(i%3),1.07f+.09f*i,i*27+13);
        for(int i=71;i<107;i+=3)
        {
            Place(0,i,-21,.85f+i%4*.14f,i*37);
            Place(0,i,23,.89f+i%3*.13f,i*42);
            if(i%2==1) Place(5,i,-34-i%4,1.1f+i%3*.22f,i*22);
        }
        var water=GameObject.Find("Visible Coastal Water").GetComponent<MeshRenderer>().sharedMaterial;
        water.shader=AssetDatabase.LoadAssetAtPath<Shader>(src+"Lagoon.shader");
        EditorUtility.SetDirty(water);
        var sun=GameObject.Find("Sun").GetComponent<Light>();
        sun.color=new Color(1,.926f,.81f);
        sun.shadowStrength=.56f;
        RenderSettings.fogColor=new Color(.6f,.824f,.895f);
        RenderSettings.fogStartDistance=55;
        RenderSettings.fogEndDistance=252;
    }
}
