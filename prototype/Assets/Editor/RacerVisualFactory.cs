using UnityEditor;
using UnityEngine;

/// <summary>Private, low-poly likeness blockouts. Replace after PS1 frame capture.</summary>
public static class RacerVisualFactory
{
    private const string GeneratedFolder = "Assets/Game/Generated";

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
        Material skin = Mat("Racer Skin", new Color(1f, 0.77f, 0.59f));

        GameObject kartBody = new GameObject("Kart Visual");
        kartBody.transform.SetParent(visual.transform, false);
        GameObject driverBody = new GameObject("Driver Visual");
        driverBody.transform.SetParent(visual.transform, false);
        BuildKart(kartBody.transform, racerId, paint, rubber, seat, white, yellow, blue, orange);
        switch (racerId)
        {
            case 0: BuildSpongeBob(driverBody.transform, yellow, white, brown, black, blue); break;
            case 1: BuildPatrick(driverBody.transform, pink, green, purple, white, black); break;
            case 2: BuildTommy(driverBody.transform, skin, blue, white, black); break;
            case 3: BuildAngelica(driverBody.transform, skin, yellow, purple, pink, white, black); break;
            case 4: BuildDarwin(driverBody.transform, brown, skin, blue, white, black); break;
            default: BuildCatDog(driverBody.transform, orange, yellow, purple, white, black); break;
        }
        kart.gameObject.AddComponent<KartVisualAnimator>();
        return identity;
    }

    private static void BuildKart(Transform root, int id, Material paint,
        Material rubber, Material seat, Material white, Material yellow,
        Material blue, Material orange)
    {
        Part(PrimitiveType.Cube, "Chassis", root, new Vector3(0f, -0.17f, 0f),
            new Vector3(1.28f, 0.38f, 2.0f), Quaternion.identity, paint);
        Part(PrimitiveType.Cube, "Seat", root, new Vector3(0f, 0.08f, -0.34f),
            new Vector3(0.72f, 0.35f, 0.65f), Quaternion.identity, seat);
        Part(PrimitiveType.Cube, "Front Nose", root, new Vector3(0f, -0.07f, 0.9f),
            new Vector3(0.9f, 0.17f, 0.45f), Quaternion.identity, paint);
        Part(PrimitiveType.Cube, "Rear Bumper", root, new Vector3(0f, -0.2f, -1.04f),
            new Vector3(1.36f, 0.15f, 0.16f), Quaternion.identity, seat);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = Part(PrimitiveType.Cylinder, "Wheel", root,
                    new Vector3(side * 0.73f, -0.25f, axle * 0.67f),
                    new Vector3(0.45f, 0.19f, 0.45f),
                    Quaternion.Euler(0f, 0f, 90f), rubber);
                // Offset spoke makes the spin readable from the chase camera.
                Part(PrimitiveType.Cube, "Wheel Spoke", wheel.transform,
                    new Vector3(0f, -side * 1.07f, 0.46f),
                    new Vector3(0.16f, 0.08f, 0.32f),
                    Quaternion.identity, seat);
            }
        }

        // A few readable body features distinguish the six karts at chase distance.
        switch (id)
        {
            case 0:
                Part(PrimitiveType.Cube, "Square Front", root,
                    new Vector3(0f, 0.04f, 1.12f), new Vector3(0.86f, 0.5f, 0.16f),
                    Quaternion.identity, yellow);
                Part(PrimitiveType.Cube, "White Rear Stripe", root,
                    new Vector3(0f, -0.04f, -0.98f), new Vector3(0.9f, 0.18f, 0.05f),
                    Quaternion.identity, white);
                break;
            case 1:
                Part(PrimitiveType.Sphere, "Round Nose", root,
                    new Vector3(0f, -0.04f, 1.0f), new Vector3(0.85f, 0.35f, 0.7f),
                    Quaternion.identity, orange);
                break;
            case 2:
                Part(PrimitiveType.Cube, "Blue Bonnet", root,
                    new Vector3(0f, 0.03f, 0.78f), new Vector3(0.85f, 0.2f, 0.72f),
                    Quaternion.identity, blue);
                break;
            case 3:
                Part(PrimitiveType.Cube, "High Rear Fin", root,
                    new Vector3(0f, 0.12f, -1.01f), new Vector3(1.17f, 0.46f, 0.12f),
                    Quaternion.identity, paint);
                break;
            case 4:
                Part(PrimitiveType.Cube, "Safari Front", root,
                    new Vector3(0f, 0.04f, 0.88f), new Vector3(1.1f, 0.23f, 0.48f),
                    Quaternion.identity, orange);
                break;
            case 5:
                Part(PrimitiveType.Cube, "Split Nose", root,
                    new Vector3(-0.28f, 0.02f, 0.9f), new Vector3(0.55f, 0.26f, 0.58f),
                    Quaternion.identity, orange);
                Part(PrimitiveType.Cube, "Split Nose", root,
                    new Vector3(0.28f, 0.02f, 0.9f), new Vector3(0.55f, 0.26f, 0.58f),
                    Quaternion.identity, blue);
                break;
        }
    }

    private static void BuildSpongeBob(Transform root, Material yellow,
        Material white, Material brown, Material black, Material blue)
    {
        Part(PrimitiveType.Cube, "Square Sponge Body", root,
            new Vector3(0f, 0.51f, -0.34f), new Vector3(0.72f, 0.77f, 0.42f),
            Quaternion.identity, yellow);
        Part(PrimitiveType.Cube, "White Shirt", root,
            new Vector3(0f, 0.24f, -0.34f), new Vector3(0.74f, 0.18f, 0.44f),
            Quaternion.identity, white);
        Part(PrimitiveType.Cube, "Brown Shorts", root,
            new Vector3(0f, 0.12f, -0.34f), new Vector3(0.75f, 0.12f, 0.45f),
            Quaternion.identity, brown);
        Eyes(root, 0.64f, -0.1f, 0.18f, white, blue);
        Part(PrimitiveType.Cube, "Back Sponge Pores", root,
            new Vector3(0f, 0.61f, -0.57f), new Vector3(0.35f, 0.12f, 0.02f),
            Quaternion.identity, brown);
    }

    private static void BuildPatrick(Transform root, Material pink,
        Material green, Material purple, Material white, Material black)
    {
        Part(PrimitiveType.Sphere, "Starfish Body", root,
            new Vector3(0f, 0.44f, -0.34f), new Vector3(0.68f, 0.68f, 0.43f),
            Quaternion.identity, pink);
        Part(PrimitiveType.Cube, "Green Shorts", root,
            new Vector3(0f, 0.16f, -0.34f), new Vector3(0.65f, 0.2f, 0.48f),
            Quaternion.identity, green);
        Part(PrimitiveType.Sphere, "Star Point", root,
            new Vector3(0f, 0.93f, -0.34f), new Vector3(0.32f, 0.65f, 0.35f),
            Quaternion.identity, pink);
        for (int side = -1; side <= 1; side += 2)
            Part(PrimitiveType.Sphere, "Star Arm", root,
                new Vector3(side * 0.43f, 0.43f, -0.33f),
                new Vector3(0.42f, 0.25f, 0.31f), Quaternion.identity, pink);
        Eyes(root, 0.66f, -0.1f, 0.16f, white, black);
        Part(PrimitiveType.Cube, "Shorts Detail", root,
            new Vector3(0f, 0.17f, -0.61f), new Vector3(0.35f, 0.07f, 0.02f),
            Quaternion.identity, purple);
    }

    private static void BuildTommy(Transform root, Material skin, Material blue,
        Material white, Material black)
    {
        Part(PrimitiveType.Cube, "Blue Shirt", root,
            new Vector3(0f, 0.26f, -0.35f), new Vector3(0.52f, 0.35f, 0.38f),
            Quaternion.identity, blue);
        Part(PrimitiveType.Sphere, "Baby Head", root,
            new Vector3(0f, 0.66f, -0.35f), new Vector3(0.66f, 0.61f, 0.59f),
            Quaternion.identity, skin);
        Eyes(root, 0.68f, -0.04f, 0.14f, white, black);
        Part(PrimitiveType.Sphere, "Hair Tuft", root,
            new Vector3(0.04f, 0.98f, -0.35f), new Vector3(0.2f, 0.18f, 0.18f),
            Quaternion.identity, black);
    }

    private static void BuildAngelica(Transform root, Material skin,
        Material yellow, Material purple, Material pink, Material white, Material black)
    {
        Part(PrimitiveType.Cube, "Purple Dress", root,
            new Vector3(0f, 0.27f, -0.36f), new Vector3(0.68f, 0.44f, 0.43f),
            Quaternion.identity, purple);
        Part(PrimitiveType.Sphere, "Face", root,
            new Vector3(0f, 0.72f, -0.36f), new Vector3(0.58f, 0.52f, 0.5f),
            Quaternion.identity, skin);
        Part(PrimitiveType.Sphere, "Hair Cap", root,
            new Vector3(0f, 0.89f, -0.43f), new Vector3(0.7f, 0.35f, 0.52f),
            Quaternion.identity, yellow);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, "Pigtail", root,
                new Vector3(side * 0.43f, 0.89f, -0.43f),
                new Vector3(0.32f, 0.36f, 0.32f), Quaternion.identity, yellow);
            Part(PrimitiveType.Sphere, "Hair Bow", root,
                new Vector3(side * 0.43f, 1.06f, -0.43f),
                new Vector3(0.2f, 0.12f, 0.16f), Quaternion.identity, pink);
        }
        Eyes(root, 0.75f, -0.1f, 0.13f, white, black);
    }

    private static void BuildDarwin(Transform root, Material brown,
        Material skin, Material blue, Material white, Material black)
    {
        Part(PrimitiveType.Cube, "Safari Vest", root,
            new Vector3(0f, 0.28f, -0.35f), new Vector3(0.62f, 0.42f, 0.45f),
            Quaternion.identity, blue);
        Part(PrimitiveType.Sphere, "Chimp Head", root,
            new Vector3(0f, 0.7f, -0.36f), new Vector3(0.7f, 0.64f, 0.59f),
            Quaternion.identity, brown);
        for (int side = -1; side <= 1; side += 2)
            Part(PrimitiveType.Sphere, "Ear", root,
                new Vector3(side * 0.39f, 0.72f, -0.36f),
                new Vector3(0.28f, 0.32f, 0.2f), Quaternion.identity, skin);
        Part(PrimitiveType.Sphere, "Muzzle", root,
            new Vector3(0f, 0.54f, -0.02f), new Vector3(0.4f, 0.25f, 0.21f),
            Quaternion.identity, skin);
        Eyes(root, 0.78f, -0.06f, 0.15f, white, black);
    }

    private static void BuildCatDog(Transform root, Material orange,
        Material yellow, Material purple, Material white, Material black)
    {
        Part(PrimitiveType.Cube, "Long Joined Body", root,
            new Vector3(0f, 0.3f, -0.35f), new Vector3(0.75f, 0.34f, 0.75f),
            Quaternion.identity, yellow);
        Part(PrimitiveType.Sphere, "Cat Head", root,
            new Vector3(-0.23f, 0.64f, -0.52f), new Vector3(0.45f, 0.45f, 0.43f),
            Quaternion.identity, orange);
        Part(PrimitiveType.Sphere, "Dog Head", root,
            new Vector3(0.23f, 0.61f, -0.2f), new Vector3(0.48f, 0.44f, 0.49f),
            Quaternion.identity, yellow);
        for (int side = -1; side <= 1; side += 2)
            Part(PrimitiveType.Cube, "Cat Ear", root,
                new Vector3(-0.23f + side * 0.16f, 0.92f, -0.51f),
                new Vector3(0.16f, 0.25f, 0.13f),
                Quaternion.Euler(0f, 0f, side * -20f), orange);
        Part(PrimitiveType.Sphere, "Dog Nose", root,
            new Vector3(0.23f, 0.58f, 0.12f), new Vector3(0.22f, 0.18f, 0.15f),
            Quaternion.identity, black);
        Part(PrimitiveType.Cube, "Joined Stripe", root,
            new Vector3(0f, 0.38f, -0.74f), new Vector3(0.54f, 0.11f, 0.02f),
            Quaternion.identity, purple);
    }

    private static void Eyes(Transform root, float y, float z,
        float separation, Material white, Material pupil)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, "Eye", root,
                new Vector3(side * separation, y, z),
                new Vector3(0.2f, 0.23f, 0.1f), Quaternion.identity, white);
            Part(PrimitiveType.Sphere, "Pupil", root,
                new Vector3(side * separation, y, z + 0.065f),
                new Vector3(0.09f, 0.11f, 0.04f), Quaternion.identity, pupil);
        }
    }

    private static GameObject Part(PrimitiveType primitive, string name, Transform parent,
        Vector3 position, Vector3 scale, Quaternion rotation, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        return part;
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
        EditorUtility.SetDirty(material);
        return material;
    }
}
