using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// Visuals only. Loaded once per race, never changes colliders, path or saved scene.
public sealed class CourseVistas : MonoBehaviour
{
    private const string Folder = "Vistas/";
    private static readonly string[] Packs = { "Boardwalk", "Timber", "Foundry", "Pelagic" };
    private static readonly int Clock = Shader.PropertyToID("_Clock");
    private readonly Dictionary<string,Mesh> models = new Dictionary<string,Mesh>();
    private readonly Dictionary<int,Material> paints = new Dictionary<int,Material>();
    private readonly List<Material> road = new List<Material>();
    private readonly List<Transform> rotors = new List<Transform>();
    private readonly List<Transform> floats = new List<Transform>();
    private readonly List<Vector3> origins = new List<Vector3>();
    private Transform[] path;
    private float halfWidth;
    private Shader painted;
    private int course;
    private float elapsed;
    private static CourseVistas current;
    private static readonly int Pressure = Shader.PropertyToID("_Pressure");
    private float lastShock = -10f, strength;

    // A single expanding front affects only the paint and flexible vertices of
    // nearby scenery. Let a primary blast finish before accepting chip impacts.
    public static void Shock(Vector3 point, float force)
    {
        if(!current || !current.isActiveAndEnabled || MotionSettings.Reduced) return;
        float age = current.elapsed - current.lastShock;
        if(age < .45f && force <= current.strength) return;
        current.lastShock = current.elapsed;
        current.strength = force;
        var pulse = new Vector4(point.x, point.z, current.elapsed, force);
        foreach(var pair in current.paints) pair.Value.SetVector(Pressure,pulse);
    }

    public static CourseVistas Install(RaceDirector race)
    {
        int id=System.Array.IndexOf(CupProgression.TrackIds,race.TrackId);
        if(id<0 || race.Racers==null || race.Racers.Length==0 || !race.Racers[0] ||
           !race.Racers[0].TryGetComponent<KartRespawn>(out var route) ||
           route.Waypoints==null || route.Waypoints.Length!=64) return null;
        var data=Resources.Load<TextAsset>(Folder+Packs[id]);
        var shader=Resources.Load<Shader>(Folder+"Painted");
        if(!data || !shader) return null;
        var scene=new GameObject(Packs[id]+" scenery").AddComponent<CourseVistas>();
        scene.course=id;
        scene.painted=shader;
        scene.path=route.Waypoints;
        scene.halfWidth=route.RoadHalfWidth;
        scene.Load(data);
        scene.Dress();
        scene.Lighting();
        current = scene;
        return scene;
    }

    // Mesh library written by prototype/vistas.py. One copy of each template per scene.
    private void Load(TextAsset asset)
    {
        using var r=new BinaryReader(new MemoryStream(asset.bytes));
        if(r.ReadInt32()!=1) throw new InvalidDataException(asset.name);
        int count=r.ReadInt32();
        for(int k=0;k<count;k++)
        {
            string label=System.Text.Encoding.ASCII.GetString(r.ReadBytes(16)).TrimEnd('\0');
            var points=new Vector3[r.ReadInt32()];
            var triangles=new int[r.ReadInt32()*3];
            var colors=new Color32[points.Length];
            for(int i=0;i<points.Length;i++)
            {
                points[i]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                colors[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
            }
            for(int i=0;i<triangles.Length;i++) triangles[i]=r.ReadUInt16();
            var mesh=new Mesh {name=label,vertices=points,colors32=colors,triangles=triangles};
            mesh.RecalculateNormals();
            var bounds=mesh.bounds;
            bounds.Expand(4);
            mesh.bounds=bounds;
            mesh.UploadMeshData(true);
            models.Add(label,mesh);
        }
    }

    private static Quaternion Bearing(Transform point) =>
        Quaternion.LookRotation(Vector3.ProjectOnPlane(point.forward,Vector3.up));

    // A prop on the outside of one turn can land inside the next one.
    private bool Clear(Vector3 pos,float radius)
    {
        float safe=halfWidth+radius+.55f;
        for(int i=0;i<path.Length;i++)
        {
            Vector3 p=pos-path[i].position;
            Vector3 v=path[(i+1)%path.Length].position-path[i].position;
            p.y=v.y=0;
            float t=Mathf.Clamp01(Vector3.Dot(v,p)/Mathf.Max(.001f,v.sqrMagnitude));
            if((p-v*t).sqrMagnitude<safe*safe) return false;
        }
        return true;
    }

    private Transform Place(string label,int step,float x=0,float y=0,float z=0,
        float scale=1,int effect=0,float yaw=0,bool hover=false)
    {
        var t=new GameObject(label).transform;
        var marker=path[step];
        var angle=Bearing(marker);
        t.SetParent(transform,false);
        t.SetPositionAndRotation(marker.position+angle*new Vector3(x,y,z),
            angle*Quaternion.Euler(0,yaw,0));
        t.localScale=Vector3.one*scale;
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=models[label];
        if(!paints.TryGetValue(effect,out var paint))
        {
            paint=new Material(painted){name="Enamel "+effect};
            paint.SetFloat("_Kind",effect);
            paints.Add(effect,paint);
        }
        var renderer=t.gameObject.AddComponent<MeshRenderer>();
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.sharedMaterial=paint;
        if(hover) { floats.Add(t); origins.Add(t.position); }
        return t;
    }

    private bool Fits(int step,float span,float radius)
    {
        var m=path[step];
        var offset=Bearing(m)*Vector3.right*span;
        return Clear(m.position+offset,radius) && Clear(m.position-offset,radius);
    }

    private void Dress()
    {
        switch(course)
        {
            case 0:
                foreach(int i in new[]{7,10,41,49,58,61})
                    if(Fits(i,16.9f,.4f)) Place("Regatta",i);
                Place("Balloon",10,-19,13,hover:true);
                Place("Balloon",15,27,18,scale:1.36f,hover:true);
                Place("Balloon",43,32,16,scale:1.82f,hover:true);
                Place("Balloon",57,-27,14,scale:1.28f,hover:true);
                for(int i=51;i<=54;i++)
                {
                    if(!Clear(path[i].position+Bearing(path[i])*Vector3.left*35,14)) continue;
                    Place("Bearing",i,-35,16,yaw:-81);
                    rotors.Add(Place("Sunwheel",i,-35,16,yaw:-81));
                    break;
                }
                break;
            case 1:
                foreach(int i in new[]{8,19,42,54})
                    if(Fits(i,17,1.92f)) Place("Trestle",i);
                foreach(int i in new[]{4,13,18,38,44,53,58,62})
                    Place("Leaves",i,i%2==0?-10:10,3,0,.56f,3);
                for(int i=23;i<=32;i++)
                    for(int s=-1;s<=1;s+=2)
                        if(Fits(i,17,1.25f)) Place("Spray",i,s*17,0,0,1,4);
                break;
            case 2:
                Place("Airship",49,-8,15,0,1.4f,0,12,true);
                foreach(int i in new[]{8,57})
                {
                    if(!Fits(i,17.3f,1.34f)) continue;
                    Place("HeatExchange",i);
                    for(int j=-1;j<=1;j++) rotors.Add(Place("Fan",i,j*8,12,-1.42f));
                }
                break;
            case 3:
                foreach(int i in new[]{7,19,38,53,61})
                {
                    int side=i%3==1?1:-1;
                    Place("Manta",i,side*6,10,0,1.23f,1,side*23,true);
                    Place("Shoal",i,-side*11,6.8f,2,1,0,-32,true);
                }
                break;
        }
        if(course==0) return;
        for(int i=0;i<64;i++)
        {
            if(course==1 && i>=22 && i<=33 || course==2 && i>=10 && i<=44) continue;
            int side=i%2==1?-1:1;
            float x=side*(course==3?18.5f:17.6f);
            if(!Clear(path[i].position+Bearing(path[i])*Vector3.right*x,course==3?3.5f:2.55f)) continue;
            float size=.58f+.09f*(i%4);
            if(course==1) Place("Sumac",i,x,0,0,size);
            if(course==2)
            {
                Place("Reeds",i,x,0,0,size);
                if(i%3==0) Place("Fireflies",i,x,0,0,1,5);
            }
            if(course==3)
            {
                if(i%3==0 || i>=22 && i<=33) Place("Pearls",i,x-side*2,0,0,1,2);
                else Place("SeaFan",i,x,0,0,size,0,side*27);
            }
        }
    }

    private void Lighting()
    {
        var sun=GameObject.Find("Sun")?.GetComponent<Light>();
        Color sky, mid, ground, fog, band, light;
        switch(course)
        {
            case 0:
                sky=new Color(.61f,.79f,.94f); mid=new Color(.56f,.64f,.69f); ground=new Color(.53f,.38f,.28f);
                light=new Color(1,.92f,.78f); fog=new Color(.64f,.87f,.95f); band=new Color(.08f,.54f,.67f); break;
            case 1:
                sky=new Color(.64f,.72f,.91f); mid=new Color(.56f,.46f,.42f); ground=new Color(.39f,.24f,.18f);
                light=new Color(1,.81f,.59f); fog=new Color(.94f,.79f,.65f); band=new Color(.86f,.29f,.13f); break;
            case 2:
                sky=new Color(.49f,.59f,.76f); mid=new Color(.42f,.47f,.57f); ground=new Color(.22f,.26f,.35f);
                light=new Color(1,.73f,.63f); fog=new Color(.53f,.54f,.70f); band=new Color(.72f,.86f,.29f); break;
            default:
                sky=new Color(.36f,.72f,.88f); mid=new Color(.29f,.56f,.67f); ground=new Color(.27f,.29f,.51f);
                light=new Color(.82f,1,.94f); fog=new Color(.17f,.61f,.73f); band=new Color(.16f,.82f,.79f); break;
        }
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=sky;
        RenderSettings.ambientEquatorColor=mid;
        RenderSettings.ambientGroundColor=ground;
        RenderSettings.fogColor=fog;
        RenderSettings.fogStartDistance=course==3?30:45;
        RenderSettings.fogEndDistance=course==3?162:course==2?190:252;
        if(sun)
        {
            sun.color=light;
            sun.shadowStrength=course==1?.64f:.48f;
        }
        var surface=GameObject.Find("Raceway Road")?.GetComponent<MeshRenderer>();
        var shader=Resources.Load<Shader>(Folder+"Road");
        if(!surface || !shader) return;
        var mats=surface.sharedMaterials;
        for(int i=0;i<mats.Length;i++)
        {
            var src=mats[i];
            if(!src) continue;
            var mat=new Material(shader){color=src.color,mainTexture=src.mainTexture,
                mainTextureScale=src.mainTextureScale};
            if(!src.mainTexture && mats[0].mainTexture)
            {
                mat.mainTexture=mats[0].mainTexture;
                mat.mainTextureScale=mats[0].mainTextureScale;
                mat.color=src.color*1.58f;
            }
            if(course==0) mat.color=i==2?new Color(.36f,.66f,.41f):i==0?new Color(.85f,.75f,.66f):src.color;
            if(course==2 && i!=0) mat.SetColor("_Glow",i==1?new Color(.07f,.083f,.12f):new Color(.15f,.09f,.24f));
            if(course==3 && i==0) mat.color=new Color(.34f,.49f,.56f);
            mat.SetColor("_Band",band);
            mat.SetFloat("_Sea",course==3?1:0);
            mats[i]=mat;
            road.Add(mat);
        }
        surface.sharedMaterials=mats;
    }

    private void Update()
    {
        if(MotionSettings.Reduced || Time.deltaTime<=0) return;
        elapsed+=Time.deltaTime;
        foreach(var pair in paints) pair.Value.SetFloat(Clock,elapsed);
        if(course==3) foreach(var mat in road) mat.SetFloat(Clock,elapsed);
        foreach(var rotor in rotors) rotor.Rotate(0,0,Time.deltaTime*(course==0?8:79));
        for(int i=0;i<floats.Count;i++)
        {
            var t=floats[i];
            float a=elapsed*.54f+i*2.3f;
            t.position=origins[i]+Vector3.up*(.8f*Mathf.Sin(a))+t.right*((course==3?5:1.5f)*Mathf.Cos(.63f*a));
        }
    }

    private static void Release(Object asset)
    {
        if(Application.isPlaying) Destroy(asset);
        else DestroyImmediate(asset);
    }

    private void OnDestroy()
    {
        if(current==this) current=null;
        foreach(var pair in models) Release(pair.Value);
        foreach(var pair in paints) Release(pair.Value);
        foreach(var mat in road) Release(mat);
    }
}
