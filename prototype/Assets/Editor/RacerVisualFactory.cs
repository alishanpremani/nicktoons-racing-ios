using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Hand-built HD studies of the thirteen private-prototype racers.</summary>
public static class RacerVisualFactory
{
    private const string GeneratedFolder = "Assets/Game/Generated";
    private static bool buildingKartParts;
    private static Mesh roundedKartMesh;
    private static Mesh sweptKartMesh;
    private static Mesh pointedTipMesh;
    private static Mesh patrickStarMesh;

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
        buildingKartParts = true;
        BuildKart(kartBody.transform, racerId, paint, rubber, seat, white, yellow, blue, orange);
        buildingKartParts = false;
        switch (racerId)
        {
            case 0: BuildSpongeBob(driverBody.transform, yellow, white, brown, black, blue); break;
            case 1: BuildPatrick(driverBody.transform, pink, green, purple, white, black); break;
            case 2: BuildTommy(driverBody.transform, skin, blue, white, black); break;
            case 3: BuildAngelica(driverBody.transform, skin, yellow, purple, pink, white, black); break;
            case 4: BuildDarwin(driverBody.transform, brown, skin, blue, white, black); break;
            case 5: BuildCatDog(driverBody.transform, orange, yellow, purple, white, black); break;
            case 6: BuildArnold(driverBody.transform, skin, yellow, blue, brown, white, black); break;
            case 7: BuildHelga(driverBody.transform, skin, yellow, pink, Mat("Racer Helga Bow", new Color(0.85f, 0.20f, 0.23f)), white, black); break;
            case 8: BuildEliza(driverBody.transform, skin, orange, yellow, white, black); break;
            case 9: BuildBeavers(driverBody.transform, brown, orange, skin, white, black); break;
            case 10: BuildIckis(driverBody.transform, purple, yellow, white, black); break;
            case 11: BuildStimpy(driverBody.transform, orange, white, blue, black); break;
            case 12: BuildMysteryRider(driverBody.transform, black, blue); break;
        }
        BuildDrivingHands(driverBody.transform, racerId, skin, brown,
            orange, yellow, black);
        // The phone chase camera made the shared buggy read larger than most
        // drivers. Scale only the visual figure, keeping the kart collider and
        // steering geometry unchanged. Patrick already has broad star arms.
        float driverScale = racerId == 1 ? 1.10f :
            racerId == 0 || racerId == 5 ? 1.14f : 1.18f;
        driverBody.transform.localScale = Vector3.one * driverScale;
        driverBody.transform.localPosition = new Vector3(0f, 0.045f, 0.02f);
        kart.gameObject.AddComponent<KartVisualAnimator>();
        return identity;
    }

    private static void BuildDrivingHands(Transform root, int id,
        Material skin, Material brown, Material orange, Material yellow,
        Material black)
    {
        // Several earlier figures had floating heads and no arms in the rear
        // camera. Add a shared low-profile steering pose only where individual
        // character builders do not already supply arms.
        if (id == 0 || id == 1 || id == 2 || id == 10 || id == 11) return;
        for (int side = -1; side <= 1; side += 2)
        {
            Material limb = id == 4 ? brown : id == 5 ?
                (side < 0 ? orange : yellow) : id == 9 ?
                (side < 0 ? orange : brown) : id == 12 ? black : skin;
            Vector3 shoulder = new Vector3(side * 0.36f, 0.42f, -0.31f);
            Vector3 hand = new Vector3(side * 0.23f, 0.27f, 0.12f);
            Vector3 span = hand - shoulder;
            Part(PrimitiveType.Sphere, "Driver Shoulder", root, shoulder,
                new Vector3(0.23f, 0.23f, 0.22f), Quaternion.identity, limb);
            Part(PrimitiveType.Capsule, "Driver Forearm to Wheel", root,
                (shoulder + hand) * 0.5f,
                new Vector3(0.13f, span.magnitude * 0.52f, 0.13f),
                Quaternion.FromToRotation(Vector3.up, span), limb);
            Part(PrimitiveType.Sphere, "Driver Hand on Wheel", root, hand,
                new Vector3(0.16f, 0.14f, 0.15f), Quaternion.identity, limb);
        }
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
        Material accent = id == 0 ? orange : id == 1 ? white :
            id == 2 ? purple : id == 3 ? yellow : id == 4 ? sand :
            id == 5 ? orange : id == 6 ? blue : id == 7 ? dustyPink :
            id == 8 ? red : id == 9 ? sand : id == 10 ? yellow :
            id == 11 ? yellow : blue;
        paint = id == 0 ? darkBlue : id == 1 ? red : id == 2 || id == 4 ? olive :
            id == 3 || id == 7 ? dustyPink : id == 5 ? grayGreen :
            id == 6 || id == 9 ? wood : id == 8 ? yellow :
            id == 10 ? forest : id == 11 ? darkBlue : black;
        seat = id == 1 ? white : id == 3 ? purple :
            id == 5 ? grayGreen : id == 12 ? black : seat;
        // The PS1 chase view reads as a shallow open buggy with visible road
        // between the side rails. Keep the physics box on the kart root; this
        // is visual geometry only.
        MeshPart("Swept Kart Shell", root, Vector3.zero, Vector3.one,
            Quaternion.identity, paint, SweptKartMesh());
        Part(PrimitiveType.Sphere, "Rounded Front Cowl", root,
            new Vector3(0f, -0.07f, 0.87f), new Vector3(1.04f, 0.28f, 0.55f),
            Quaternion.identity, paint);
        Part(PrimitiveType.Sphere, "Rear Molded Cowling", root,
            new Vector3(0f, -0.03f, -0.83f), new Vector3(1.22f, 0.32f, 0.56f),
            Quaternion.identity, paint);
        // This raised two-tone deck occupies a large part of the rear chase
        // view. The old uninterrupted oval cowling obscured kart identity.
        Part(PrimitiveType.Sphere, "Swept Rear Engine Deck", root,
            new Vector3(0f, 0.09f, -0.87f), new Vector3(1.01f, 0.25f, 0.58f),
            Quaternion.identity, paint);
        Part(PrimitiveType.Sphere, "Swept Rear Engine Color Insert", root,
            new Vector3(0f, 0.215f, -0.87f), new Vector3(0.76f, 0.025f, 0.40f),
            Quaternion.identity, accent);
        Part(PrimitiveType.Cube, "Undertray", root,
            new Vector3(0f, -0.31f, 0.01f), new Vector3(1.04f, 0.09f, 1.84f),
            Quaternion.identity, black);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, "Swept Rear Shoulder Cowl", root,
                new Vector3(side * 0.53f, 0.13f, -0.70f),
                new Vector3(0.28f, 0.24f, 0.57f),
                Quaternion.Euler(0f, side * -8f, 0f), paint);
            Part(PrimitiveType.Sphere, "Swept Rear Shoulder Stripe", root,
                new Vector3(side * 0.53f, 0.255f, -0.70f),
                new Vector3(0.15f, 0.015f, 0.38f), Quaternion.identity, accent);
            Part(PrimitiveType.Sphere, "Low Sculpted Side Pod", root,
                new Vector3(side * 0.53f, -0.16f, 0.01f),
                new Vector3(0.30f, 0.22f, 1.52f), Quaternion.identity, paint);
            Part(PrimitiveType.Sphere, "Front Rounded Fender", root,
                new Vector3(side * 0.61f, -0.06f, 0.67f),
                new Vector3(0.42f, 0.31f, 0.53f), Quaternion.identity, paint);
            Part(PrimitiveType.Sphere, "Rear Rounded Fender", root,
                new Vector3(side * 0.61f, -0.06f, -0.68f),
                new Vector3(0.43f, 0.32f, 0.55f), Quaternion.identity, paint);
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
            Part(PrimitiveType.Cube, "Side Trim", root,
                new Vector3(side * 0.68f, -0.14f, 0.02f),
                new Vector3(0.035f, 0.045f, 1.25f), Quaternion.identity, chrome);
        }
        Part(PrimitiveType.Cube, "Seat", root, new Vector3(0f, 0.08f, -0.34f),
            new Vector3(0.72f, 0.35f, 0.65f), Quaternion.identity, seat);
        Part(PrimitiveType.Sphere, "Front Nose", root, new Vector3(0f, -0.07f, 0.9f),
            new Vector3(0.9f, 0.17f, 0.45f), Quaternion.identity, paint);
        Part(PrimitiveType.Sphere, "Low Rear Transom", root,
            new Vector3(0f, -0.16f, -0.97f),
            new Vector3(1.26f, 0.24f, 0.17f), Quaternion.identity, paint);
        Part(PrimitiveType.Cube, "Rear Engine Dark Inset", root,
            new Vector3(0f, -0.08f, -1.135f),
            new Vector3(0.73f, 0.18f, 0.045f), Quaternion.identity, black);
        for (int slat = -1; slat <= 1; slat++)
            Part(PrimitiveType.Cube, "Rear Engine Vent Slat", root,
                new Vector3(0f, -0.08f + slat * 0.045f, -1.165f),
                new Vector3(0.61f, 0.018f, 0.025f), Quaternion.identity, chrome);
        Part(PrimitiveType.Cube, "Rear Color Badge", root,
            new Vector3(0f, 0.02f, -1.165f),
            new Vector3(0.47f, 0.085f, 0.04f), Quaternion.identity, accent);
        Part(PrimitiveType.Cube, "Rear Bumper", root, new Vector3(0f, -0.25f, -1.06f),
            new Vector3(1.33f, 0.09f, 0.12f), Quaternion.identity, chrome);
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
                for (int spoke = 0; spoke < 4; spoke++)
                {
                    float spokeAngle = spoke * 90f;
                    Part(PrimitiveType.Cube, "Wheel Spoke", wheel.transform,
                        new Vector3(Mathf.Sin(spokeAngle * Mathf.Deg2Rad) * 0.42f,
                            -side * 1.07f,
                            Mathf.Cos(spokeAngle * Mathf.Deg2Rad) * 0.42f),
                        new Vector3(0.10f, 0.07f, 0.34f),
                        Quaternion.Euler(0f, spokeAngle, 0f), seat);
                }
                Part(PrimitiveType.Cylinder, "Wheel Hub", wheel.transform,
                    new Vector3(0f, -side * 1.08f, 0f),
                    new Vector3(0.12f, 0.06f, 0.12f),
                    Quaternion.identity, chrome);
            }
        }

        // Large body features keep each kart distinct in the chase camera.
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
                    new Vector3(0f, 0.14f, -0.87f),
                    new Vector3(0.72f, 0.19f, 0.12f), Quaternion.identity, dustyPink);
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
                    new Vector3(0f, 0.08f, 0.81f),
                    new Vector3(1.20f, 0.49f, 0.71f), Quaternion.identity, grayGreen);
                Part(PrimitiveType.Cube, "Van Windshield", root,
                    new Vector3(0f, 0.28f, 1.19f),
                    new Vector3(0.82f, 0.20f, 0.05f), Quaternion.identity, darkBlue);
                Part(PrimitiveType.Cube, "Van Grille", root,
                    new Vector3(0f, -0.10f, 1.21f),
                    new Vector3(0.56f, 0.16f, 0.06f), Quaternion.identity, chrome);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Sphere, "Van Round Lamp", root,
                        new Vector3(side * 0.48f, 0f, 1.22f),
                        new Vector3(0.20f, 0.19f, 0.08f), Quaternion.identity, white);
                break;
            case 6:
                Part(PrimitiveType.Cube, "Arnold Wooden Radiator", root,
                    new Vector3(0f, 0.08f, 1.13f),
                    new Vector3(0.82f, 0.58f, 0.16f), Quaternion.identity, sand);
                for (int i = -2; i <= 2; i++)
                    Part(PrimitiveType.Cube, "Wooden Grille Slat", root,
                        new Vector3(i * 0.13f, 0.08f, 1.23f),
                        new Vector3(0.05f, 0.45f, 0.04f), Quaternion.identity, wood);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Cube, "Tall Wood Side", root,
                        new Vector3(side * 0.60f, 0.16f, -0.37f),
                        new Vector3(0.15f, 0.58f, 1.18f), Quaternion.identity, sand);
                break;
            case 7:
                Part(PrimitiveType.Cube, "Helga Gold Hood", root,
                    new Vector3(0f, 0.07f, 0.90f),
                    new Vector3(0.85f, 0.32f, 0.65f), Quaternion.identity, sand);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Cube, "Helga Tall Pink Side", root,
                        new Vector3(side * 0.62f, 0.08f, -0.13f),
                        new Vector3(0.15f, 0.43f, 1.58f), Quaternion.identity, dustyPink);
                Part(PrimitiveType.Cube, "Helga Rear Arch", root,
                    new Vector3(0f, 0.12f, -0.79f),
                    new Vector3(0.75f, 0.18f, 0.16f), Quaternion.identity, dustyPink);
                break;
            case 8:
                Part(PrimitiveType.Cube, "Eliza Square Safari Front", root,
                    new Vector3(0f, 0.04f, 0.92f),
                    new Vector3(1.14f, 0.41f, 0.54f), Quaternion.identity, yellow);
                Part(PrimitiveType.Cube, "Eliza Black Grille", root,
                    new Vector3(0f, -0.07f, 1.22f),
                    new Vector3(0.70f, 0.23f, 0.06f), Quaternion.identity, rubber);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Cube, "Eliza Red Safari Stripe", root,
                        new Vector3(side * 0.58f, 0.06f, -0.08f),
                        new Vector3(0.045f, 0.20f, 1.58f), Quaternion.identity, red);
                break;
            case 9:
                Part(PrimitiveType.Cube, "Beaver Log Deck", root,
                    new Vector3(0f, 0.09f, -0.02f),
                    new Vector3(1.31f, 0.33f, 2.08f), Quaternion.identity, wood);
                Part(PrimitiveType.Cylinder, "Log End", root,
                    new Vector3(0f, 0.09f, 1.18f),
                    new Vector3(0.50f, 0.13f, 0.50f),
                    Quaternion.Euler(90f, 0f, 0f), sand);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Cube, "Beaver Log Rail", root,
                        new Vector3(side * 0.60f, 0.28f, -0.12f),
                        new Vector3(0.16f, 0.27f, 1.58f), Quaternion.identity, sand);
                break;
            case 10:
                Part(PrimitiveType.Sphere, "Ickis Green Bug Nose", root,
                    new Vector3(0f, 0.04f, 1.08f),
                    new Vector3(1.21f, 0.56f, 0.69f), Quaternion.identity, forest);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Sphere, "Bug Front Eye", root,
                        new Vector3(side * 0.31f, 0.21f, 1.34f),
                        new Vector3(0.28f, 0.24f, 0.14f), Quaternion.identity, yellow);
                Part(PrimitiveType.Cube, "Bug Rear Shell", root,
                    new Vector3(0f, 0.17f, -0.81f),
                    new Vector3(1.03f, 0.48f, 0.43f), Quaternion.identity, forest);
                break;
            case 11:
                Part(PrimitiveType.Cube, "Stimpy Broad Blue Nose", root,
                    new Vector3(0f, 0.03f, 1.02f),
                    new Vector3(1.15f, 0.36f, 0.62f), Quaternion.identity, darkBlue);
                for (int side = -1; side <= 1; side += 2)
                    Part(PrimitiveType.Sphere, "Stimpy Yellow Headlamp", root,
                        new Vector3(side * 0.42f, 0.12f, 1.32f),
                        new Vector3(0.27f, 0.26f, 0.09f), Quaternion.identity, yellow);
                Part(PrimitiveType.Cube, "Stimpy Yellow Seat Back", root,
                    new Vector3(0f, 0.12f, -0.74f),
                    new Vector3(0.84f, 0.28f, 0.11f), Quaternion.identity, yellow);
                // At 15:00 in the Bikini Bottom longplay, a bright yellow
                // open seat rail frames the red driver over a low blue deck.
                for (int side = -1; side <= 1; side += 2)
                {
                    Part(PrimitiveType.Capsule, "Stimpy Yellow Rear Upright", root,
                        new Vector3(side * 0.46f, 0.36f, -0.82f),
                        new Vector3(0.11f, 0.51f, 0.11f), Quaternion.identity, yellow);
                    Part(PrimitiveType.Capsule, "Stimpy Rear Silver Fin", root,
                        new Vector3(side * 0.42f, -0.02f, -1.01f),
                        new Vector3(0.21f, 0.46f, 0.18f),
                        Quaternion.Euler(22f, 0f, side * 8f), chrome);
                    Part(PrimitiveType.Sphere, "Stimpy Blue Rear Corner", root,
                        new Vector3(side * 0.47f, -0.13f, -0.92f),
                        new Vector3(0.36f, 0.25f, 0.24f), Quaternion.identity, darkBlue);
                }
                Part(PrimitiveType.Cube, "Stimpy Yellow Rear Rail", root,
                    new Vector3(0f, 0.59f, -0.82f),
                    new Vector3(1.03f, 0.11f, 0.12f), Quaternion.identity, yellow);
                break;
            case 12:
                Part(PrimitiveType.Sphere, "Mystery Sleek Nose", root,
                    new Vector3(0f, -0.08f, 1.10f),
                    new Vector3(1.05f, 0.25f, 0.73f), Quaternion.identity, black);
                Part(PrimitiveType.Cube, "Mystery Low Windscreen", root,
                    new Vector3(0f, 0.22f, 0.30f),
                    new Vector3(0.73f, 0.32f, 0.10f),
                    Quaternion.Euler(-18f, 0f, 0f), darkBlue);
                Part(PrimitiveType.Cube, "Mystery Rear Spoiler", root,
                    new Vector3(0f, 0.27f, -0.89f),
                    new Vector3(1.21f, 0.10f, 0.20f), Quaternion.identity, black);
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
        // One rounded, tapered star mesh carries the head, arms, belly and
        // lower points. Separate cones used to read as a ball with spikes.
        Material coral = Mat("Patrick Coral Pink", new Color(1f, 0.56f, 0.53f));
        Material lime = Mat("Patrick Lime Shorts", new Color(0.68f, 0.90f, 0.32f));
        Material seam = Mat("Patrick Shorts Waist Seam", new Color(0.39f, 0.65f, 0.18f));
        MeshPart("Patrick Continuous Star Body", root, Vector3.zero,
            Vector3.one, Quaternion.identity, coral, PatrickStarMesh());
        // The previous low, narrow shorts vanished behind the seat in the
        // chase view. Bring the waistband and pattern above the seat back.
        Part(PrimitiveType.Sphere, "Patrick Lime Shorts", root,
            new Vector3(0f, 0.35f, -0.34f), new Vector3(0.92f, 0.44f, 0.72f),
            Quaternion.identity, lime);
        Part(PrimitiveType.Sphere, "Patrick Shorts Waistline", root,
            new Vector3(0f, 0.54f, -0.34f), new Vector3(0.91f, 0.055f, 0.72f),
            Quaternion.identity, seam);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, "Purple Shorts Flower Front", root,
                new Vector3(side * 0.27f, 0.37f, -0.05f),
                new Vector3(0.20f, 0.10f, 0.008f), Quaternion.identity, purple);
            Part(PrimitiveType.Sphere, "Purple Shorts Flower Rear", root,
                new Vector3(side * 0.25f, 0.37f, -0.64f),
                new Vector3(0.20f, 0.10f, 0.008f), Quaternion.identity, purple);
            Part(PrimitiveType.Sphere, "Purple Shorts Petal Rear", root,
                new Vector3(side * 0.17f, 0.45f, -0.67f),
                new Vector3(0.11f, 0.08f, 0.008f), Quaternion.identity, purple);
            Part(PrimitiveType.Cube, "Patrick Eyebrow", root,
                new Vector3(side * 0.15f, 1.12f, 0.015f),
                new Vector3(0.18f, 0.045f, 0.035f),
                Quaternion.Euler(0f, 0f, side * -22f), black);
            Part(PrimitiveType.Sphere, "Patrick Eye", root,
                new Vector3(side * 0.115f, 0.91f, -0.015f),
                new Vector3(0.18f, 0.21f, 0.06f), Quaternion.identity, white);
            Part(PrimitiveType.Sphere, "Patrick Pupil", root,
                new Vector3(side * 0.115f, 0.91f, 0.035f),
                new Vector3(0.075f, 0.10f, 0.035f), Quaternion.identity, black);
        }
        Part(PrimitiveType.Sphere, "Patrick Open Smile", root,
            new Vector3(0f, 0.66f, 0.045f), new Vector3(0.39f, 0.24f, 0.045f),
            Quaternion.identity, black);
        Part(PrimitiveType.Sphere, "Patrick Smile Tongue", root,
            new Vector3(0f, 0.58f, 0.088f), new Vector3(0.22f, 0.09f, 0.02f),
            Quaternion.identity, pink);
    }

    private static Mesh PatrickStarMesh()
    {
        if (patrickStarMesh != null) return patrickStarMesh;
        const string path = GeneratedFolder + "/PatrickContinuousStar_v1.asset";
        patrickStarMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (patrickStarMesh != null) return patrickStarMesh;

        // Front silhouette follows the supplied Patrick reference: high head
        // point, two broad raised arms, rounded belly, and two lower points.
        // Four contour rings make the center full and the tips thinner.
        Vector2[] left =
        {
            new Vector2(0f, 1.52f), new Vector2(-0.09f, 1.48f),
            new Vector2(-0.17f, 1.34f), new Vector2(-0.32f, 1.02f),
            new Vector2(-0.43f, 0.79f), new Vector2(-0.54f, 0.74f),
            new Vector2(-0.79f, 0.86f), new Vector2(-1.02f, 0.94f),
            new Vector2(-1.08f, 0.89f), new Vector2(-1.05f, 0.78f),
            new Vector2(-0.84f, 0.59f), new Vector2(-0.62f, 0.44f),
            new Vector2(-0.51f, 0.24f), new Vector2(-0.45f, 0.02f),
            new Vector2(-0.36f, -0.04f), new Vector2(-0.27f, -0.02f),
            new Vector2(-0.12f, 0.14f), new Vector2(0f, 0.19f)
        };
        int count = left.Length * 2 - 2;
        Vector2[] outline = new Vector2[count];
        for (int i = 0; i < left.Length; i++) outline[i] = left[i];
        for (int i = left.Length - 2; i > 0; i--)
            outline[count - i] = new Vector2(-left[i].x, left[i].y);

        Vector3[] vertices = new Vector3[count * 4 + 2];
        List<int> triangles = new List<int>(count * 24);
        const float centerY = 0.69f;
        const float centerZ = -0.34f;
        for (int ring = 0; ring < 4; ring++)
        {
            bool inner = ring == 0 || ring == 3;
            float span = inner ? 0.62f : 1f;
            float side = ring < 2 ? 1f : -1f;
            for (int i = 0; i < count; i++)
            {
                Vector2 p = outline[i];
                float tip = Mathf.Max(Mathf.Abs(p.x) / 1.08f,
                    Mathf.Abs(p.y - centerY) / 0.86f);
                float depth = Mathf.Lerp(0.5f, 1f,
                    1f - Mathf.Clamp01(tip));
                vertices[ring * count + i] = new Vector3(p.x * span,
                    Mathf.Lerp(centerY, p.y, span), centerZ + side *
                    (inner ? 0.33f : 0.14f) * depth);
            }
        }
        int frontCenter = count * 4;
        int backCenter = frontCenter + 1;
        vertices[frontCenter] = new Vector3(0f, centerY, centerZ + 0.36f);
        vertices[backCenter] = new Vector3(0f, centerY, centerZ - 0.36f);
        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            triangles.Add(frontCenter); triangles.Add(i); triangles.Add(next);
            triangles.Add(backCenter); triangles.Add(3 * count + next);
            triangles.Add(3 * count + i);
            for (int ring = 0; ring < 3; ring++)
            {
                int a = ring * count + i;
                int b = ring * count + next;
                int c = (ring + 1) * count + i;
                int d = (ring + 1) * count + next;
                triangles.Add(a); triangles.Add(c); triangles.Add(b);
                triangles.Add(b); triangles.Add(c); triangles.Add(d);
            }
        }
        patrickStarMesh = new Mesh { name = "Patrick Continuous Rounded Star" };
        patrickStarMesh.vertices = vertices;
        patrickStarMesh.triangles = triangles.ToArray();
        patrickStarMesh.RecalculateNormals();
        patrickStarMesh.RecalculateBounds();
        AssetDatabase.CreateAsset(patrickStarMesh, path);
        return patrickStarMesh;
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
        Part(PrimitiveType.Sphere, "Broad Yellow Back Hair", root,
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
        // Two soft, overlapping halves make the connected torso read as Cat
        // and Dog in the rear camera instead of one square yellow backpack.
        Part(PrimitiveType.Sphere, "CatDog Joined Orange Half", root,
            new Vector3(-0.20f, 0.30f, -0.35f), new Vector3(0.54f, 0.36f, 0.77f),
            Quaternion.identity, orange);
        Part(PrimitiveType.Sphere, "CatDog Joined Yellow Half", root,
            new Vector3(0.20f, 0.30f, -0.35f), new Vector3(0.54f, 0.36f, 0.77f),
            Quaternion.identity, yellow);
        Part(PrimitiveType.Sphere, "Cat Head", root,
            new Vector3(-0.23f, 0.64f, -0.52f), new Vector3(0.45f, 0.45f, 0.43f),
            Quaternion.identity, orange);
        Part(PrimitiveType.Sphere, "Dog Head", root,
            new Vector3(0.23f, 0.61f, -0.2f), new Vector3(0.48f, 0.44f, 0.49f),
            Quaternion.identity, yellow);
        for (int side = -1; side <= 1; side += 2)
            MeshPart("Cat Ear", root,
                new Vector3(-0.23f + side * 0.16f, 0.92f, -0.51f),
                new Vector3(0.19f, 0.38f, 0.16f),
                Quaternion.Euler(0f, 0f, side * -20f), orange, PointedTipMesh());
        Part(PrimitiveType.Sphere, "Dog Nose", root,
            new Vector3(0.23f, 0.58f, 0.12f), new Vector3(0.22f, 0.18f, 0.15f),
            Quaternion.identity, black);
    }

    private static void BuildArnold(Transform root, Material skin, Material yellow,
        Material blue, Material brown, Material white, Material black)
    {
        Part(PrimitiveType.Cube, "Arnold Blue Shirt", root,
            new Vector3(0f, 0.29f, -0.36f), new Vector3(0.66f, 0.43f, 0.43f),
            Quaternion.identity, blue);
        Part(PrimitiveType.Sphere, "Arnold Long Football Head", root,
            new Vector3(0f, 0.76f, -0.37f), new Vector3(1.16f, 0.52f, 0.43f),
            Quaternion.identity, skin);
        Part(PrimitiveType.Sphere, "Arnold Hair Crown", root,
            new Vector3(0f, 1.02f, -0.41f), new Vector3(1.25f, 0.18f, 0.38f),
            Quaternion.identity, yellow);
        for (int side = -1; side <= 1; side += 2)
        {
            MeshPart("Wide Yellow Hair Wing", root,
                new Vector3(side * 0.62f, 1.04f, -0.42f),
                new Vector3(0.30f, 0.52f, 0.28f),
                Quaternion.Euler(0f, 0f, side * -68f), yellow, PointedTipMesh());
            Part(PrimitiveType.Sphere, "Arnold Ear", root,
                new Vector3(side * 0.61f, 0.72f, -0.38f),
                new Vector3(0.20f, 0.20f, 0.13f), Quaternion.identity, skin);
            Part(PrimitiveType.Cube, "Arnold Shirt Tail", root,
                new Vector3(side * 0.26f, 0.17f, -0.62f),
                new Vector3(0.20f, 0.21f, 0.06f), Quaternion.identity, blue);
        }
        Eyes(root, 0.78f, -0.105f, 0.19f, white, black);
        Part(PrimitiveType.Cube, "Arnold Green Sweater", root,
            new Vector3(0f, 0.36f, -0.13f), new Vector3(0.42f, 0.17f, 0.05f),
            Quaternion.identity, Mat("Racer Arnold Green", new Color(0.20f, 0.44f, 0.25f)));
        Part(PrimitiveType.Sphere, "Arnold Nose", root,
            new Vector3(0f, 0.67f, -0.08f), new Vector3(0.16f, 0.12f, 0.15f),
            Quaternion.identity, skin);
    }

    private static void BuildHelga(Transform root, Material skin, Material yellow,
        Material pink, Material red, Material white, Material black)
    {
        Part(PrimitiveType.Cube, "Helga Pink Dress", root,
            new Vector3(0f, 0.28f, -0.38f), new Vector3(0.70f, 0.47f, 0.46f),
            Quaternion.identity, pink);
        Part(PrimitiveType.Sphere, "Helga Face", root,
            new Vector3(0f, 0.75f, -0.36f), new Vector3(0.67f, 0.54f, 0.52f),
            Quaternion.identity, skin);
        Part(PrimitiveType.Sphere, "Helga Hair Crown", root,
            new Vector3(0f, 1.06f, -0.42f), new Vector3(0.74f, 0.28f, 0.53f),
            Quaternion.identity, yellow);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Capsule, "Helga Long Pigtail", root,
                new Vector3(side * 0.47f, 0.95f, -0.44f),
                new Vector3(0.24f, 0.46f, 0.25f),
                Quaternion.Euler(0f, 0f, side * -53f), yellow);
            Part(PrimitiveType.Sphere, "Helga Red Hair Tie", root,
                new Vector3(side * 0.48f, 1.12f, -0.43f),
                new Vector3(0.17f, 0.11f, 0.17f), Quaternion.identity, red);
            Part(PrimitiveType.Sphere, "Helga Dress Sleeve", root,
                new Vector3(side * 0.39f, 0.41f, -0.34f),
                new Vector3(0.25f, 0.23f, 0.22f), Quaternion.identity, pink);
        }
        Eyes(root, 0.77f, -0.06f, 0.15f, white, black);
        Part(PrimitiveType.Cube, "Helga Joined Eyebrow", root,
            new Vector3(0f, 0.93f, -0.04f), new Vector3(0.41f, 0.07f, 0.055f),
            Quaternion.identity, black);
    }

    private static void BuildEliza(Transform root, Material skin, Material orange,
        Material yellow, Material white, Material black)
    {
        Material red = Mat("Racer Eliza Red", new Color(0.74f, 0.17f, 0.09f));
        Part(PrimitiveType.Cube, "Eliza Safari Top", root,
            new Vector3(0f, 0.27f, -0.37f), new Vector3(0.65f, 0.43f, 0.43f),
            Quaternion.identity, yellow);
        Part(PrimitiveType.Sphere, "Eliza Face", root,
            new Vector3(0f, 0.74f, -0.36f), new Vector3(0.62f, 0.61f, 0.49f),
            Quaternion.identity, skin);
        Part(PrimitiveType.Sphere, "Eliza Red Hair Crown", root,
            new Vector3(0f, 1.02f, -0.42f), new Vector3(0.69f, 0.26f, 0.51f),
            Quaternion.identity, red);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Capsule, "Eliza Upright Red Pigtail", root,
                new Vector3(side * 0.43f, 1.11f, -0.44f),
                new Vector3(0.18f, 0.32f, 0.21f),
                Quaternion.Euler(0f, 0f, side * -27f), red);
            Part(PrimitiveType.Cylinder, "Eliza Round Glass Lens", root,
                new Vector3(side * 0.16f, 0.77f, -0.035f),
                new Vector3(0.20f, 0.025f, 0.20f),
                Quaternion.Euler(90f, 0f, 0f), black);
            Part(PrimitiveType.Sphere, "Eliza Glass Eye", root,
                new Vector3(side * 0.16f, 0.77f, -0.015f),
                new Vector3(0.15f, 0.18f, 0.05f), Quaternion.identity, white);
            Part(PrimitiveType.Sphere, "Eliza Pupil", root,
                new Vector3(side * 0.16f, 0.77f, 0.022f),
                new Vector3(0.06f, 0.08f, 0.025f), Quaternion.identity, black);
        }
        Part(PrimitiveType.Cube, "Eliza Glass Bridge", root,
            new Vector3(0f, 0.80f, 0.006f), new Vector3(0.14f, 0.035f, 0.035f),
            Quaternion.identity, black);
        Part(PrimitiveType.Sphere, "Eliza Long Nose", root,
            new Vector3(0f, 0.62f, 0.02f), new Vector3(0.14f, 0.16f, 0.20f),
            Quaternion.identity, skin);
    }

    private static void BuildBeavers(Transform root, Material brown,
        Material orange, Material skin, Material white, Material black)
    {
        Material darkBrown = Mat("Racer Beaver Dark", new Color(0.31f, 0.17f, 0.09f));
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 0.28f;
            float y = side < 0 ? 0.75f : 0.68f;
            Material fur = side < 0 ? orange : brown;
            Part(PrimitiveType.Sphere, "Beaver Body", root,
                new Vector3(x, 0.31f, -0.36f),
                new Vector3(0.41f, 0.48f, 0.40f), Quaternion.identity, fur);
            Part(PrimitiveType.Sphere, "Beaver Head", root,
                new Vector3(x, y, -0.36f),
                new Vector3(0.46f, 0.52f, 0.43f), Quaternion.identity, fur);
            Part(PrimitiveType.Capsule, "Beaver Ear", root,
                new Vector3(x + side * 0.15f, y + 0.27f, -0.41f),
                new Vector3(0.13f, 0.20f, 0.12f),
                Quaternion.Euler(0f, 0f, side * -28f), fur);
            Part(PrimitiveType.Sphere, "Beaver Muzzle", root,
                new Vector3(x, y - 0.11f, -0.09f),
                new Vector3(0.32f, 0.21f, 0.20f), Quaternion.identity, skin);
            Part(PrimitiveType.Cube, "Big Beaver Tooth", root,
                new Vector3(x, y - 0.25f, 0.01f),
                new Vector3(0.16f, 0.15f, 0.045f), Quaternion.identity, white);
            Part(PrimitiveType.Sphere, "Beaver Nose", root,
                new Vector3(x, y - 0.06f, 0.08f),
                new Vector3(0.11f, 0.09f, 0.08f), Quaternion.identity, black);
            Part(PrimitiveType.Cube, "Broad Beaver Tail", root,
                new Vector3(x, 0.13f, -0.79f),
                new Vector3(0.36f, 0.12f, 0.52f),
                Quaternion.Euler(16f, 0f, side * -12f), darkBrown);
        }
    }

    private static void BuildIckis(Transform root, Material purple,
        Material yellow, Material white, Material black)
    {
        Material lime = Mat("Racer Ickis Lime", new Color(0.53f, 0.67f, 0.12f));
        Part(PrimitiveType.Sphere, "Ickis Small Purple Torso", root,
            new Vector3(0f, 0.34f, -0.36f),
            new Vector3(0.54f, 0.49f, 0.44f), Quaternion.identity, purple);
        Part(PrimitiveType.Sphere, "Ickis Head", root,
            new Vector3(0f, 0.71f, -0.34f),
            new Vector3(0.57f, 0.46f, 0.43f), Quaternion.identity, purple);
        for (int side = -1; side <= 1; side += 2)
        {
            MeshPart("Ickis Huge Pointed Ear", root,
                new Vector3(side * 0.39f, 1.00f, -0.39f),
                new Vector3(0.26f, 0.83f, 0.20f),
                Quaternion.Euler(0f, 0f, side * -38f), purple, PointedTipMesh());
            Part(PrimitiveType.Sphere, "Ickis Yellow Eye", root,
                new Vector3(side * 0.15f, 0.76f, -0.08f),
                new Vector3(0.25f, 0.22f, 0.12f), Quaternion.identity, yellow);
            Part(PrimitiveType.Sphere, "Ickis Black Pupil", root,
                new Vector3(side * 0.15f, 0.76f, 0.00f),
                new Vector3(0.09f, 0.11f, 0.05f), Quaternion.identity, black);
            Part(PrimitiveType.Capsule, "Ickis Thin Arm", root,
                new Vector3(side * 0.42f, 0.40f, -0.36f),
                new Vector3(0.11f, 0.32f, 0.11f),
                Quaternion.Euler(0f, 0f, side * -48f), purple);
        }
        Part(PrimitiveType.Sphere, "Ickis Green Mouth", root,
            new Vector3(0f, 0.56f, -0.04f),
            new Vector3(0.23f, 0.16f, 0.06f), Quaternion.identity, lime);
    }

    private static void BuildStimpy(Transform root, Material orange,
        Material white, Material blue, Material black)
    {
        Material red = Mat("Racer Stimpy Red", new Color(0.80f, 0.16f, 0.12f));
        Part(PrimitiveType.Sphere, "Stimpy Broad Red Body", root,
            new Vector3(0f, 0.32f, -0.39f),
            new Vector3(0.80f, 0.60f, 0.58f), Quaternion.identity, red);
        Part(PrimitiveType.Capsule, "Stimpy Continuous Red Back", root,
            new Vector3(0f, 0.57f, -0.61f),
            new Vector3(0.68f, 0.82f, 0.25f), Quaternion.identity, red);
        Part(PrimitiveType.Sphere, "Stimpy White Belly", root,
            new Vector3(0f, 0.31f, -0.06f),
            new Vector3(0.56f, 0.45f, 0.12f), Quaternion.identity, white);
        Part(PrimitiveType.Sphere, "Stimpy Wide Head", root,
            new Vector3(0f, 0.78f, -0.37f),
            new Vector3(0.87f, 0.73f, 0.62f), Quaternion.identity, red);
        Part(PrimitiveType.Sphere, "Stimpy White Muzzle", root,
            new Vector3(0f, 0.56f, -0.04f),
            new Vector3(0.61f, 0.35f, 0.23f), Quaternion.identity, white);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Capsule, "Stimpy Cat Ear", root,
                new Vector3(side * 0.30f, 1.17f, -0.42f),
                new Vector3(0.18f, 0.23f, 0.18f),
                Quaternion.Euler(0f, 0f, side * -23f), red);
            Part(PrimitiveType.Sphere, "Stimpy Round Shoulder", root,
                new Vector3(side * 0.37f, 0.48f, -0.34f),
                new Vector3(0.24f, 0.30f, 0.24f), Quaternion.identity, red);
            Part(PrimitiveType.Capsule, "Stimpy Arm to Wheel", root,
                new Vector3(side * 0.40f, 0.30f, -0.10f),
                new Vector3(0.15f, 0.40f, 0.16f),
                Quaternion.Euler(52f, 0f, side * -13f), red);
            Part(PrimitiveType.Sphere, "Stimpy Paw on Wheel", root,
                new Vector3(side * 0.28f, 0.25f, 0.10f),
                new Vector3(0.16f, 0.14f, 0.15f), Quaternion.identity, white);
            Part(PrimitiveType.Sphere, "Stimpy Eye", root,
                new Vector3(side * 0.20f, 0.87f, -0.055f),
                new Vector3(0.23f, 0.28f, 0.10f), Quaternion.identity, white);
            Part(PrimitiveType.Sphere, "Stimpy Pupil", root,
                new Vector3(side * 0.20f, 0.87f, 0.013f),
                new Vector3(0.07f, 0.10f, 0.04f), Quaternion.identity, black);
        }
        Part(PrimitiveType.Sphere, "Stimpy Big Blue Nose", root,
            new Vector3(0f, 0.66f, 0.15f),
            new Vector3(0.34f, 0.23f, 0.20f), Quaternion.identity, blue);
        Part(PrimitiveType.Cube, "Stimpy Smile", root,
            new Vector3(0f, 0.44f, 0.13f),
            new Vector3(0.39f, 0.04f, 0.03f), Quaternion.identity, black);
    }

    private static void BuildMysteryRider(Transform root, Material black, Material blue)
    {
        Material visor = Mat("Racer Mystery Visor", new Color(0.18f, 0.25f, 0.32f));
        Part(PrimitiveType.Cube, "Mystery Dark Suit", root,
            new Vector3(0f, 0.27f, -0.37f),
            new Vector3(0.62f, 0.40f, 0.43f), Quaternion.identity, black);
        Part(PrimitiveType.Sphere, "Mystery Helmet", root,
            new Vector3(0f, 0.72f, -0.38f),
            new Vector3(0.61f, 0.62f, 0.54f), Quaternion.identity, black);
        Part(PrimitiveType.Cube, "Mystery Opaque Visor", root,
            new Vector3(0f, 0.77f, -0.09f),
            new Vector3(0.46f, 0.19f, 0.09f), Quaternion.identity, visor);
        Part(PrimitiveType.Cube, "Mystery Blue Seat Stripe", root,
            new Vector3(0f, 0.11f, -0.64f),
            new Vector3(0.40f, 0.07f, 0.07f), Quaternion.identity, blue);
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
        // Shared beveling removes toy-block edges from the kart and clothing
        // masses while preserving SpongeBob's defining square torso.
        GameObject part;
        bool roundedClothing = !buildingKartParts && primitive == PrimitiveType.Cube &&
            !name.Contains("Square Sponge Body") &&
            (name.Contains("Body") || name.Contains("Shirt") ||
             name.Contains("Dress") || name.Contains("Vest") ||
             name.Contains("Top") || name.Contains("Suit"));
        if ((buildingKartParts || roundedClothing) && primitive == PrimitiveType.Cube)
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

    private static Mesh SweptKartMesh()
    {
        if (sweptKartMesh != null) return sweptKartMesh;
        const string path = GeneratedFolder + "/SweptKartShell.asset";
        sweptKartMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (sweptKartMesh != null) return sweptKartMesh;

        // Seven cross sections form an open-buggy silhouette: broad wheelbase,
        // low cockpit, raised bonnet and a tapered nose. Shared by all karts.
        float[] stations = { -1.18f, -0.92f, -0.45f, 0.15f, 0.72f, 1.06f, 1.31f };
        float[] widths = { 0.39f, 0.62f, 0.58f, 0.59f, 0.56f, 0.51f, 0.28f };
        float[] tops = { -0.12f, 0.055f, -0.035f, -0.015f, 0.05f, 0.02f, -0.12f };
        float[] bottoms = { -0.29f, -0.34f, -0.34f, -0.33f, -0.31f, -0.28f, -0.20f };
        int sectionCount = stations.Length;
        Vector3[] vertices = new Vector3[sectionCount * 8 + 2];
        Vector2[] uv = new Vector2[vertices.Length];
        List<int> triangles = new List<int>((sectionCount - 1) * 8 * 6 + 48);
        for (int section = 0; section < sectionCount; section++)
        {
            float w = widths[section];
            float top = tops[section];
            float bottom = bottoms[section];
            float curve = Mathf.Min(0.07f, (top - bottom) * 0.22f);
            Vector2[] outline =
            {
                new Vector2(-w * 0.78f, top), new Vector2(w * 0.78f, top),
                new Vector2(w, top - curve), new Vector2(w, bottom + curve),
                new Vector2(w * 0.78f, bottom), new Vector2(-w * 0.78f, bottom),
                new Vector2(-w, bottom + curve), new Vector2(-w, top - curve)
            };
            for (int corner = 0; corner < 8; corner++)
            {
                int index = section * 8 + corner;
                vertices[index] = new Vector3(outline[corner].x,
                    outline[corner].y, stations[section]);
                uv[index] = new Vector2(corner / 8f,
                    section / (sectionCount - 1f));
            }
            if (section == sectionCount - 1) continue;
            for (int corner = 0; corner < 8; corner++)
            {
                int next = (corner + 1) % 8;
                int a = section * 8 + corner;
                int b = section * 8 + next;
                int c = (section + 1) * 8 + corner;
                int d = (section + 1) * 8 + next;
                triangles.Add(a); triangles.Add(c); triangles.Add(b);
                triangles.Add(b); triangles.Add(c); triangles.Add(d);
            }
        }
        int backCenter = sectionCount * 8;
        int frontCenter = backCenter + 1;
        vertices[backCenter] = new Vector3(0f,
            (tops[0] + bottoms[0]) * 0.5f, stations[0]);
        vertices[frontCenter] = new Vector3(0f,
            (tops[sectionCount - 1] + bottoms[sectionCount - 1]) * 0.5f,
            stations[sectionCount - 1]);
        for (int corner = 0; corner < 8; corner++)
        {
            int next = (corner + 1) % 8;
            triangles.Add(backCenter); triangles.Add(corner); triangles.Add(next);
            triangles.Add(frontCenter);
            triangles.Add((sectionCount - 1) * 8 + next);
            triangles.Add((sectionCount - 1) * 8 + corner);
        }
        sweptKartMesh = new Mesh { name = "Swept Kart Shell" };
        sweptKartMesh.vertices = vertices;
        sweptKartMesh.uv = uv;
        sweptKartMesh.triangles = triangles.ToArray();
        sweptKartMesh.RecalculateNormals();
        sweptKartMesh.RecalculateBounds();
        AssetDatabase.CreateAsset(sweptKartMesh, path);
        return sweptKartMesh;
    }

    private static Mesh PointedTipMesh()
    {
        if (pointedTipMesh != null) return pointedTipMesh;
        const string path = GeneratedFolder + "/PointedRacerTip.asset";
        pointedTipMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (pointedTipMesh != null) return pointedTipMesh;
        const int sides = 10;
        Vector3[] vertices = new Vector3[sides + 2];
        int[] triangles = new int[sides * 6];
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            vertices[i] = new Vector3(Mathf.Cos(angle) * 0.5f,
                -0.5f, Mathf.Sin(angle) * 0.5f);
            int t = i * 6;
            triangles[t] = i;
            triangles[t + 1] = sides;
            triangles[t + 2] = (i + 1) % sides;
            triangles[t + 3] = sides + 1;
            triangles[t + 4] = i;
            triangles[t + 5] = (i + 1) % sides;
        }
        vertices[sides] = new Vector3(0f, 0.5f, 0f);
        vertices[sides + 1] = new Vector3(0f, -0.5f, 0f);
        pointedTipMesh = new Mesh { name = "Pointed Racer Tip" };
        pointedTipMesh.vertices = vertices;
        pointedTipMesh.triangles = triangles;
        pointedTipMesh.RecalculateNormals();
        pointedTipMesh.RecalculateBounds();
        AssetDatabase.CreateAsset(pointedTipMesh, path);
        return pointedTipMesh;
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
