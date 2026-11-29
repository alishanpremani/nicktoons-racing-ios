using UnityEditor;
using UnityEngine;

/// <summary>Hand-built HD studies of the six private-prototype racers.</summary>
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
        Material chrome = Mat("Racer Chrome", new Color(0.77f, 0.84f, 0.86f));
        Material red = Mat("Racer Tail Red", new Color(0.88f, 0.13f, 0.10f));
        Material darkBlue = Mat("Racer Deep Blue", new Color(0.05f, 0.21f, 0.46f));
        Material olive = Mat("Racer Safari Olive", new Color(0.27f, 0.33f, 0.14f));
        Material dustyPink = Mat("Racer Dusty Pink", new Color(0.91f, 0.48f, 0.58f));
        Material grayGreen = Mat("Racer Gray Green", new Color(0.43f, 0.52f, 0.44f));
        Material purple = Mat("Racer Plum", new Color(0.47f, 0.28f, 0.49f));
        paint = id == 0 ? darkBlue : id == 1 ? red : id == 2 || id == 4 ? olive :
            id == 3 ? dustyPink : grayGreen;
        seat = id == 1 ? white : id == 3 ? purple :
            id == 5 ? grayGreen : seat;
        Part(PrimitiveType.Cube, "Chassis", root, new Vector3(0f, -0.17f, 0f),
            new Vector3(1.32f, 0.34f, 2.05f), Quaternion.identity, paint);
        Part(PrimitiveType.Sphere, "Rounded Front Cowl", root,
            new Vector3(0f, -0.07f, 0.87f), new Vector3(1.04f, 0.28f, 0.55f),
            Quaternion.identity, paint);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Cube, "Side Skirt", root,
                new Vector3(side * 0.67f, -0.22f, -0.06f),
                new Vector3(0.12f, 0.17f, 1.65f), Quaternion.identity, seat);
            Part(PrimitiveType.Sphere, "Front Lamp", root,
                new Vector3(side * 0.38f, -0.02f, 1.21f),
                new Vector3(0.22f, 0.16f, 0.08f), Quaternion.identity, white);
            Part(PrimitiveType.Cube, "Rear Lamp", root,
                new Vector3(side * 0.46f, -0.11f, -1.09f),
                new Vector3(0.26f, 0.12f, 0.055f), Quaternion.identity, red);
            Part(PrimitiveType.Cylinder, "Exhaust Pipe", root,
                new Vector3(side * 0.28f, -0.24f, -1.16f),
                new Vector3(0.085f, 0.16f, 0.085f),
                Quaternion.Euler(90f, 0f, 0f), chrome);
        }
        Part(PrimitiveType.Cube, "Seat", root, new Vector3(0f, 0.08f, -0.34f),
            new Vector3(0.72f, 0.35f, 0.65f), Quaternion.identity, seat);
        Part(PrimitiveType.Cube, "Front Nose", root, new Vector3(0f, -0.07f, 0.9f),
            new Vector3(0.9f, 0.17f, 0.45f), Quaternion.identity, paint);
        Part(PrimitiveType.Cube, "Rear Bumper", root, new Vector3(0f, -0.2f, -1.04f),
            new Vector3(1.48f, 0.16f, 0.16f), Quaternion.identity, chrome);
        Part(PrimitiveType.Cube, "Steering Wheel Rim", root,
            new Vector3(0f, 0.26f, 0.15f), new Vector3(0.44f, 0.07f, 0.13f),
            Quaternion.Euler(25f, 0f, 0f), rubber);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                GameObject wheel = Part(PrimitiveType.Cylinder, "Wheel", root,
                    new Vector3(side * 0.73f, -0.25f, axle * 0.67f),
                    new Vector3(id == 1 || id == 4 ? 0.54f : 0.49f,
                        0.20f, id == 1 || id == 4 ? 0.54f : 0.49f),
                    Quaternion.Euler(0f, 0f, 90f), id == 0 ? darkBlue : rubber);
                // Offset spoke makes the spin readable from the chase camera.
                Part(PrimitiveType.Cube, "Wheel Spoke", wheel.transform,
                    new Vector3(0f, -side * 1.07f, 0.46f),
                    new Vector3(0.16f, 0.08f, 0.32f),
                    Quaternion.identity, seat);
                Part(PrimitiveType.Cylinder, "Wheel Hub", wheel.transform,
                    new Vector3(0f, -side * 1.08f, 0f),
                    new Vector3(0.12f, 0.06f, 0.12f),
                    Quaternion.identity, chrome);
            }
        }

        // A few readable body features distinguish the six karts at chase distance.
        switch (id)
        {
            case 0:
                Part(PrimitiveType.Sphere, "Orange Sponge Kart Nose", root,
                    new Vector3(0f, -0.01f, 1.13f),
                    new Vector3(0.96f, 0.43f, 0.48f), Quaternion.identity, orange);
                Part(PrimitiveType.Cube, "Blue Open Frame", root,
                    new Vector3(0f, 0.13f, -0.81f),
                    new Vector3(1.20f, 0.12f, 0.19f), Quaternion.identity, darkBlue);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Cube, "Blue Frame Rail", root,
                        new Vector3(side * 0.58f, 0.18f, -0.25f),
                        new Vector3(0.10f, 0.17f, 1.12f), Quaternion.identity, darkBlue);
                break;
            case 1:
                Part(PrimitiveType.Cube, "White Wedge Hood", root,
                    new Vector3(0f, -0.02f, 0.91f),
                    new Vector3(0.96f, 0.22f, 0.76f),
                    Quaternion.Euler(-8f, 0f, 0f), white);
                Part(PrimitiveType.Cube, "Silver Pointed Nose", root,
                    new Vector3(0f, -0.10f, 1.30f),
                    new Vector3(0.21f, 0.32f, 0.36f), Quaternion.identity, chrome);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Cube, "Red Wedge Wing", root,
                        new Vector3(side * 0.38f, -0.11f, 1.04f),
                        new Vector3(0.28f, 0.14f, 0.50f),
                        Quaternion.Euler(0f, side * 11f, 0f), red);
                break;
            case 2:
                Part(PrimitiveType.Cube, "Olive Buggy Bonnet", root,
                    new Vector3(0f, 0.02f, 0.80f),
                    new Vector3(1.02f, 0.22f, 0.77f), Quaternion.identity, olive);
                Part(PrimitiveType.Cube, "Purple Buggy Bumper", root,
                    new Vector3(0f, -0.13f, 1.23f),
                    new Vector3(1.30f, 0.22f, 0.14f), Quaternion.identity, purple);
                Part(PrimitiveType.Cube, "Blue Dashboard", root,
                    new Vector3(0f, 0.25f, 0.23f),
                    new Vector3(0.82f, 0.11f, 0.19f), Quaternion.identity, blue);
                break;
            case 3:
                Part(PrimitiveType.Sphere, "Rounded Pink Hood", root,
                    new Vector3(0f, 0.05f, 0.86f),
                    new Vector3(0.99f, 0.34f, 0.69f), Quaternion.identity, dustyPink);
                for (int side = -1; side <= 1; side += 2)
                {
                    Part(PrimitiveType.Cube, "Tall Curved Side Rail", root,
                        new Vector3(side * 0.60f, 0.37f, -0.24f),
                        new Vector3(0.12f, 0.77f, 1.35f),
                        Quaternion.Euler(side * 7f, 0f, side * -8f), dustyPink);
                    Part(PrimitiveType.Sphere, "Scroll Rail Tip", root,
                        new Vector3(side * 0.60f, 0.70f, 0.37f),
                        new Vector3(0.18f, 0.20f, 0.18f), Quaternion.identity, dustyPink);
                }
                Part(PrimitiveType.Cube, "Pink Rear Crest", root,
                    new Vector3(0f, 0.40f, -0.87f),
                    new Vector3(0.96f, 0.52f, 0.12f), Quaternion.identity, dustyPink);
                break;
            case 4:
                Part(PrimitiveType.Cube, "Safari Jeep Nose", root,
                    new Vector3(0f, 0.02f, 0.91f),
                    new Vector3(1.16f, 0.42f, 0.53f), Quaternion.identity, olive);
                Part(PrimitiveType.Cube, "Dark Upright Grille", root,
                    new Vector3(0f, 0.02f, 1.21f),
                    new Vector3(0.62f, 0.40f, 0.05f), Quaternion.identity, rubber);
                for (int slat = -2; slat <= 2; slat++)
                    Part(PrimitiveType.Cube, "Jeep Grille Slat", root,
                        new Vector3(slat * 0.10f, 0.02f, 1.25f),
                        new Vector3(0.025f, 0.32f, 0.025f), Quaternion.identity, chrome);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Sphere, "Round Jeep Headlamp", root,
                        new Vector3(side * 0.48f, 0.12f, 1.23f),
                        new Vector3(0.26f, 0.26f, 0.10f), Quaternion.identity, white);
                Part(PrimitiveType.Cube, "Safari Roll Bar", root,
                    new Vector3(0f, 0.31f, -0.75f),
                    new Vector3(0.83f, 0.10f, 0.12f), Quaternion.identity, chrome);
                break;
            case 5:
                Part(PrimitiveType.Cube, "Boxy Van Front", root,
                    new Vector3(0f, 0.20f, 0.81f),
                    new Vector3(1.20f, 0.76f, 0.71f), Quaternion.identity, grayGreen);
                Part(PrimitiveType.Cube, "Van Windshield", root,
                    new Vector3(0f, 0.52f, 1.19f),
                    new Vector3(0.82f, 0.31f, 0.05f), Quaternion.identity, darkBlue);
                Part(PrimitiveType.Cube, "Van Grille", root,
                    new Vector3(0f, -0.10f, 1.21f),
                    new Vector3(0.56f, 0.16f, 0.06f), Quaternion.identity, chrome);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Sphere, "Van Round Lamp", root,
                        new Vector3(side * 0.48f, 0f, 1.22f),
                        new Vector3(0.20f, 0.19f, 0.08f), Quaternion.identity, white);
                break;
        }
    }

    private static void BuildSpongeBob(Transform root, Material yellow,
        Material white, Material brown, Material black, Material blue)
    {
        Material red = Mat("Racer Tie Red", new Color(0.90f, 0.08f, 0.10f));
        Material pore = Mat("Sponge Pore Ochre", new Color(0.64f, 0.54f, 0.08f));
        Part(PrimitiveType.Cube, "Square Sponge Body", root,
            new Vector3(0f, 0.66f, -0.34f), new Vector3(0.90f, 1.00f, 0.44f),
            Quaternion.identity, yellow);
        Part(PrimitiveType.Cube, "White Shirt", root,
            new Vector3(0f, 0.24f, -0.34f), new Vector3(0.92f, 0.18f, 0.46f),
            Quaternion.identity, white);
        Part(PrimitiveType.Cube, "Brown Shorts", root,
            new Vector3(0f, 0.10f, -0.34f), new Vector3(0.93f, 0.13f, 0.46f),
            Quaternion.identity, brown);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.22f;
            Part(PrimitiveType.Sphere, "Large Oval Eye", root,
                new Vector3(x, 0.82f, -0.07f),
                new Vector3(0.28f, 0.34f, 0.13f), Quaternion.identity, white);
            Part(PrimitiveType.Sphere, "Blue Iris", root,
                new Vector3(x, 0.81f, 0.008f),
                new Vector3(0.15f, 0.17f, 0.055f), Quaternion.identity, blue);
            Part(PrimitiveType.Sphere, "Small Pupil", root,
                new Vector3(x, 0.81f, 0.044f),
                new Vector3(0.075f, 0.09f, 0.035f), Quaternion.identity, black);
            Part(PrimitiveType.Capsule, "Long Sponge Arm", root,
                new Vector3(side * 0.51f, 0.44f, -0.31f),
                new Vector3(0.12f, 0.27f, 0.12f),
                Quaternion.Euler(0f, 0f, side * 26f), yellow);
            Part(PrimitiveType.Sphere, "Sponge Hand", root,
                new Vector3(side * 0.64f, 0.25f, -0.31f),
                new Vector3(0.15f, 0.13f, 0.13f), Quaternion.identity, yellow);
            Part(PrimitiveType.Cube, "White Shirt Collar", root,
                new Vector3(side * 0.12f, 0.35f, -0.08f),
                new Vector3(0.18f, 0.12f, 0.04f),
                Quaternion.Euler(0f, 0f, side * 22f), white);
        }
        Part(PrimitiveType.Sphere, "Long Yellow Nose", root,
            new Vector3(0f, 0.64f, 0.01f),
            new Vector3(0.15f, 0.13f, 0.28f), Quaternion.identity, yellow);
        Part(PrimitiveType.Cube, "Wide Smile", root,
            new Vector3(0f, 0.46f, -0.07f),
            new Vector3(0.49f, 0.10f, 0.035f), Quaternion.identity, brown);
        Part(PrimitiveType.Cube, "Front Tie", root,
            new Vector3(0f, 0.25f, -0.08f),
            new Vector3(0.08f, 0.20f, 0.04f), Quaternion.identity, red);
        for (int i = 0; i < 7; i++)
        {
            float x = ((i * 37) % 7 - 3) * 0.12f;
            float y = 0.46f + ((i * 11) % 5) * 0.12f;
            Part(PrimitiveType.Sphere, "Back Sponge Pore", root,
                new Vector3(x, y, -0.575f),
                new Vector3(0.08f + i % 2 * 0.03f, 0.07f, 0.018f),
                Quaternion.identity, pore);
        }
    }

    private static void BuildPatrick(Transform root, Material pink,
        Material green, Material purple, Material white, Material black)
    {
        Part(PrimitiveType.Sphere, "Starfish Body", root,
            new Vector3(0f, 0.54f, -0.34f), new Vector3(0.77f, 0.80f, 0.48f),
            Quaternion.identity, pink);
        Part(PrimitiveType.Sphere, "Green Shorts", root,
            new Vector3(0f, 0.20f, -0.34f), new Vector3(0.80f, 0.30f, 0.50f),
            Quaternion.identity, green);
        Part(PrimitiveType.Capsule, "Tall Pointed Star Tip", root,
            new Vector3(0f, 1.09f, -0.34f), new Vector3(0.24f, 0.56f, 0.27f),
            Quaternion.identity, pink);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Capsule, "Outstretched Star Arm", root,
                new Vector3(side * 0.50f, 0.56f, -0.32f),
                new Vector3(0.23f, 0.42f, 0.26f),
                Quaternion.Euler(0f, 0f, side * -68f), pink);
            Part(PrimitiveType.Capsule, "Lower Star Point", root,
                new Vector3(side * 0.27f, 0.16f, -0.34f),
                new Vector3(0.22f, 0.24f, 0.24f),
                Quaternion.Euler(0f, 0f, side * 16f), pink);
            Part(PrimitiveType.Sphere, "Purple Shorts Flower", root,
                new Vector3(side * 0.23f, 0.16f, -0.60f),
                new Vector3(0.14f, 0.10f, 0.025f), Quaternion.identity, purple);
        }
        Eyes(root, 0.78f, -0.04f, 0.16f, white, black);
        Part(PrimitiveType.Cube, "Patrick Grin", root,
            new Vector3(0f, 0.55f, -0.07f),
            new Vector3(0.35f, 0.07f, 0.04f), Quaternion.identity, black);
    }

    private static void BuildTommy(Transform root, Material skin, Material blue,
        Material white, Material black)
    {
        Material red = Mat("Racer Shoe Red", new Color(0.84f, 0.17f, 0.11f));
        Part(PrimitiveType.Cube, "Blue Shirt", root,
            new Vector3(0f, 0.26f, -0.35f), new Vector3(0.63f, 0.40f, 0.40f),
            Quaternion.identity, blue);
        Part(PrimitiveType.Cube, "White Diaper Back", root,
            new Vector3(0f, 0.12f, -0.57f),
            new Vector3(0.61f, 0.19f, 0.07f), Quaternion.identity, white);
        Part(PrimitiveType.Sphere, "Baby Head", root,
            new Vector3(0f, 0.72f, -0.35f), new Vector3(0.83f, 0.72f, 0.65f),
            Quaternion.identity, skin);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, "Baby Ear", root,
                new Vector3(side * 0.44f, 0.67f, -0.34f),
                new Vector3(0.22f, 0.27f, 0.16f), Quaternion.identity, skin);
            Part(PrimitiveType.Capsule, "Blue Sleeve", root,
                new Vector3(side * 0.38f, 0.30f, -0.31f),
                new Vector3(0.13f, 0.17f, 0.14f),
                Quaternion.Euler(0f, 0f, side * -35f), blue);
            Part(PrimitiveType.Sphere, "Baby Hand", root,
                new Vector3(side * 0.47f, 0.18f, -0.30f),
                new Vector3(0.14f, 0.12f, 0.14f), Quaternion.identity, skin);
            Part(PrimitiveType.Sphere, "Red Shoe", root,
                new Vector3(side * 0.25f, 0.05f, -0.02f),
                new Vector3(0.23f, 0.15f, 0.31f), Quaternion.identity, red);
        }
        Eyes(root, 0.75f, 0.00f, 0.18f, white, black);
        Part(PrimitiveType.Sphere, "Baby Nose", root,
            new Vector3(0f, 0.57f, 0.025f),
            new Vector3(0.16f, 0.11f, 0.10f), Quaternion.identity, skin);
        Part(PrimitiveType.Cube, "Short Baby Mouth", root,
            new Vector3(0f, 0.46f, -0.01f),
            new Vector3(0.18f, 0.045f, 0.025f), Quaternion.identity, black);
        for (int i = -1; i <= 1; i++)
            Part(PrimitiveType.Cube, "Small Hair Wisp", root,
                new Vector3(i * 0.09f, 1.08f, -0.37f),
                new Vector3(0.045f, 0.13f, 0.05f),
                Quaternion.Euler(0f, 0f, i * -22f), black);
    }

    private static void BuildAngelica(Transform root, Material skin,
        Material yellow, Material purple, Material pink, Material white, Material black)
    {
        Material red = Mat("Racer Hair Bow Red", new Color(0.87f, 0.15f, 0.24f));
        Part(PrimitiveType.Cube, "Purple Dress", root,
            new Vector3(0f, 0.28f, -0.36f), new Vector3(0.72f, 0.46f, 0.45f),
            Quaternion.identity, purple);
        Part(PrimitiveType.Sphere, "Face", root,
            new Vector3(0f, 0.76f, -0.36f), new Vector3(0.64f, 0.57f, 0.52f),
            Quaternion.identity, skin);
        Part(PrimitiveType.Cube, "Broad Yellow Back Hair", root,
            new Vector3(0f, 0.91f, -0.55f),
            new Vector3(0.82f, 0.54f, 0.26f), Quaternion.identity, yellow);
        Part(PrimitiveType.Sphere, "Rounded Hair Crown", root,
            new Vector3(0f, 1.03f, -0.41f), new Vector3(0.79f, 0.31f, 0.56f),
            Quaternion.identity, yellow);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Capsule, "Wide Pigtail", root,
                new Vector3(side * 0.53f, 1.04f, -0.42f),
                new Vector3(0.25f, 0.37f, 0.28f),
                Quaternion.Euler(0f, 0f, side * -45f), yellow);
            Part(PrimitiveType.Sphere, "Red Hair Tie", root,
                new Vector3(side * 0.45f, 1.07f, -0.43f),
                new Vector3(0.18f, 0.13f, 0.17f), Quaternion.identity, red);
            Part(PrimitiveType.Cube, "Back Hair Spike", root,
                new Vector3(side * 0.31f, 0.72f, -0.65f),
                new Vector3(0.20f, 0.24f, 0.10f),
                Quaternion.Euler(0f, 0f, side * -28f), yellow);
            Part(PrimitiveType.Sphere, "Purple Dress Sleeve", root,
                new Vector3(side * 0.38f, 0.39f, -0.34f),
                new Vector3(0.25f, 0.21f, 0.22f), Quaternion.identity, purple);
        }
        Eyes(root, 0.77f, -0.075f, 0.15f, white, black);
        Part(PrimitiveType.Cube, "Purple Front Bow", root,
            new Vector3(0f, 0.38f, -0.12f),
            new Vector3(0.26f, 0.12f, 0.05f), Quaternion.identity, pink);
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
