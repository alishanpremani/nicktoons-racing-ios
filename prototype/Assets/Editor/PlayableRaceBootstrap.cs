using System;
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
    private const float RadiusX = 45f;
    private const float RadiusZ = 30f;
    private const float RoadHalfWidth = 6f;
    private const int RoadSegments = 96;
    private const int WaypointCount = 24;
    private const int GateCount = 8;

    [MenuItem("Nicktoons Prototype/Create Playable Race")]
    public static void CreatePlayableRace()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory(GeneratedFolder);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material road = MaterialAsset("Road", new Color(0.18f, 0.22f, 0.27f));
        Material grass = MaterialAsset("Grass", new Color(0.26f, 0.49f, 0.24f));
        Material barrier = MaterialAsset("Barrier", new Color(0.92f, 0.71f, 0.24f));
        Material stripe = MaterialAsset("Track Stripe", new Color(0.96f, 0.95f, 0.82f));
        Material rubber = MaterialAsset("Kart Rubber", new Color(0.09f, 0.1f, 0.13f));
        Material seat = MaterialAsset("Kart Seat", new Color(0.2f, 0.23f, 0.29f));
        Material blue = MaterialAsset("Blue Token", new Color(0.15f, 0.72f, 1f));
        Material red = MaterialAsset("Red Token", new Color(1f, 0.21f, 0.22f));
        Material item = MaterialAsset("Item Box", new Color(0.94f, 0.38f, 0.82f));

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(55f, -25f, 0f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(13f, 1f, 11f);
        ground.GetComponent<MeshRenderer>().sharedMaterial = grass;

        BuildRoad(road, barrier);
        BuildRoadMarkings(stripe);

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
            kart.transform.position = new Vector3(-9f - row * 3.5f, 0.43f, -RadiusZ + lane);
            kart.transform.rotation = Quaternion.LookRotation(Vector3.right);
            Material kartPaint = MaterialAsset("Kart " + i, kartColors[i]);
            kart.GetComponent<MeshRenderer>().enabled = false;
            BuildKartVisual(kart.transform, kartPaint, rubber, seat);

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

        GameObject pickups = new GameObject("Pickups");
        for (int i = 0; i < 16; i++)
        {
            float angle = Angle(i, 16) + 0.075f;
            bool isRed = i == 5 || i == 13;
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
            float angle = Angle(i * 4 + 2, 16);
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = "Item Box";
            box.transform.SetParent(pickups.transform);
            box.transform.position = Center(angle) + Normal(angle) * (i % 2 == 0 ? -2f : 2f) + Vector3.up;
            box.transform.localScale = Vector3.one * 1.2f;
            box.GetComponent<MeshRenderer>().sharedMaterial = item;
            box.GetComponent<Collider>().isTrigger = true;
            box.AddComponent<ItemBox>();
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

    private static void BuildRoad(Material road, Material barrier)
    {
        GameObject track = new GameObject("Oval Road");
        Mesh mesh = new Mesh { name = "Oval Road Mesh" };
        Vector3[] vertices = new Vector3[(RoadSegments + 1) * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[RoadSegments * 6];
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
            int t = i * 6;
            int v = i * 2;
            triangles[t] = v;
            triangles[t + 1] = v + 2;
            triangles[t + 2] = v + 1;
            triangles[t + 3] = v + 1;
            triangles[t + 4] = v + 2;
            triangles[t + 5] = v + 3;
        }
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        string meshPath = GeneratedFolder + "/OvalRoad.asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (existing != null)
        {
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            mesh = existing;
        }
        else AssetDatabase.CreateAsset(mesh, meshPath);
        track.AddComponent<MeshFilter>().sharedMesh = mesh;
        track.AddComponent<MeshRenderer>().sharedMaterial = road;
        track.AddComponent<MeshCollider>().sharedMesh = mesh;

        GameObject walls = new GameObject("Road Barriers");
        for (int i = 0; i < 48; i++)
        {
            float angle = Angle(i, 48);
            Vector3 center = Center(angle);
            Vector3 normal = Normal(angle);
            Vector3 tangent = Tangent(angle);
            float length = Vector3.Distance(Center(angle), Center(Angle(i + 1, 48))) + 0.25f;
            for (int side = -1; side <= 1; side += 2)
            {
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = side < 0 ? "Inner Barrier" : "Outer Barrier";
                wall.transform.SetParent(walls.transform);
                wall.transform.position = center + normal * side * (RoadHalfWidth + 0.35f) + Vector3.up * 0.65f;
                wall.transform.rotation = Quaternion.LookRotation(tangent);
                wall.transform.localScale = new Vector3(0.6f, 1.3f, length);
                wall.GetComponent<MeshRenderer>().sharedMaterial = barrier;
            }
        }
    }

    private static void BuildRoadMarkings(Material stripe)
    {
        GameObject markings = new GameObject("Road Markings");
        for (int i = 0; i < 48; i++)
        {
            float angle = Angle(i, 48);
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
    private static Vector3 Center(float angle) => new Vector3(Mathf.Cos(angle) * RadiusX, 0f, Mathf.Sin(angle) * RadiusZ);
    private static Vector3 Tangent(float angle) => new Vector3(-Mathf.Sin(angle) * RadiusX, 0f, Mathf.Cos(angle) * RadiusZ).normalized;
    private static Vector3 Normal(float angle) => Vector3.Cross(Vector3.up, Tangent(angle)).normalized;
}
