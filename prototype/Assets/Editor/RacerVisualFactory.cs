using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Hand-built HD studies of the thirteen private-prototype racers.</summary>
public static partial class RacerVisualFactory
{
    private const string GeneratedFolder = "Assets/Game/Generated";
    private static bool buildingKartParts;
    private static Mesh roundedKartMesh;

    public static RacerVisualIdentity Build(Transform kart, int racerId,
        Material paint, Material rubber, Material seat)
    {
        GameObject visual = new GameObject("Racer Visual");
        visual.transform.SetParent(kart, false);
        RacerVisualIdentity identity = kart.gameObject.AddComponent<RacerVisualIdentity>();
        identity.RacerId = racerId;
        identity.VisualRoot = visual.transform;

        Material white = Mat("Racer White", Color.white);
        Material black = Mat("Racer Black", new Color(0.08f, 0.08f, 0.1f));
        Material pink = Mat("Racer Pink", new Color(0.96f, 0.53f, 0.6f));
        Material yellow = Mat("Racer Yellow", new Color(1f, 0.87f, 0.14f));
        Material brown = Mat("Racer Brown", new Color(0.46f, 0.27f, 0.14f));
        Material purple = Mat("Racer Purple", new Color(0.53f, 0.28f, 0.72f));
        Material blue = Mat("Racer Blue", new Color(0.16f, 0.53f, 0.89f));
        Material orange = Mat("Racer Orange", new Color(0.95f, 0.43f, 0.09f));
        Material green = Mat("Racer Green", new Color(0.31f, 0.75f, 0.29f));

        GameObject kartBody = new GameObject("Kart Visual");
        kartBody.transform.SetParent(visual.transform, false);
        GameObject driverBody = new GameObject("Driver Visual");
        driverBody.transform.SetParent(visual.transform, false);
        buildingKartParts = true;
        BuildKart(kartBody.transform, racerId, paint, rubber, seat, white, yellow, blue, orange);
        buildingKartParts = false;
        switch (racerId)
        {
            case 0: BuildSpongeBob(driverBody.transform, yellow, white, brown, black, blue); break;
            case 1: BuildPatrick(driverBody.transform, pink, green, purple, white, black); break;
            case 2: case 3: case 6: case 7: case 8: StudioKids(driverBody.transform,racerId); break;
            case 4: case 5: case 9: case 10: StudioAnimals(driverBody.transform,racerId); break;
            default: StudioFinalist(driverBody.transform,racerId,white,black,blue); break;
        }
        // The phone chase camera made the shared buggy read larger than most
        // drivers. Scale only the visual figure, keeping the kart collider and
        // steering geometry unchanged. Patrick already has broad star arms.
        float driverScale = racerId == 1 ? 1.10f :
            racerId == 0 || racerId == 5 ? 1.14f : 1.18f;
        driverBody.transform.localScale = Vector3.one * driverScale;
        driverBody.transform.localPosition = new Vector3(0f, 0.045f, 0.02f);
        FitGrips(driverBody.transform,kartBody.transform.Find("Steering Wheel Rim"),racerId);
        kart.gameObject.AddComponent<KartVisualAnimator>();
        return identity;
    }

    private static void BuildKart(Transform root, int id, Material paint,
        Material rubber, Material seat, Material white, Material yellow,
        Material blue, Material orange)
    {
        Material chrome = Mat("Racer Chrome", new Color(0.77f, 0.84f, 0.86f));
        Material red = Mat("Racer Tail Red", new Color(0.88f, 0.13f, 0.10f));
        Material darkBlue = Mat("Racer Deep Blue", new Color(0.05f, 0.21f, 0.46f));
        Material black = Mat("Racer Black", new Color(0.08f, 0.08f, 0.1f));
        Material olive = Mat("Racer Safari Olive", new Color(0.27f, 0.33f, 0.14f));
        Material dustyPink = Mat("Racer Dusty Pink", new Color(0.91f, 0.48f, 0.58f));
        Material grayGreen = Mat("Racer Gray Green", new Color(0.43f, 0.52f, 0.44f));
        Material purple = Mat("Racer Plum", new Color(0.47f, 0.28f, 0.49f));
        Material wood = Mat("Racer Wood", new Color(0.48f, 0.30f, 0.14f));
        Material sand = Mat("Racer Warm Sand", new Color(0.83f, 0.60f, 0.26f));
        Material forest = Mat("Racer Bug Green", new Color(0.35f, 0.49f, 0.14f));
        paint = id == 0 ? darkBlue : id == 1 ? red : id == 2 || id == 4 ? olive :
            id == 3 || id == 7 ? dustyPink : id == 5 ? grayGreen :
            id == 6 || id == 9 ? wood : id == 8 ? yellow :
            id == 10 ? forest : id == 11 ? darkBlue : black;
        seat = id == 1 ? white : id == 3 ? purple :
            id == 5 ? grayGreen : id == 12 ? black : seat;
        BuildReefRoadster(root,rubber,seat,chrome,white,red,black,orange,id,paint);
    }

    private static void BuildSpongeBob(Transform root, Material yellow,
        Material white, Material brown, Material black, Material blue)
    {
        var source = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Art/ReefDriver.fbx");
        var figure = Object.Instantiate(source, root, false);
        figure.name = "Reef Driver";
        var renderer = figure.GetComponentInChildren<MeshRenderer>();
        var slots = renderer.sharedMaterials;
        var foam = Mat("Reef Porous Skin", Color.white);
        foam.CopyPropertiesFromMaterial(AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Game/Art/Textures/SpongeBody_PBR.mat"));
        foam.SetFloat("_BumpScale", .32f);
        foam.EnableKeyword("_NORMALMAP");
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = slots[i].name switch
            {
                "Foam" => foam,
                "Honey" => Mat("Reef Honey", new Color(.77f,.55f,.07f)),
                "Ink" => black,
                "Linen" => white,
                "Cocoa" => brown,
                "Butter" => yellow,
                "Lagoon" => Mat("Reef Iris", new Color(.1f,.72f,.96f)),
                "Velvet" => Mat("Reef Velvet", new Color(.35f,.055f,.055f)),
                "Rose" => Mat("Reef Tongue", new Color(1f,.36f,.4f)),
                "Peach" => Mat("Reef Blush", new Color(1f,.55f,.34f)),
                "Rust" => Mat("Reef Freckle", new Color(.78f,.18f,.06f)),
                "Ruby" => Mat("Racer Tie Red", new Color(.90f,.08f,.10f)),
                _ => throw new System.InvalidOperationException("Unknown driver material " + slots[i].name)
            };
        }
        renderer.sharedMaterials = slots;
        for (int side = -1; side <= 1; side += 2)
        {
            var shoulder = new Vector3(side*.49f,.438f,-.31f);
            var hand = new Vector3(side*.238f,.30f,.13f);
            var reach = hand - shoulder;
            Part(PrimitiveType.Sphere, "Sponge Sleeve", root, shoulder,
                new Vector3(.184f,.19f,.194f), Quaternion.identity, white);
            Part(PrimitiveType.Capsule, "Sponge Arm", root, (shoulder+hand)*.5f,
                new Vector3(.075f,reach.magnitude*.52f,.075f),
                Quaternion.FromToRotation(Vector3.up,reach),yellow);
            Part(PrimitiveType.Sphere, "Sponge Hand", root, hand,
                new Vector3(.14f,.132f,.14f),Quaternion.identity,yellow);
        }
    }

    private static void BuildPatrick(Transform root, Material pink,
        Material green, Material purple, Material white, Material black)
    {
        PatrickDriver.Build(root, Mat("Patrick Coral Pink", new Color(1f, .52f, .49f)),
            Mat("Patrick Lime Shorts", new Color(.68f, .9f, .32f)),
            Mat("Patrick Shorts Waist Seam", new Color(.39f, .65f, .18f)),
            purple, white, black, Mat("Patrick Smile", new Color(.26f, .045f, .09f)),
            Mat("Patrick Tongue", new Color(1f, .25f, .32f)));
    }

    private static GameObject Part(PrimitiveType primitive, string name, Transform parent,
        Vector3 position, Vector3 scale, Quaternion rotation, Material material)
    {
        GameObject part;
        if (buildingKartParts && primitive == PrimitiveType.Cube)
        {
            part = new GameObject(name);
            part.AddComponent<MeshFilter>().sharedMesh = RoundedKartMesh();
            part.AddComponent<MeshRenderer>();
        }
        else part = GameObject.CreatePrimitive(primitive);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Object.DestroyImmediate(collider);
        return part;
    }

    private static GameObject MeshPart(string name, Transform parent,
        Vector3 position, Vector3 scale, Quaternion rotation,
        Material material, Mesh mesh)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
        return part;
    }

    private static Mesh RoundedKartMesh()
    {
        if (roundedKartMesh != null) return roundedKartMesh;
        const string path = GeneratedFolder + "/RoundedKartBody.asset";
        roundedKartMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (roundedKartMesh != null) return roundedKartMesh;

        const float radius = 0.20f;
        float[] coords = { -1f, -1f + radius * 2f, 1f - radius * 2f, 1f };
        Vector3[] normals = { Vector3.forward, Vector3.back,
            Vector3.right, Vector3.left, Vector3.up, Vector3.down };
        Vector3[] uAxes = { Vector3.right, Vector3.left,
            Vector3.back, Vector3.forward, Vector3.forward, Vector3.right };
        Vector3[] vAxes = { Vector3.up, Vector3.up,
            Vector3.up, Vector3.up, Vector3.right, Vector3.forward };
        List<Vector3> vertices = new List<Vector3>(96);
        List<Vector3> smoothNormals = new List<Vector3>(96);
        List<Vector2> uv = new List<Vector2>(96);
        List<int> triangles = new List<int>(108);
        for (int face = 0; face < normals.Length; face++)
        {
            int start = vertices.Count;
            for (int y = 0; y < coords.Length; y++)
            for (int x = 0; x < coords.Length; x++)
            {
                Vector3 point = (normals[face] + uAxes[face] * coords[x] +
                    vAxes[face] * coords[y]) * 0.5f;
                Vector3 core = new Vector3(
                    Mathf.Clamp(point.x, -0.5f + radius, 0.5f - radius),
                    Mathf.Clamp(point.y, -0.5f + radius, 0.5f - radius),
                    Mathf.Clamp(point.z, -0.5f + radius, 0.5f - radius));
                Vector3 corner = point - core;
                vertices.Add(core + corner.normalized * radius);
                smoothNormals.Add(corner.normalized);
                uv.Add(new Vector2(x / 3f, y / 3f));
            }
            for (int y = 0; y < 3; y++)
            for (int x = 0; x < 3; x++)
            {
                int a = start + y * 4 + x;
                triangles.Add(a); triangles.Add(a + 1); triangles.Add(a + 4);
                triangles.Add(a + 1); triangles.Add(a + 5); triangles.Add(a + 4);
            }
        }
        roundedKartMesh = new Mesh { name = "Rounded Kart Body" };
        roundedKartMesh.SetVertices(vertices);
        roundedKartMesh.SetNormals(smoothNormals);
        roundedKartMesh.SetUVs(0, uv);
        roundedKartMesh.SetTriangles(triangles, 0);
        roundedKartMesh.RecalculateBounds();
        AssetDatabase.CreateAsset(roundedKartMesh, path);
        return roundedKartMesh;
    }

    private static Material Mat(string name, Color color)
    {
        string path = GeneratedFolder + "/" + name.Replace(' ', '_') + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Standard")) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        material.SetFloat("_Metallic", name.Contains("Chrome") ? 0.63f : 0f);
        material.SetFloat("_Glossiness", name.Contains("Chrome") ? 0.70f :
            name.Contains("Rubber") ? 0.07f : 0.28f);
        EditorUtility.SetDirty(material);
        return material;
    }
}
