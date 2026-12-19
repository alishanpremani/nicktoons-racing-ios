using UnityEditor;
using UnityEngine;

public static partial class RacerVisualFactory
{
    // Sections run tail to nose. Varying width and crown gives the deck
    // raised shoulders and a pinched waist without changing collision.
    private static Mesh RoadsterLoft(string key, bool tire,
        params (float z, float width, float floor, float roof)[] sections)
    {
        string path = GeneratedFolder + "/Roadster_" + key + "_v1.asset";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh != null) return mesh;
        const int n = 40;
        int count = n * sections.Length;
        var vertices = new Vector3[count + 2];
        var triangles = new int[count * 6];
        int t = 0;
        float Curve(float a) => Mathf.Sign(a) * Mathf.Pow(Mathf.Abs(a), 0.58f);
        for (int i = 0; i < sections.Length; i++)
        {
            var s = sections[i];
            for (int j = 0; j < n; j++)
            {
                float angle = j * (2f * Mathf.PI / n);
                float x = Mathf.Sin(angle), y = Mathf.Cos(angle);
                int a = n * i + j, b = n * i + (j + 1) % n;
                vertices[a] = tire ? new Vector3(x * s.width, s.z, -y * s.width) :
                    new Vector3(Curve(x) * s.width, Mathf.Lerp(s.floor, s.roof, 0.5f + 0.5f * Curve(y)), s.z);
                if (i == 0)
                {
                    triangles[t++] = count; triangles[t++] = a; triangles[t++] = b;
                }
                if (i == sections.Length - 1)
                {
                    triangles[t++] = count + 1; triangles[t++] = b; triangles[t++] = a;
                    continue;
                }
                triangles[t++] = a; triangles[t++] = a + n; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = a + n; triangles[t++] = b + n;
            }
        }
        for (int end = 0; end < 2; end++)
        {
            var s = sections[end * (sections.Length - 1)];
            vertices[count + end] = tire ? Vector3.up * s.z : new Vector3(0, (s.floor + s.roof) / 2, s.z);
        }
        mesh = new Mesh { name = key, vertices = vertices, triangles = triangles };
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static void BuildReefRoadster(Transform root, Material rubber, Material seat,
        Material chrome, Material white, Material red, Material black, Material orange, int id, Material paint)
    {
        Material enamel = Mat("Lagoon Enamel", new Color(.035f, .35f, .74f));
        if (id != 0)
            enamel = Mat("Touring Enamel " + id, paint.color);
        enamel.SetFloat("_Glossiness", .66f);
        enamel.SetFloat("_Metallic", .25f);
        Material ice = Mat("Surf Stripe", new Color(.25f, .93f, .96f));
        bool wing = id == 0 || id == 1 || id == 7 || id == 12;
        bool utility = id == 2 || id == 4 || id == 5 || id == 6 || id == 8;
        Material accent = id switch
        {
            0 => orange,
            1 => white,
            2 => Mat("Plum Guard",new Color(.59f,.33f,.77f)),
            3 or 7 => Mat("Rose Gold",new Color(1f,.72f,.26f)),
            4 or 9 => Mat("Oak Trim",new Color(.88f,.63f,.34f)),
            5 => orange,
            6 => Mat("Enamel Azure",new Color(.09f,.58f,.86f)),
            8 => red,
            10 or 11 => Mat("Sunburst",new Color(1f,.87f,.08f)),
            _ => ice
        };
        var neutral = Quaternion.identity;
        var hull = RoadsterLoft("Hull", false,
            (-1.19f,.46f,-.20f,.08f),(-1.16f,.57f,-.26f,.14f),
            (-1.06f,.64f,-.30f,.18f),(-.90f,.62f,-.31f,.19f),
            (-.65f,.54f,-.32f,.13f),(-.45f,.53f,-.32f,.02f),
            (0,.52f,-.32f,-.035f),(.45f,.53f,-.32f,.08f),
            (.75f,.54f,-.31f,.16f),(1.03f,.58f,-.29f,.12f),
            (1.22f,.50f,-.23f,.02f),(1.29f,.34f,-.18f,-.05f));
        MeshPart("Lagoon monocoque",root,Vector3.zero,Vector3.one,neutral,enamel,hull);
        var pod = RoadsterLoft("Sponson",false,
            (-1.17f,.062f,.06f,.24f),(-1.10f,.135f,.00f,.31f),
            (-.92f,.17f,.03f,.30f),(-.56f,.16f,.03f,.21f),
            (-.32f,.15f,-.13f,.16f),(0,.14f,-.16f,.125f),
            (.33f,.12f,-.13f,.13f),(.56f,.12f,.03f,.17f),
            (.83f,.135f,.03f,.18f),(1.04f,.11f,-.09f,.13f),(1.18f,.04f,-.09f,.01f));
        var tire = RoadsterLoft("Tread",true,
            (-.18f,.157f,0,0),(-.176f,.207f,0,0),(-.162f,.233f,0,0),(-.14f,.248f,0,0),
            (-.085f,.25f,0,0),(-.077f,.239f,0,0),(-.069f,.25f,0,0),
            (.069f,.25f,0,0),(.077f,.239f,0,0),(.085f,.25f,0,0),
            (.14f,.248f,0,0),(.162f,.233f,0,0),(.176f,.207f,0,0),(.18f,.157f,0,0));
        void Trim(string name, Vector3 p, Vector3 size, Material mat, float pitch = 0) =>
            Part(PrimitiveType.Cube,name,root,p,size,Quaternion.Euler(pitch,0,0),mat);
        Trim("Seat",new Vector3(0,.08f,-.34f),new Vector3(.72f,.35f,.65f),seat);
        SteeringRim(root,rubber,chrome,accent);
        Trim("Steering column",new Vector3(0,.14f,.215f),new Vector3(.095f,.41f,.095f),chrome,-17);
        for (int end = -1; end <= 1; end += 2)
        {
            Part(PrimitiveType.Cylinder,"Axle",root,new Vector3(0,-.25f,end*.67f),
                new Vector3(.115f,.69f,.115f),Quaternion.Euler(0,0,90),black);
            if (wing) Trim("Wing pedestal",new Vector3(end*.36f,.236f,-1.035f),new Vector3(.063f,.204f,.113f),chrome,-12);
        }
        Trim("Rear diffuser",new Vector3(0,-.215f,-1.16f),new Vector3(1.12f,.135f,.14f),black);
        Trim("Rear air intake",new Vector3(0,-.033f,-1.19f),new Vector3(.61f,.17f,.04f),black);
        for(int i=-1;i<=1;i++)
            Trim("Intake louver",new Vector3(0,-.033f+i*.042f,-1.215f),new Vector3(.54f,.014f,.028f),chrome);
        if (wing) Trim("Sunrise wing",new Vector3(0,.335f,-1.035f),new Vector3(1.44f,.07f,.225f),accent,9);
        if (wing) Trim("Wing lip",new Vector3(0,.355f,-1.14f),new Vector3(1.36f,.037f,.035f),white);
        Trim("Front splitter",new Vector3(0,-.222f,1.186f),new Vector3(1.17f,.072f,.30f),accent);
        if (id != 0)
            Coachwork(root,id,enamel,accent,white,black,chrome,tire,utility);
        else Trim("Orange bonnet",new Vector3(0,.099f,.986f),new Vector3(.46f,.098f,.61f),orange,16);
        for(int side=-1;side<=1;side+=2)
        {
            MeshPart("Wave fairing",root,new Vector3(.545f*side,0,0),Vector3.one,neutral,enamel,pod);
            MeshPart("Wave piping",root,new Vector3(.558f*side,.009f,0),new Vector3(.42f,1,.984f),neutral,id == 0 ? ice : accent,pod);
            if (wing) Trim("Wing end plate",new Vector3(side*.70f,.344f,-1.032f),new Vector3(.05f,.16f,.28f),enamel,9);
            Trim("Tail lamp",new Vector3(side*.458f,.023f,-1.17f),new Vector3(.235f,.088f,.082f),red);
            if (!utility && id != 10) Trim("Headlamp",new Vector3(side*.392f,-.025f,1.211f),new Vector3(.235f,.11f,.104f),white,23);
            for(int k=0;k<2;k++)
                Part(PrimitiveType.Cylinder,k==0?"Exhaust collar":"Exhaust throat",root,
                    new Vector3(side*.30f,-.214f,-1.244f-k*.057f),
                    k==0?new Vector3(.149f,.06f,.149f):new Vector3(.106f,.007f,.106f),
                    Quaternion.Euler(90,0,0),k==0?chrome:black);
            for(int axle=-1;axle<=1;axle+=2)
            {
                Transform wheel = MeshPart("Wheel",root,new Vector3(side*.752f,-.25f,axle*.67f),
                    Vector3.one,Quaternion.Euler(0,0,90),rubber,tire).transform;
                for(int k=0;k<3;k++)
                {
                    float d = k==0?.31f:k==1?.245f:.098f;
                    Part(PrimitiveType.Cylinder,"Wheel Hub",wheel,new Vector3(0,-side*(.181f+k*.013f),0),
                        new Vector3(d,.009f,d),neutral,k==0?chrome:k==1?enamel:accent);
                }
                for(int spoke=0;spoke<5;spoke++)
                {
                    Quaternion q = Quaternion.Euler(0,spoke*72,0);
                    Part(PrimitiveType.Cube,"Wheel Spoke",wheel,q*new Vector3(0,-side*.203f,.082f),
                        new Vector3(.032f,.012f,.101f),q,chrome);
                }
            }
        }
    }
}
