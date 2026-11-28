using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PlayableRaceBootstrap
{
    private const string ScenePath = "Assets/Scenes/PlayableRace.unity";
    private const string GeneratedFolder = "Assets/Game/Generated";
    private const float RoadHalfWidth = 7f;
    private const int RoadSegments = 256;
    private const int WaypointCount = 64;
    private const int GateCount = 12;

    // A provisional, editable route study. The PS1 reference confirms the
    // course name and landmarks, but not a complete overhead layout yet.
    // Replace these points after frame-by-frame capture of the actual course.
    private static readonly Vector3[] CoursePoints =
    {
        new Vector3(0f, 0f, -38f),
        new Vector3(24f, 0f, -40f),
        new Vector3(48f, 0f, -31f),
        new Vector3(62f, 0f, -13f),
        new Vector3(61f, 0f, 10f),
        new Vector3(41f, 0f, 20f),
        new Vector3(24f, 0f, 28f),
        new Vector3(13f, 0f, 34f),
        new Vector3(0f, 0f, 50f),
        new Vector3(-28f, 0f, 48f),
        new Vector3(-43f, 0f, 28f),
        new Vector3(-59f, 0f, 17f),
        new Vector3(-62f, 0f, -8f),
        new Vector3(-42f, 0f, -23f),
        new Vector3(-20f, 0f, -30f)
    };

    [MenuItem("Nicktoons Prototype/Create Playable Race")]
    public static void CreatePlayableRace()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory(GeneratedFolder);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material road = MaterialAsset("Beach Road", new Color(0.58f, 0.43f, 0.27f));
        Material tunnelRoad = MaterialAsset("Tunnel Road", new Color(0.12f, 0.23f, 0.2f));
        Material grassRoad = MaterialAsset("Toy Park Road", new Color(0.25f, 0.47f, 0.25f));
        Material grass = MaterialAsset("Sand", new Color(0.91f, 0.75f, 0.48f));
        Material barrier = MaterialAsset("Barrier Yellow", new Color(0.98f, 0.77f, 0.18f));
        Material barrierBlue = MaterialAsset("Barrier Blue", new Color(0.12f, 0.55f, 0.82f));
        Material stripe = MaterialAsset("Track Stripe", new Color(0.96f, 0.95f, 0.82f));
        Material rubber = MaterialAsset("Kart Rubber", new Color(0.09f, 0.1f, 0.13f));
        Material seat = MaterialAsset("Kart Seat", new Color(0.2f, 0.23f, 0.29f));
        Material landmarkGreen = MaterialAsset("Landmark Green", new Color(0.17f, 0.68f, 0.28f));
        Material landmarkDark = MaterialAsset("Landmark Dark", new Color(0.12f, 0.36f, 0.24f));
        Material landmarkPink = MaterialAsset("Landmark Pink", new Color(0.98f, 0.37f, 0.66f));
        Material blue = MaterialAsset("Blue Token", new Color(0.15f, 0.72f, 1f));
        Material red = MaterialAsset("Red Token", new Color(1f, 0.21f, 0.22f));
        Material item = MaterialAsset("Item Box", new Color(0.94f, 0.38f, 0.82f));
        Material shieldItem = MaterialAsset("Shield Box", new Color(0.31f, 0.87f, 0.91f));
        Material coral = MaterialAsset("Track Coral", new Color(0.93f, 0.31f, 0.27f));
        Material cream = MaterialAsset("Track Cream", new Color(1f, 0.9f, 0.61f));
        Material teal = MaterialAsset("Track Teal", new Color(0.13f, 0.69f, 0.64f));
        Material bark = MaterialAsset("Scenery Bark", new Color(0.43f, 0.28f, 0.18f));

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(55f, -25f, 0f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(30f, 1f, 26f);
        ground.GetComponent<MeshRenderer>().sharedMaterial = grass;

        BuildRoad(road, tunnelRoad, grassRoad, barrier, barrierBlue);
        BuildRoadMarkings(stripe);
        BuildProvisionalLandmarks(landmarkGreen, landmarkDark, landmarkPink, stripe);
        BuildTrackDressing(coral, cream, teal, landmarkGreen, bark);
        BuildReferenceSections();
        BuildBoostPads(teal, coral);

        GameObject routeRoot = new GameObject("Race Route");
        Transform[] waypoints = new Transform[WaypointCount];
        for (int i = 0; i < WaypointCount; i++)
        {
            float angle = Angle(i, WaypointCount);
            GameObject marker = new GameObject("Waypoint " + i.ToString("00"));
            marker.transform.SetParent(routeRoot.transform);
            marker.transform.position = Center(angle) + Vector3.up * 0.15f;
            marker.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            waypoints[i] = marker.transform;
        }

        GameObject raceObject = new GameObject("Race Director");
        RaceDirector director = raceObject.AddComponent<RaceDirector>();
        director.TotalLaps = 3;
        director.CheckpointsPerLap = GateCount;
        director.TrackId = "reptar_hd_study_v2";

        GameObject gateRoot = new GameObject("Checkpoint Gates");
        Transform[] gates = new Transform[GateCount];
        for (int i = 0; i < GateCount; i++)
        {
            float angle = Angle(i, GateCount);
            GameObject gate = new GameObject(i == 0 ? "Start and Finish" : "Checkpoint " + i);
            gate.transform.SetParent(gateRoot.transform);
            gate.transform.position = Center(angle) + Vector3.up * 1.5f;
            gate.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            BoxCollider trigger = gate.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(RoadHalfWidth * 2.2f, 3f, 2f);
            gate.AddComponent<CheckpointGate>().Index = i;
            gates[i] = gate.transform;
        }
        director.Checkpoints = gates;

        Color[] kartColors =
        {
            new Color(0.95f, 0.27f, 0.19f), new Color(0.2f, 0.55f, 1f),
            new Color(0.98f, 0.8f, 0.18f), new Color(0.58f, 0.34f, 0.89f),
            new Color(0.15f, 0.78f, 0.48f), new Color(0.98f, 0.49f, 0.14f)
        };
        RacerProgress[] racers = new RacerProgress[kartColors.Length];
        KartMotor playerKart = null;
        BoostReserve playerBoost = null;
        RacerProgress playerProgress = null;
        GameObject kartRoot = new GameObject("Karts");
        for (int i = 0; i < kartColors.Length; i++)
        {
            GameObject kart = GameObject.CreatePrimitive(PrimitiveType.Cube);
            kart.name = i == 0 ? "Player Kart" : "AI Kart " + i;
            kart.transform.SetParent(kartRoot.transform);
            kart.transform.localScale = Vector3.one;
            kart.GetComponent<BoxCollider>().size = new Vector3(1.4f, 0.8f, 2.2f);
            int row = i / 2;
            float lane = i % 2 == 0 ? -2.1f : 2.1f;
            float startAngle = Angle(0, GateCount);
            Vector3 startForward = Tangent(startAngle);
            kart.transform.position = Center(startAngle) - startForward * (9f + row * 3.5f) +
                Normal(startAngle) * lane + Vector3.up * 0.43f;
            kart.transform.rotation = Quaternion.LookRotation(startForward);
            Material kartPaint = MaterialAsset("Kart " + i, kartColors[i]);
            kart.GetComponent<MeshRenderer>().enabled = false;
            RacerVisualFactory.Build(kart.transform, i, kartPaint, rubber, seat);

            Rigidbody body = kart.AddComponent<Rigidbody>();
            body.mass = 320f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints = RigidbodyConstraints.FreezePositionY |
                RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            KartMotor motor = kart.AddComponent<KartMotor>();
            BoostReserve boost = kart.AddComponent<BoostReserve>();
            ItemHolder heldItem = kart.AddComponent<ItemHolder>();
            RacerProgress progress = kart.AddComponent<RacerProgress>();
            progress.Director = director;
            progress.RacerIndex = i;
            progress.IsPlayer = i == 0;
            racers[i] = progress;

            if (i == 0)
            {
                MobileKartInput input = kart.AddComponent<MobileKartInput>();
                input.Motor = motor;
                input.BoostReserve = boost;
                input.ItemHolder = heldItem;
                input.RaceDirector = director;
                playerKart = motor;
                playerBoost = boost;
                playerProgress = progress;
            }
            else
            {
                AIDriver ai = kart.AddComponent<AIDriver>();
                ai.Motor = motor;
                ai.Director = director;
                ai.Boost = boost;
                ai.Waypoints = waypoints;
                ai.PreferredSpeed = 15f + (i % 3) * 0.6f;
            }
        }
        director.Racers = racers;
        RacerSelection selection = new GameObject("Racer Selection")
            .AddComponent<RacerSelection>();
        selection.Director = director;

        GameObject pickups = new GameObject("Pickups");
        for (int i = 0; i < 24; i++)
        {
            float angle = Angle(i, 24) + 0.025f;
            bool isRed = i == 7 || i == 18;
            float lane = isRed ? 3.5f : (i % 2 == 0 ? -1.8f : 1.8f);
            Vector3 point = Center(angle) + Normal(angle) * lane;
            GameObject token = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            token.name = isRed ? "Red Boost Token" : "Blue Boost Token";
            token.transform.SetParent(pickups.transform);
            token.transform.position = point + Vector3.up * 0.8f;
            token.transform.localScale = Vector3.one * (isRed ? 0.85f : 0.65f);
            token.GetComponent<MeshRenderer>().sharedMaterial = isRed ? red : blue;
            token.GetComponent<Collider>().isTrigger = true;
            BoostToken pickup = token.AddComponent<BoostToken>();
            pickup.Amount = isRed ? 5f : 1f;
        }
        for (int i = 0; i < 4; i++)
        {
            float angle = Angle(i * 6 + 2, 24);
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = i % 2 == 1 ? "Shield Item Box" : "Coconut Item Box";
            box.transform.SetParent(pickups.transform);
            box.transform.position = Center(angle) + Normal(angle) * (i % 2 == 0 ? -2f : 2f) + Vector3.up;
            box.transform.localScale = Vector3.one * 1.2f;
            bool grantsShield = i % 2 == 1;
            box.GetComponent<MeshRenderer>().sharedMaterial = grantsShield ? shieldItem : item;
            box.GetComponent<Collider>().isTrigger = true;
            box.AddComponent<ItemBox>().Grant = grantsShield
                ? HeldItemKind.Shield : HeldItemKind.Coconut;
        }

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.45f, 0.69f, 0.91f);
        camera.fieldOfView = 62f;
        cameraObject.AddComponent<AudioListener>();
        FollowKartCamera follow = cameraObject.AddComponent<FollowKartCamera>();
        follow.Target = playerKart.transform;

        GameObject hudObject = new GameObject("Race HUD");
        RaceHud hud = hudObject.AddComponent<RaceHud>();
        hud.Director = director;
        hud.Player = playerProgress;
        hud.Motor = playerKart;
        hud.Input = playerKart.GetComponent<MobileKartInput>();
        hud.Boost = playerBoost;
        hud.Item = playerKart.GetComponent<ItemHolder>();

        GameObject pauseObject = new GameObject("Pause Menu");
        pauseObject.AddComponent<RacePauseMenu>().Director = director;

        GameObject modeMenuObject = new GameObject("Mode Menu");
        RaceModeMenu modeMenu = modeMenuObject.AddComponent<RaceModeMenu>();
        modeMenu.Director = director;
        modeMenu.Selector = selection;

        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new IOException("Could not save playable race scene.");
        AssetDatabase.ImportAsset(ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Playable race scene created: " + ScenePath);
    }

    [MenuItem("Nicktoons Prototype/Create and Export Playable iOS")]
    public static void CreateAndExportPlayableIos()
    {
        CreatePlayableRace();
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.alishanpremani.kartprototype2026");
        PlayerSettings.iOS.targetOSVersionString = "16.0";
        PlayerSettings.iOS.appleEnableAutomaticSigning = true;
        PlayerSettings.iOS.appleDeveloperTeamID = "MG7Q4BWKS5";
        Directory.CreateDirectory("Builds");
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Builds/PlayableIOS",
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("Playable iOS export failed. Check the Unity Console.");
        string projectFile = "Builds/PlayableIOS/Unity-iPhone.xcodeproj/project.pbxproj";
        string project = File.ReadAllText(projectFile)
            .Replace("ENABLE_USER_SCRIPT_SANDBOXING = YES;", "ENABLE_USER_SCRIPT_SANDBOXING = NO;")
            .Replace("ENABLE_MODULE_VERIFIER = YES;", "ENABLE_MODULE_VERIFIER = NO;");
        File.WriteAllText(projectFile, project);
        Debug.Log("Playable iOS project exported to Builds/PlayableIOS.");
    }

    private static void BuildRoad(Material beachRoad, Material tunnelRoad,
        Material grassRoad, Material barrier, Material barrierBlue)
    {
        GameObject track = new GameObject("Raceway Road");
        Mesh mesh = new Mesh { name = "Raceway Road Mesh" };
        Vector3[] vertices = new Vector3[(RoadSegments + 1) * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        List<int>[] triangles = { new List<int>(), new List<int>(), new List<int>() };
        for (int i = 0; i <= RoadSegments; i++)
        {
            float angle = Angle(i, RoadSegments);
            Vector3 center = Center(angle);
            Vector3 normal = Normal(angle);
            vertices[i * 2] = center - normal * RoadHalfWidth + Vector3.up * 0.03f;
            vertices[i * 2 + 1] = center + normal * RoadHalfWidth + Vector3.up * 0.03f;
            uv[i * 2] = new Vector2(0f, i);
            uv[i * 2 + 1] = new Vector2(1f, i);
            if (i == RoadSegments) continue;
            int v = i * 2;
            float route = i / (float)RoadSegments;
            int surface = route >= 0.35f && route < 0.52f ? 1 :
                route >= 0.52f && route < 0.88f ? 2 : 0;
            triangles[surface].Add(v);
            triangles[surface].Add(v + 2);
            triangles[surface].Add(v + 1);
            triangles[surface].Add(v + 1);
            triangles[surface].Add(v + 2);
            triangles[surface].Add(v + 3);
        }
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.subMeshCount = triangles.Length;
        for (int i = 0; i < triangles.Length; i++)
            mesh.SetTriangles(triangles[i], i);
        mesh.RecalculateNormals();
        string meshPath = GeneratedFolder + "/RacewayRoad.asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (existing != null)
        {
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            mesh = existing;
        }
        else AssetDatabase.CreateAsset(mesh, meshPath);
        track.AddComponent<MeshFilter>().sharedMesh = mesh;
        track.AddComponent<MeshRenderer>().sharedMaterials =
            new[] { beachRoad, tunnelRoad, grassRoad };
        track.AddComponent<MeshCollider>().sharedMesh = mesh;

        GameObject walls = new GameObject("Road Barriers");
        for (int i = 0; i < 96; i++)
        {
            float angle = Angle(i, 96);
            float nextAngle = Angle(i + 1, 96);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 first = Center(angle) +
                    Normal(angle) * side * (RoadHalfWidth + 0.35f);
                Vector3 second = Center(nextAngle) +
                    Normal(nextAngle) * side * (RoadHalfWidth + 0.35f);
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = side < 0 ? "Inner Barrier" : "Outer Barrier";
                wall.transform.SetParent(walls.transform);
                wall.transform.position = (first + second) * 0.5f + Vector3.up * 0.65f;
                wall.transform.rotation = Quaternion.LookRotation(second - first);
                wall.transform.localScale = new Vector3(0.6f, 1.3f,
                    Vector3.Distance(first, second) + 0.25f);
                wall.GetComponent<MeshRenderer>().sharedMaterial = (i / 4) % 2 == 0
                    ? barrier : barrierBlue;
            }
        }
    }

    private static void BuildRoadMarkings(Material stripe)
    {
        GameObject markings = new GameObject("Road Markings");
        for (int i = 0; i < 96; i++)
        {
            float angle = Angle(i, 96);
            GameObject dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dash.name = "Center Dash";
            dash.transform.SetParent(markings.transform);
            dash.transform.position = Center(angle) + Vector3.up * 0.07f;
            dash.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            dash.transform.localScale = new Vector3(0.16f, 0.025f, 2.2f);
            dash.GetComponent<MeshRenderer>().sharedMaterial = stripe;
            UnityEngine.Object.DestroyImmediate(dash.GetComponent<Collider>());
        }
        GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = "Start Finish Line";
        line.transform.SetParent(markings.transform);
        line.transform.position = Center(Angle(0, GateCount)) + Vector3.up * 0.08f;
        line.transform.rotation = Quaternion.LookRotation(Tangent(Angle(0, GateCount)));
        line.transform.localScale = new Vector3(RoadHalfWidth * 2f, 0.03f, 0.45f);
        line.GetComponent<MeshRenderer>().sharedMaterial = stripe;
        UnityEngine.Object.DestroyImmediate(line.GetComponent<Collider>());
    }

    private static void BuildKartVisual(Transform root, Material paint, Material rubber, Material seat)
    {
        AddVisual(PrimitiveType.Cube, "Kart Body", root,
            new Vector3(0f, -0.15f, 0f), new Vector3(1.25f, 0.4f, 2f),
            Quaternion.identity, paint);
        AddVisual(PrimitiveType.Cube, "Seat", root,
            new Vector3(0f, 0.13f, -0.28f), new Vector3(0.72f, 0.35f, 0.65f),
            Quaternion.identity, seat);
        AddVisual(PrimitiveType.Sphere, "Driver Head", root,
            new Vector3(0f, 0.52f, -0.28f), new Vector3(0.48f, 0.48f, 0.48f),
            Quaternion.identity, paint);
        AddVisual(PrimitiveType.Cube, "Front Bumper", root,
            new Vector3(0f, -0.18f, 1.04f), new Vector3(1.38f, 0.18f, 0.22f),
            Quaternion.identity, seat);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int axle = -1; axle <= 1; axle += 2)
            {
                AddVisual(PrimitiveType.Cylinder, "Wheel", root,
                    new Vector3(side * 0.72f, -0.23f, axle * 0.68f),
                    new Vector3(0.48f, 0.2f, 0.48f),
                    Quaternion.Euler(0f, 0f, 90f), rubber);
            }
        }
    }

    private static void BuildProvisionalLandmarks(Material green, Material dark,
        Material pink, Material pale)
    {
        GameObject figure = new GameObject("Provisional Giant Robot Landmark");
        float figureAngle = Angle(42, 64);
        figure.transform.position = Center(figureAngle) - Normal(figureAngle) *
            (RoadHalfWidth + 17f);
        figure.transform.rotation = Quaternion.Euler(0f, 25f, 0f);
        AddVisual(PrimitiveType.Cube, "Body", figure.transform,
            new Vector3(0f, 6f, 0f), new Vector3(5f, 8f, 4f), Quaternion.identity, green);
        AddVisual(PrimitiveType.Cube, "Head", figure.transform,
            new Vector3(0f, 12f, 1.6f), new Vector3(4f, 3.5f, 4.5f), Quaternion.identity, green);
        AddVisual(PrimitiveType.Cube, "Snout", figure.transform,
            new Vector3(0f, 11.2f, 4.5f), new Vector3(3.5f, 1.5f, 4f), Quaternion.identity, green);
        AddVisual(PrimitiveType.Cube, "Tail", figure.transform,
            new Vector3(0f, 4f, -5.5f), new Vector3(2.2f, 2f, 8f),
            Quaternion.Euler(-12f, 0f, 0f), dark);
        AddVisual(PrimitiveType.Cube, "Belly Plate", figure.transform,
            new Vector3(0f, 5.8f, 2.06f), new Vector3(3.7f, 6.4f, 0.16f),
            Quaternion.identity, pale);
        AddVisual(PrimitiveType.Cube, "Lower Jaw", figure.transform,
            new Vector3(0f, 10.1f, 4.6f), new Vector3(3.3f, 0.45f, 3.8f),
            Quaternion.identity, dark);
        for (int spike = 0; spike < 5; spike++)
        {
            AddVisual(PrimitiveType.Cube, "Dorsal Spike", figure.transform,
                new Vector3(0f, 10.7f - spike * 1.25f, -1.9f - spike * 0.88f),
                new Vector3(1.3f, 1.8f, 1.3f),
                Quaternion.Euler(0f, 45f, 0f), pale);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Cube, "Leg", figure.transform,
                new Vector3(side * 1.3f, 2f, 0f), new Vector3(1.5f, 4f, 2f),
                Quaternion.identity, dark);
            AddVisual(PrimitiveType.Cube, "Arm", figure.transform,
                new Vector3(side * 3.5f, 7.3f, 0.6f), new Vector3(2f, 1.5f, 4f),
                Quaternion.Euler(0f, 0f, side * -18f), green);
            AddVisual(PrimitiveType.Sphere, "Eye", figure.transform,
                new Vector3(side * 1f, 12.7f, 4f), Vector3.one * 0.55f,
                Quaternion.identity, pale);
            AddVisual(PrimitiveType.Cube, "Claw", figure.transform,
                new Vector3(side * 1.4f, 0.7f, 1.2f),
                new Vector3(0.55f, 0.35f, 1.2f), Quaternion.identity, pale);
            for (int tooth = 0; tooth < 3; tooth++)
            {
                AddVisual(PrimitiveType.Cube, "Tooth", figure.transform,
                    new Vector3(side * (0.55f + tooth * 0.32f), 10.35f, 6.35f),
                    new Vector3(0.18f, 0.5f, 0.18f), Quaternion.identity, pale);
            }
        }

        GameObject carousel = new GameObject("Provisional Carousel Landmark");
        float carouselAngle = Angle(52, 64);
        carousel.transform.position = Center(carouselAngle) - Normal(carouselAngle) *
            (RoadHalfWidth + 19f);
        AddVisual(PrimitiveType.Cylinder, "Platform", carousel.transform,
            new Vector3(0f, 0.35f, 0f), new Vector3(9f, 0.35f, 9f),
            Quaternion.identity, pink);
        AddVisual(PrimitiveType.Cylinder, "Center Pole", carousel.transform,
            new Vector3(0f, 3.2f, 0f), new Vector3(0.7f, 3f, 0.7f),
            Quaternion.identity, pale);
        AddVisual(PrimitiveType.Cylinder, "Canopy", carousel.transform,
            new Vector3(0f, 6.3f, 0f), new Vector3(10f, 0.4f, 10f),
            Quaternion.identity, pink);
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 2f / 8f;
            Vector3 point = new Vector3(Mathf.Cos(angle) * 3.2f, 2f,
                Mathf.Sin(angle) * 3.2f);
            AddVisual(PrimitiveType.Cube, "Ride Seat", carousel.transform,
                point, new Vector3(1f, 1.1f, 1.8f),
                Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f), i % 2 == 0 ? green : pale);
        }
    }

    private static void BuildTrackDressing(Material coral, Material cream,
        Material teal, Material foliage, Material bark)
    {
        GameObject scenery = new GameObject("Provisional Track Dressing");

        // A readable start arch and checkerboard help locate the lap line from
        // the chase camera. These are generic blockout props, not PS1 replicas.
        float start = Angle(0, GateCount);
        GameObject arch = new GameObject("Start Arch");
        arch.transform.SetParent(scenery.transform);
        arch.transform.position = Center(start);
        arch.transform.rotation = Quaternion.LookRotation(Tangent(start));
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Cube, "Arch Post", arch.transform,
                new Vector3(side * (RoadHalfWidth + 0.7f), 3.5f, 0f),
                new Vector3(0.8f, 7f, 0.9f), Quaternion.identity, coral);
        }
        AddVisual(PrimitiveType.Cube, "Arch Beam", arch.transform,
            new Vector3(0f, 7.1f, 0f),
            new Vector3(RoadHalfWidth * 2f + 2.2f, 1.1f, 1.3f),
            Quaternion.identity, teal);
        for (int i = 0; i < 11; i++)
        {
            AddVisual(PrimitiveType.Cube, "Arch Checker", arch.transform,
                new Vector3((i - 5) * 1.25f, 6.5f, -0.69f),
                new Vector3(1.25f, 0.32f, 0.04f), Quaternion.identity,
                i % 2 == 0 ? cream : coral);
        }
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 14; column++)
            {
                AddVisual(PrimitiveType.Cube, "Finish Checker", arch.transform,
                    new Vector3((column - 6.5f) * 1f, 0.09f,
                        row == 0 ? -0.5f : 0.5f),
                    new Vector3(0.98f, 0.025f, 0.98f), Quaternion.identity,
                    (row + column) % 2 == 0 ? cream : coral);
            }
        }

        // Distant palms and corner flags give the flat route distinct visual
        // sections. Place them beyond the walls; they have no collision.
        for (int i = 0; i < 20; i++)
        {
            float angle = Angle(i, 20) + 0.1f;
            float side = i % 3 == 0 ? -1f : 1f;
            GameObject tree = new GameObject("Provisional Palm " + i.ToString("00"));
            tree.transform.SetParent(scenery.transform);
            tree.transform.position = Center(angle) +
                Normal(angle) * side * (RoadHalfWidth + 7f + i % 3);
            AddVisual(PrimitiveType.Cylinder, "Trunk", tree.transform,
                new Vector3(0f, 2.7f, 0f), new Vector3(0.23f, 2.7f, 0.23f),
                Quaternion.Euler(0f, 0f, i % 2 == 0 ? -8f : 8f), bark);
            for (int frond = 0; frond < 6; frond++)
            {
                float direction = frond * 60f;
                GameObject leaf = new GameObject("Frond " + frond);
                leaf.transform.SetParent(tree.transform);
                leaf.transform.localPosition = new Vector3(0f, 5.2f, 0f);
                leaf.transform.localRotation = Quaternion.Euler(0f, direction, 0f);
                AddVisual(PrimitiveType.Cube, "Leaf", leaf.transform,
                    new Vector3(0f, -0.45f, 1.55f),
                    new Vector3(0.7f, 0.12f, 3.1f),
                    Quaternion.Euler(18f, 0f, 0f), frond % 2 == 0 ? foliage : teal);
            }
        }
        for (int i = 0; i < 8; i++)
        {
            float angle = Angle(i, 8) + 0.18f;
            GameObject flag = new GameObject("Corner Flag " + i.ToString("00"));
            flag.transform.SetParent(scenery.transform);
            flag.transform.position = Center(angle) +
                Normal(angle) * (RoadHalfWidth + 1.7f);
            flag.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cylinder, "Flag Pole", flag.transform,
                new Vector3(0f, 2.1f, 0f), new Vector3(0.07f, 2.1f, 0.07f),
                Quaternion.identity, cream);
            AddVisual(PrimitiveType.Cube, "Flag", flag.transform,
                new Vector3(0.65f, 3.8f, 0f), new Vector3(1.3f, 0.7f, 0.06f),
                Quaternion.identity, i % 2 == 0 ? coral : teal);
        }
    }

    // The local PS1 recording establishes the order and palette of these
    // sections. Sizes and exact positions remain an HD prototype study.
    private static void BuildReferenceSections()
    {
        GameObject root = new GameObject("Reptar Raceway Reference Sections");
        Material sea = MaterialAsset("Coastal Sea", new Color(0.05f, 0.39f, 0.68f));
        Material island = MaterialAsset("Distant Island", new Color(0.21f, 0.55f, 0.32f));
        Material cliff = MaterialAsset("Ochre Cliff", new Color(0.58f, 0.33f, 0.17f));
        Material cliffLight = MaterialAsset("Cliff Highlight", new Color(0.73f, 0.46f, 0.24f));
        Material stone = MaterialAsset("Tower Stone", new Color(0.49f, 0.47f, 0.42f));
        Material stoneDark = MaterialAsset("Tower Shadow", new Color(0.28f, 0.29f, 0.27f));
        Material tunnel = MaterialAsset("Tunnel Green", new Color(0.08f, 0.24f, 0.16f));
        Material tunnelLight = MaterialAsset("Tunnel Moss", new Color(0.18f, 0.43f, 0.24f));
        Material park = MaterialAsset("Park Grass", new Color(0.31f, 0.59f, 0.23f));
        Material ridePink = MaterialAsset("Ride Magenta", new Color(0.77f, 0.17f, 0.45f));
        Material ridePurple = MaterialAsset("Ride Purple", new Color(0.39f, 0.25f, 0.6f));
        Material yellow = MaterialAsset("Chevron Yellow", new Color(1f, 0.86f, 0.18f));
        Material blue = MaterialAsset("Chevron Blue", new Color(0.03f, 0.32f, 0.72f));

        // Open sea begins beyond the southern edge of the broad sand island.
        AddVisual(PrimitiveType.Cube, "Sea Horizon", root.transform,
            new Vector3(0f, -0.12f, -170f), new Vector3(390f, 0.2f, 120f),
            Quaternion.identity, sea);
        for (int i = 0; i < 7; i++)
        {
            AddVisual(PrimitiveType.Sphere, "Distant Island " + i, root.transform,
                new Vector3(-145f + i * 48f, 1.1f, -214f + (i % 2) * 11f),
                new Vector3(27f + i % 3 * 8f, 5f + i % 3 * 2f, 16f),
                Quaternion.identity, island);
        }

        // A cliff and tower occupy the landward edge of the coastal opening.
        for (int i = 1; i <= 19; i++)
        {
            float angle = Angle(i, 64);
            float height = 8f + (i * 7 % 5);
            GameObject segment = new GameObject("Coastal Cliff " + i.ToString("00"));
            segment.transform.SetParent(root.transform);
            segment.transform.position = Center(angle) - Normal(angle) *
                (RoadHalfWidth + 11f);
            segment.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Cliff Face", segment.transform,
                new Vector3(0f, height * 0.5f - 0.15f, 0f),
                new Vector3(12f, height, 9f), Quaternion.identity,
                i % 3 == 0 ? cliffLight : cliff);
            AddVisual(PrimitiveType.Cube, "Grass Lip", segment.transform,
                new Vector3(0f, height + 0.05f, 0f),
                new Vector3(12.2f, 0.45f, 9.2f), Quaternion.identity, park);
        }
        float towerAngle = Angle(14, 64);
        GameObject tower = new GameObject("Coastal Stone Tower");
        tower.transform.SetParent(root.transform);
        tower.transform.position = Center(towerAngle) - Normal(towerAngle) *
            (RoadHalfWidth + 14f);
        AddVisual(PrimitiveType.Cylinder, "Tower Shaft", tower.transform,
            new Vector3(0f, 10f, 0f), new Vector3(7f, 10f, 7f),
            Quaternion.identity, stone);
        AddVisual(PrimitiveType.Cylinder, "Tower Roof", tower.transform,
            new Vector3(0f, 20.2f, 0f), new Vector3(8f, 1f, 8f),
            Quaternion.identity, stoneDark);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI * 2f / 8f;
            AddVisual(PrimitiveType.Cube, "Battlement", tower.transform,
                new Vector3(Mathf.Cos(a) * 3.8f, 21.8f, Mathf.Sin(a) * 3.8f),
                new Vector3(1.3f, 2.1f, 1.3f),
                Quaternion.Euler(0f, i * 45f, 0f), stone);
        }

        // The PS1 lap passes through a low, dark green stone tunnel.
        for (int i = 0; i < 12; i++)
        {
            float angle = Angle(23 + i, 64);
            GameObject bay = new GameObject("Green Tunnel Bay " + i.ToString("00"));
            bay.transform.SetParent(root.transform);
            bay.transform.position = Center(angle);
            bay.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            for (int side = -1; side <= 1; side += 2)
                AddVisual(PrimitiveType.Cube, "Tunnel Wall", bay.transform,
                    new Vector3(side * (RoadHalfWidth + 2.1f), 3.6f, 0f),
                    new Vector3(3.7f, 7.2f, 8.5f), Quaternion.identity,
                    i % 3 == 0 ? tunnelLight : tunnel);
            AddVisual(PrimitiveType.Cube, "Tunnel Roof", bay.transform,
                new Vector3(0f, 7.4f, 0f),
                new Vector3(RoadHalfWidth * 2f + 8f, 2f, 8.5f),
                Quaternion.identity, i % 4 == 0 ? tunnelLight : tunnel);
        }

        // Grassy fairground and tall ride supports occupy the late lap.
        for (int i = 34; i <= 55; i++)
        {
            float angle = Angle(i, 64);
            GameObject grass = new GameObject("Park Verge " + i.ToString("00"));
            grass.transform.SetParent(root.transform);
            grass.transform.position = Center(angle);
            grass.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            for (int side = -1; side <= 1; side += 2)
                AddVisual(PrimitiveType.Cube, "Grass Verge", grass.transform,
                    new Vector3(side * (RoadHalfWidth + 12f), -0.02f, 0f),
                    new Vector3(23f, 0.08f, 9f), Quaternion.identity, park);
        }
        float rideAngle = Angle(49, 64);
        GameObject ride = new GameObject("Tall Fairground Ride");
        ride.transform.SetParent(root.transform);
        ride.transform.position = Center(rideAngle) + Normal(rideAngle) *
            (RoadHalfWidth + 17f);
        ride.transform.rotation = Quaternion.LookRotation(Tangent(rideAngle));
        for (int side = -1; side <= 1; side += 2)
            AddVisual(PrimitiveType.Cube, "Ride Support", ride.transform,
                new Vector3(side * 5f, 10f, 0f),
                new Vector3(1.8f, 21f, 2f),
                Quaternion.Euler(0f, 0f, side * 14f), ridePink);
        AddVisual(PrimitiveType.Cylinder, "Ride Hub", ride.transform,
            new Vector3(0f, 19.8f, 0f), new Vector3(5f, 1.6f, 5f),
            Quaternion.Euler(90f, 0f, 0f), ridePurple);
        AddVisual(PrimitiveType.Cube, "Ride Crossbeam", ride.transform,
            new Vector3(0f, 17.8f, 0f), new Vector3(13f, 0.9f, 1f),
            Quaternion.identity, yellow);

        // The recording shows repeating blue/yellow chevrons along the coast.
        for (int i = 0; i < 18; i++)
        {
            float angle = Angle(i + 1, 64);
            GameObject sign = new GameObject("Coastal Chevron " + i.ToString("00"));
            sign.transform.SetParent(root.transform);
            sign.transform.position = Center(angle) + Normal(angle) *
                (RoadHalfWidth + 1.3f) + Vector3.up * 1.7f;
            sign.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Blue Panel", sign.transform,
                Vector3.zero, new Vector3(0.12f, 2.2f, 2.8f),
                Quaternion.identity, blue);
            for (int mark = 0; mark < 2; mark++)
                AddVisual(PrimitiveType.Cube, "Yellow Chevron", sign.transform,
                    new Vector3(-0.09f, 0f, (mark - 0.5f) * 1.2f),
                    new Vector3(0.15f, 0.35f, 1.1f),
                    Quaternion.Euler(45f, 0f, 0f), yellow);
        }
    }

    private static void BuildBoostPads(Material light, Material strong)
    {
        GameObject pads = new GameObject("Provisional Track Boost Arrows");
        int[] routeSegments = { 2, 5, 8, 11, 14 };
        for (int i = 0; i < routeSegments.Length; i++)
        {
            float angle = Angle(routeSegments[i], CoursePoints.Length) + 0.018f;
            bool isStrong = i == 2;
            GameObject pad = new GameObject(isStrong ? "Strong Boost Arrow" : "Boost Arrow");
            pad.transform.SetParent(pads.transform);
            pad.transform.position = Center(angle) + Vector3.up * 0.1f;
            pad.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            BoxCollider trigger = pad.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.4f, 0f);
            trigger.size = new Vector3(5.5f, 1.1f, 3f);
            TrackBoostPad boostPad = pad.AddComponent<TrackBoostPad>();
            boostPad.SpeedMultiplier = isStrong ? 1.3f : 1.18f;
            boostPad.DurationSeconds = isStrong ? 1.6f : 1.2f;
            for (int stripe = 0; stripe < 3; stripe++)
            {
                float z = -0.8f + stripe * 0.8f;
                AddVisual(PrimitiveType.Cube, "Left Arrow", pad.transform,
                    new Vector3(-0.7f, -0.02f, z),
                    new Vector3(0.3f, 0.03f, 1.55f),
                    Quaternion.Euler(0f, -45f, 0f), isStrong ? strong : light);
                AddVisual(PrimitiveType.Cube, "Right Arrow", pad.transform,
                    new Vector3(0.7f, -0.02f, z),
                    new Vector3(0.3f, 0.03f, 1.55f),
                    Quaternion.Euler(0f, 45f, 0f), isStrong ? strong : light);
            }
        }
    }

    private static void AddVisual(PrimitiveType primitive, string name, Transform parent,
        Vector3 position, Vector3 scale, Quaternion rotation, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        UnityEngine.Object.DestroyImmediate(part.GetComponent<Collider>());
    }

    private static Material MaterialAsset(string name, Color color)
    {
        string path = GeneratedFolder + "/" + name.Replace(' ', '_') + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Standard");
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static float Angle(int index, int count) => -Mathf.PI / 2f + index * Mathf.PI * 2f / count;
    private static Vector3 Center(float angle)
    {
        float route = Mathf.Repeat((angle + Mathf.PI / 2f) / (Mathf.PI * 2f), 1f);
        float segmentPosition = route * CoursePoints.Length;
        int index = Mathf.FloorToInt(segmentPosition);
        float t = segmentPosition - index;
        int count = CoursePoints.Length;
        Vector3 p0 = CoursePoints[(index - 1 + count) % count];
        Vector3 p1 = CoursePoints[index % count];
        Vector3 p2 = CoursePoints[(index + 1) % count];
        Vector3 p3 = CoursePoints[(index + 2) % count];
        return 1.65f * 0.5f * ((2f * p1) + (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t * t +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t);
    }

    private static Vector3 Tangent(float angle) =>
        (Center(angle + 0.002f) - Center(angle - 0.002f)).normalized;
    private static Vector3 Normal(float angle) => Vector3.Cross(Vector3.up, Tangent(angle)).normalized;
}
