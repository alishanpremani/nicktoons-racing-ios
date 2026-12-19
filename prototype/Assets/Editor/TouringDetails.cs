using UnityEngine;
using UnityEditor;

public static partial class RacerVisualFactory
{
    private static void SteeringRim(Transform root, Material rubber, Material chrome, Material accent)
    {
        const string path = GeneratedFolder + "/SteeringRing_v1.asset";
        var rim = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (!rim)
        {
            const int n = 32, m = 8;
            var v = new Vector3[n*m];
            var t = new int[n*m*6];
            for (int i=0; i<n; i++)
            for (int j=0; j<m; j++)
            {
                float u = 2*Mathf.PI*i/n, a = 2*Mathf.PI*j/m;
                float r = .25f + .03f*Mathf.Cos(a);
                int k = i*m+j, next = i*m+(j+1)%m;
                v[k] = new Vector3(r*Mathf.Cos(u),r*Mathf.Sin(u),.03f*Mathf.Sin(a));
                int b = (k+m)%v.Length, c = (next+m)%v.Length;
                t[k*6]=k; t[k*6+1]=b; t[k*6+2]=c;
                t[k*6+3]=k; t[k*6+4]=c; t[k*6+5]=next;
            }
            rim = new Mesh { name="Steering ring",vertices=v,triangles=t };
            rim.RecalculateNormals();
            AssetDatabase.CreateAsset(rim,path);
        }
        var wheel = MeshPart("Steering Wheel Rim",root,new Vector3(0,.325f,.16f),Vector3.one,
            Quaternion.Euler(25,0,0),rubber,rim).transform;
        for (int i=-1; i<=1; i++)
        {
            var q = Quaternion.Euler(0,0,i*96);
            Part(PrimitiveType.Cube,"Steering spoke",wheel,q*Vector3.down*.125f,
                new Vector3(.044f,.252f,.024f),q,chrome);
        }
        Part(PrimitiveType.Cylinder,"Center pad",wheel,Vector3.zero,new Vector3(.131f,.037f,.131f),
            Quaternion.Euler(90,0,0),rubber);
        Part(PrimitiveType.Cylinder,"Alignment band",wheel,Vector3.up*.249f,new Vector3(.068f,.02f,.068f),
            Quaternion.Euler(0,0,90),accent);
    }

    private static void Coachwork(Transform root,int id,Material paint,Material accent,
        Material white,Material black,Material chrome,Mesh tire,bool utility)
    {
        void Bar(string name,float x,float y,float z,float w,float h,float d,Material m,float tilt=0,float bank=0) =>
            Part(PrimitiveType.Cube,name,root,new Vector3(x,y,z),new Vector3(w,h,d),Quaternion.Euler(tilt,0,bank),m);
        void Oval(string name,float x,float y,float z,float w,float h,float d,Material m) =>
            Part(PrimitiveType.Sphere,name,root,new Vector3(x,y,z),new Vector3(w,h,d),Quaternion.identity,m);
        void Disc(string name,float x,float y,float z,float diameter,float depth,Material m) =>
            Part(PrimitiveType.Cylinder,name,root,new Vector3(x,y,z),new Vector3(diameter,depth*.5f,diameter),
                Quaternion.Euler(90,0,0),m);
        if (utility)
        {
            float top = id == 5 ? .42f : id == 6 ? .31f : id == 2 ? .20f : .27f;
            float w = id == 6 ? .38f : .54f;
            Mesh bonnet = RoadsterLoft("Tourer"+id,false,
                (.4f,w*.7f,.015f,.095f),(.58f,w*.94f,.005f,top*.93f),(.72f,w,-.08f,top),
                (1.12f,w,-.16f,top*.96f),(1.25f,w*.95f,-.17f,top*.81f),(1.29f,w*.79f,-.14f,top*.67f));
            MeshPart("Touring cowl",root,Vector3.zero,Vector3.one,Quaternion.identity,paint,bonnet);
            Bar("Recessed grille",0,.005f,1.30f,.56f,.22f,.05f,black);
            for (int i=-2;i<=2;i++)
                Bar("Grille rib",i*.096f,.005f,1.331f,.031f,.19f,.03f,id == 6 ? accent : chrome);
            Bar("Brush guard",0,-.156f,1.337f,1.26f,.102f,.09f,accent);
            for (int side=-1;side<=1;side+=2)
            {
                Disc("Lamp cup",side*.411f,.057f,1.26f,.222f,.136f,chrome);
                Oval("Lamp lens",side*.411f,.057f,1.33f,.181f,.181f,.07f,white);
                Bar("Guard post",side*.52f,-.126f,1.36f,.07f,.224f,.08f,black);
            }
        }
        switch(id)
        {
            case 1:
            case 12:
                bool dart = id == 1;
                var wedge = RoadsterLoft(dart ? "Dart" : "Stealth",false,
                    (.37f,.25f,.01f,.105f),(.59f,.41f,.01f,.202f),(.87f,.42f,-.07f,.224f),
                    (1.19f,.215f,-.11f,.11f),(1.41f,.07f,-.13f,-.026f));
                MeshPart("Arrowhead",root,Vector3.zero,Vector3.one,Quaternion.identity,dart?accent:paint,wedge);
                Oval("Nose jewel",0,-.063f,1.36f,.155f,.144f,.195f,dart?chrome:accent);
                if(!dart)
                {
                    Bar("Smoked screen",0,.257f,.506f,.74f,.241f,.064f,black,-30);
                    Bar("Screen brow",0,.36f,.444f,.739f,.023f,.064f,accent,-30);
                }
                break;
            case 2:
                MeshPart("Rear spare",root,new Vector3(0,.24f,-1.117f),new Vector3(1,.49f,1),
                    Quaternion.Euler(90,0,0),black,tire);
                Disc("Spare hub",0,.24f,-1.21f,.287f,.067f,accent);
                Disc("Spare cap",0,.24f,-1.252f,.128f,.04f,chrome);
                break;
            case 3:
            case 7:
                Oval("Coach hood",0,.111f,.871f,.88f,.326f,.802f,id==3?paint:accent);
                for(int side=-1;side<=1;side+=2)
                {
                    Bar("Swept rail",side*.56f,.259f,-.324f,.092f,.138f,1.398f,paint,13);
                    Oval("Scroll",side*.56f,.424f,-.961f,.154f,.154f,.154f,accent);
                    Bar("Tail plume",side*.553f,.381f,-.736f,.049f,.137f,.564f,accent,18);
                    if(id==7) Bar("Racing stripe",side*.11f,.268f,.84f,.066f,.032f,.309f,paint);
                }
                break;
            case 4:
            case 8:
            case 11:
                var rail = id==4 ? chrome:accent;
                for(int side=-1;side<=1;side+=2)
                {
                    Bar("Roll hoop pillar",side*.45f,.343f,-.807f,.092f,.537f,.096f,rail);
                    if(id==11) Bar("Tail fin",side*.47f,.249f,-1.03f,.061f,.473f,.165f,chrome,-18,side*10);
                    if(id==8) Bar("Rally flash",side*.203f,.265f,.866f,.099f,.021f,.459f,accent);
                    if(id==4) Oval("Spot light",side*.249f,.649f,-.81f,.172f,.165f,.141f,white);
                }
                Bar("Roll hoop",0,.586f,-.807f,.985f,.098f,.097f,rail);
                if(id==11) Oval("Blue dome",0,.07f,.97f,.90f,.295f,.72f,paint);
                break;
            case 5:
                for(int side=-1;side<=1;side+=2)
                    Bar("Split glass",side*.223f,.253f,1.245f,.413f,.172f,.07f,black,-20);
                Bar("Roof lip",0,.382f,1.146f,1.01f,.065f,.192f,accent);
                Bar("Luggage case",0,.252f,-.938f,.85f,.205f,.428f,accent);
                for(int side=-1;side<=1;side+=2)
                    Bar("Case strap",side*.273f,.257f,-.94f,.055f,.214f,.449f,black);
                break;
            case 6:
                for(int side=-1;side<=1;side+=2)
                    for(int i=0;i<2;i++)
                        Bar("Wood rail",side*.57f,.214f+i*.083f,-.18f,.123f,.073f,1.68f,i==0?accent:paint);
                Bar("Tail board",0,.261f,-.971f,1.12f,.15f,.11f,paint);
                break;
            case 9:
                for(int i=-1;i<=1;i++)
                {
                    Disc("Timber",i*.25f,.157f,.923f,.25f,.843f,paint);
                    Disc("Cut face",i*.25f,.157f,1.35f,.205f,.026f,accent);
                    Disc("Heartwood",i*.25f,.157f,1.37f,.109f,.024f,paint);
                    Disc("Tail log",i*.25f,.192f,-.951f,.243f,.56f,paint);
                    Disc("End grain",i*.25f,.192f,-1.239f,.188f,.036f,accent);
                }
                break;
            case 10:
                Oval("Carapace",0,.104f,.978f,1.128f,.482f,.828f,paint);
                for(int side=-1;side<=1;side+=2)
                {
                    Oval("Bug light",side*.245f,.182f,1.303f,.269f,.235f,.175f,accent);
                    Oval("Wing case",side*.24f,.191f,-.935f,.466f,.308f,.58f,paint);
                    Oval("Wing spot",side*.24f,.321f,-.985f,.111f,.066f,.122f,accent);
                }
                break;
        }
    }
}
