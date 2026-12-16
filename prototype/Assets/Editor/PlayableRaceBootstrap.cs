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
    private static Mesh bikiniOrganicRockMesh;
    private static Mesh bikiniDuneMesh;
    private static Mesh bikiniKelpMesh;
    private static Mesh bikiniCoralFanMesh;
    private static Mesh bikiniFenceMesh;
    private static Mesh bikiniCaveMouthMesh;
    private static Mesh bikiniFlowerMesh;
    private static Mesh bikiniTownSpireMesh;
    private const string ScenePath = "Assets/Scenes/PlayableRace.unity";
    private const string DamScenePath = "Assets/Scenes/DamPrix.unity";
    private const string RancidScenePath = "Assets/Scenes/RancidRaceway.unity";
    private const string BikiniScenePath = "Assets/Scenes/BikiniBottomBlowout.unity";
    private const string GeneratedFolder = "Assets/Game/Generated";
    // The PS1 course has broad open sand and grass, not a narrow marked road.
    // Keep a generous driving corridor even where its collision edges are hidden.
    private const float RoadHalfWidth = 14f;
    private const int RoadSegments = 256;
    private const int WaypointCount = 64;
    private const int GateCount = 12;

    // A provisional, editable route study. The PS1 reference confirms the
    // course name and landmarks, but not a complete overhead layout yet.
    // Replace these points after frame-by-frame capture of the actual course.
    private static readonly Vector3[] ReptarCoursePoints =
    {
        new Vector3(0f, 0f, -38f),
        new Vector3(29f, 0f, -40f),
        new Vector3(53f, 0f, -34f),
        new Vector3(68f, 0f, -16f),
        new Vector3(68f, 0f, 7f),
        new Vector3(45f, 0f, 18f),
        new Vector3(32f, 0f, 37f),
        new Vector3(10f, 0f, 28f),
        new Vector3(0f, 0f, 50f),
        new Vector3(-28f, 0f, 48f),
        new Vector3(-43f, 0f, 28f),
        new Vector3(-59f, 0f, 17f),
        new Vector3(-62f, 0f, -8f),
        new Vector3(-42f, 0f, -23f),
        new Vector3(-20f, 0f, -30f)
    };

    // The longplay establishes Dam Prix's forest, road, cave and water order,
    // not its overhead coordinates. This distinct spline is a playable study.
    private static readonly Vector3[] DamCoursePoints =
    {
        new Vector3(-9f, 0f, -48f), new Vector3(19f, 0f, -46f),
        new Vector3(49f, 0f, -39f), new Vector3(66f, 0f, -23f),
        new Vector3(69f, 0f, -1f), new Vector3(56f, 0f, 10f),
        new Vector3(65f, 0f, 31f), new Vector3(40f, 0f, 48f),
        new Vector3(20f, 0f, 60f), new Vector3(-1f, 0f, 52f),
        new Vector3(-26f, 0f, 40f), new Vector3(-46f, 0f, 47f),
        new Vector3(-66f, 0f, 28f), new Vector3(-66f, 0f, 2f),
        new Vector3(-48f, 0f, -21f), new Vector3(-27f, 0f, -35f)
    };
    // These new layouts reproduce the observed sequence of locations, while
    // their exact turns remain provisional until an overhead map is available.
    private static readonly Vector3[] RancidCoursePoints =
    {
        new Vector3(-4f, 0f, -56f), new Vector3(24f, 0f, -57f),
        new Vector3(49f, 0f, -48f), new Vector3(67f, 0f, -29f),
        new Vector3(70f, 0f, -4f), new Vector3(48f, 0f, 14f),
        new Vector3(70f, 0f, 37f), new Vector3(51f, 0f, 53f),
        new Vector3(24f, 0f, 55f), new Vector3(7f, 0f, 42f),
        new Vector3(-14f, 0f, 51f), new Vector3(-39f, 0f, 48f),
        new Vector3(-62f, 0f, 33f), new Vector3(-69f, 0f, 5f),
        new Vector3(-61f, 0f, -22f), new Vector3(-34f, 0f, -43f)
    };
    private static readonly Vector3[] BikiniCoursePoints =
    {
        new Vector3(0f, 0f, -53f), new Vector3(28f, 0f, -57f),
        new Vector3(54f, 0f, -43f), new Vector3(67f, 0f, -19f),
        new Vector3(50f, 0f, 0f), new Vector3(37f, 0f, 18f),
        new Vector3(58f, 0f, 44f), new Vector3(30f, 0f, 60f),
        new Vector3(4f, 0f, 64f), new Vector3(-22f, 0f, 54f),
        new Vector3(-44f, 0f, 55f), new Vector3(-67f, 0f, 39f),
        new Vector3(-72f, 0f, 12f), new Vector3(-60f, 0f, -12f),
        new Vector3(-48f, 0f, -37f), new Vector3(-24f, 0f, -48f)
    };
    private enum TrackKind { Reptar, Dam, Rancid, Bikini }
    private static TrackKind buildingTrack;
    private static bool buildingDamPrix => buildingTrack == TrackKind.Dam;
    private static Vector3[] CoursePoints => buildingTrack switch
    {
        TrackKind.Dam => DamCoursePoints,
        TrackKind.Rancid => RancidCoursePoints,
        TrackKind.Bikini => BikiniCoursePoints,
        _ => ReptarCoursePoints
    };

    [MenuItem("Nicktoons Prototype/Create Playable Race")]
    public static void CreatePlayableRace() => CreateTrack(TrackKind.Reptar);

    [MenuItem("Nicktoons Prototype/Create Dam Prix")]
    public static void CreateDamPrix() => CreateTrack(TrackKind.Dam);

    [MenuItem("Nicktoons Prototype/Create Rancid Raceway")]
    public static void CreateRancidRaceway() => CreateTrack(TrackKind.Rancid);

    [MenuItem("Nicktoons Prototype/Create Bikini Bottom Blowout")]
    public static void CreateBikiniBottomBlowout() => CreateTrack(TrackKind.Bikini);

    private static void CreateTrack(TrackKind kind)
    {
        buildingTrack = kind;
        bool damPrix = kind == TrackKind.Dam;
        bool rancid = kind == TrackKind.Rancid;
        bool bikini = kind == TrackKind.Bikini;
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory(GeneratedFolder);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Material road = rancid
            ? MaterialAsset("Rancid Worn Asphalt", new Color(0.92f, 0.90f, 0.93f))
            : bikini
            ? MaterialAsset("Bikini Seabed Road", new Color(0.39f, 0.43f, 0.48f))
            : damPrix
            ? MaterialAsset("Dam Asphalt", new Color(0.89f, 0.90f, 0.93f))
            : MaterialAsset("Beach Road", new Color(0.96f, 0.85f, 0.70f));
        Material tunnelRoad = rancid
            ? MaterialAsset("Rancid Warehouse Floor", new Color(0.21f, 0.22f, 0.26f))
            : bikini
            ? MaterialAsset("Bikini Cave Floor", new Color(0.11f, 0.17f, 0.27f))
            : damPrix
            ? MaterialAsset("Dam Water Passage", new Color(0.10f, 0.31f, 0.43f))
            : MaterialAsset("Tunnel Road", new Color(0.10f, 0.19f, 0.14f));
        Material grassRoad = rancid
            ? MaterialAsset("Rancid Neon Floor", new Color(0.25f, 0.18f, 0.30f))
            : bikini
            ? MaterialAsset("Bikini Wooden Bridge", new Color(0.47f, 0.30f, 0.18f))
            : damPrix
            ? MaterialAsset("Dam Sandy Apron", new Color(0.72f, 0.55f, 0.24f))
            : MaterialAsset("Toy Park Road", new Color(0.31f, 0.59f, 0.23f));
        Material grass = rancid
            ? MaterialAsset("Rancid Forest Ground", new Color(0.19f, 0.37f, 0.17f))
            : bikini
            ? MaterialAsset("Bikini Golden Sand", new Color(0.69f, 0.61f, 0.48f))
            : damPrix
            ? MaterialAsset("Dam Ochre Ground", new Color(0.74f, 0.55f, 0.24f))
            : MaterialAsset("Sand", new Color(0.92f, 0.84f, 0.72f));
        Material barrier = rancid
            ? MaterialAsset("Rancid Concrete Edge", new Color(0.54f, 0.53f, 0.50f))
            : bikini
            ? MaterialAsset("Bikini Coral Guard", new Color(0.59f, 0.34f, 0.62f))
            : damPrix
            ? MaterialAsset("Dam Barrier White", new Color(0.91f, 0.93f, 0.87f))
            : MaterialAsset("Barrier Yellow", new Color(0.98f, 0.77f, 0.18f));
        Material barrierBlue = rancid
            ? MaterialAsset("Rancid Steel Edge", new Color(0.17f, 0.34f, 0.39f))
            : bikini
            ? MaterialAsset("Bikini Kelp Guard", new Color(0.17f, 0.48f, 0.47f))
            : damPrix
            ? MaterialAsset("Dam Barrier Blue", new Color(0.10f, 0.46f, 0.88f))
            : MaterialAsset("Barrier Blue", new Color(0.12f, 0.55f, 0.82f));
        Material stripe = rancid
            ? MaterialAsset("Rancid White Stripe", new Color(0.87f, 0.83f, 0.68f))
            : bikini
            ? MaterialAsset("Bikini Chalk Stripe", new Color(0.47f, 0.50f, 0.48f))
            : damPrix
            ? MaterialAsset("Dam Yellow Stripe", new Color(0.94f, 0.76f, 0.08f))
            : MaterialAsset("Track Stripe", new Color(0.96f, 0.95f, 0.82f));
        Material rubber = MaterialAsset("Kart Rubber", new Color(0.09f, 0.1f, 0.13f));
        Material seat = MaterialAsset("Kart Seat", new Color(0.2f, 0.23f, 0.29f));
        Material landmarkGreen = MaterialAsset("Landmark Green", new Color(0.17f, 0.68f, 0.28f));
        Material landmarkDark = MaterialAsset("Landmark Dark", new Color(0.12f, 0.36f, 0.24f));
        Material landmarkPink = MaterialAsset("Landmark Pink", new Color(0.98f, 0.37f, 0.66f));
        Material boostYellow = MaterialAsset("Boost Token Sun Yellow", new Color(1f, 0.82f, 0.08f));
        Material boostOrange = MaterialAsset("Boost Token Fire Orange", new Color(1f, 0.36f, 0.04f));
        Material giftGold = MaterialAsset("Gift Gold", new Color(1f, 0.74f, 0.08f));
        Material giftEdge = MaterialAsset("Gift Orange Edge", new Color(0.94f, 0.25f, 0.05f));
        Material giftMark = MaterialAsset("Gift Dark Mark", new Color(0.46f, 0.09f, 0.05f));
        Material tokenCore = MaterialAsset("Token White Core", new Color(0.91f, 1f, 0.98f));
        Material tokenSpark = MaterialAsset("Token Gold Spark", new Color(1f, 0.89f, 0.12f));
        Material coral = MaterialAsset("Track Coral", new Color(0.93f, 0.31f, 0.27f));
        Material cream = MaterialAsset("Track Cream", new Color(1f, 0.9f, 0.61f));
        Material teal = MaterialAsset("Track Teal", new Color(0.13f, 0.69f, 0.64f));
        Material bark = MaterialAsset("Scenery Bark", new Color(0.43f, 0.28f, 0.18f));

        // Original HD albedo studies. The PS1 footage is used only as a color
        // and surface reference; its pixels are never imported into runtime art.
        if (damPrix || rancid || bikini)
            ApplyAlbedo(road, "WornAsphaltAlbedo_v1.png", new Vector2(2f, 0.25f));
        else if (!bikini)
            ApplyAlbedo(road, "CoastalSandAlbedo_v1.png", new Vector2(2f, 0.25f));
        if (bikini || (!damPrix && !rancid))
            ApplyAlbedo(grass, "CoastalSandAlbedo_v1.png",
                bikini ? new Vector2(28f, 26f) : new Vector2(18f, 16f));

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = damPrix ? 1.25f : rancid ? 1.0f : bikini ? 1.08f : 1.1f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = 0.25f;
        sun.transform.rotation = Quaternion.Euler(55f, -25f, 0f);
        RenderSettings.ambientLight = bikini ? new Color(0.34f, 0.50f, 0.56f) :
            rancid ? new Color(0.51f, 0.57f, 0.56f) :
            new Color(0.62f, 0.65f, 0.63f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 85f;
        RenderSettings.fogEndDistance = 275f;
        RenderSettings.fogColor = bikini ? new Color(0.15f, 0.51f, 0.63f) :
            rancid ? new Color(0.52f, 0.67f, 0.72f) :
            damPrix ? new Color(0.62f, 0.52f, 0.64f) :
            new Color(0.52f, 0.69f, 0.77f);
        bool hasGradientSky = ConfigureTrackSky(kind);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = bikini
            ? new Vector3(46f, 1f, 42f) : new Vector3(30f, 1f, 26f);
        ground.GetComponent<MeshRenderer>().sharedMaterial = grass;

        BuildRoad(road, tunnelRoad, grassRoad, barrier, barrierBlue);
        if (damPrix)
        {
            BuildDamRoadMarkings(stripe);
            BuildDamPrixScenery();
            BuildBoostPads();
        }
        else if (rancid)
        {
            BuildDamRoadMarkings(stripe);
            BuildRancidScenery();
            BuildBoostPads();
        }
        else if (bikini)
        {
            BuildDamRoadMarkings(stripe);
            BuildBikiniScenery();
            BuildBoostPads();
        }
        else
        {
            BuildRoadMarkings(stripe);
            BuildProvisionalLandmarks(landmarkGreen, landmarkDark, landmarkPink, stripe);
            BuildTrackDressing(coral, cream, teal, landmarkGreen, bark);
            BuildReferenceSections();
            BuildBoostPads();
        }
        BuildDistantClouds(kind);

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
        director.TrackId = kind switch
        {
            TrackKind.Dam => "dam_prix_hd_study_v1",
            TrackKind.Rancid => "rancid_raceway_hd_study_v1",
            TrackKind.Bikini => "bikini_bottom_blowout_hd_study_v1",
            _ => "reptar_hd_study_v3"
        };

        GameObject gateRoot = new GameObject("Checkpoint Gates");
        Transform[] gates = new Transform[GateCount];
        for (int i = 0; i < GateCount; i++)
        {
            float angle = Angle(i, GateCount);
            float route = i / (float)GateCount;
            float leftEdge = BoundaryDistance(route, -1);
            float rightEdge = BoundaryDistance(route, 1);
            GameObject gate = new GameObject(i == 0 ? "Start and Finish" : "Checkpoint " + i);
            gate.transform.SetParent(gateRoot.transform);
            gate.transform.position = Center(angle) +
                Normal(angle) * ((rightEdge - leftEdge) * 0.5f) +
                Vector3.up * 3f;
            gate.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            BoxCollider trigger = gate.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            float gateWidth = leftEdge + rightEdge + 1f;
            trigger.size = new Vector3(gateWidth, 8f, 3f);
            gate.AddComponent<CheckpointGate>().Index = i;
            gates[i] = gate.transform;
        }
        director.Checkpoints = gates;

        Color[] kartColors =
        {
            new Color(0.95f, 0.27f, 0.19f), new Color(0.2f, 0.55f, 1f),
            new Color(0.98f, 0.8f, 0.18f), new Color(0.58f, 0.34f, 0.89f),
            new Color(0.15f, 0.78f, 0.48f), new Color(0.98f, 0.49f, 0.14f),
            new Color(0.94f, 0.42f, 0.64f), new Color(0.16f, 0.69f, 0.73f)
        };
        RacerProgress[] racers = new RacerProgress[kartColors.Length];
        RacerVisualIdentity[] selectableVisuals =
            new RacerVisualIdentity[RacerVisualIdentity.Names.Length];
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
            selectableVisuals[i] = RacerVisualFactory.Build(
                kart.transform, i, kartPaint, rubber, seat);

            Rigidbody body = kart.AddComponent<Rigidbody>();
            body.mass = 320f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.useGravity = true;
            body.constraints = RigidbodyConstraints.FreezeRotationX |
                RigidbodyConstraints.FreezeRotationZ;

            KartMotor motor = kart.AddComponent<KartMotor>();
            motor.TopSpeed = 22.47f;
            motor.MaximumHorizontalSpeed = 33.528f;
            motor.Acceleration = 26f;
            motor.AdditionalGravity = 7.2f;
            motor.LateralGrip = 52f;
            motor.TurnRateAtSpeed = 75f;
            motor.SlideGripFraction = 0.35f;
            motor.SlideSpeedRetention = 0.92f;
            KartRespawn recovery = kart.AddComponent<KartRespawn>();
            recovery.Director = director;
            recovery.Waypoints = waypoints;
            recovery.RoadHalfWidth = RoadHalfWidth;
            BoostReserve boost = kart.AddComponent<BoostReserve>();
            // Scene files serialize component values. Set this explicitly so
            // rebuilding every track clears the old 0.12/sec reserve leak.
            boost.LeakPerSecond = 0f;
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
                AIDriver finishCruise = kart.AddComponent<AIDriver>();
                finishCruise.Motor = motor;
                finishCruise.Director = director;
                finishCruise.Boost = boost;
                finishCruise.Waypoints = waypoints;
                finishCruise.PreferredSpeed = 20f;
                finishCruise.ResultsOnly = true;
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
                ai.PreferredSpeed = motor.TopSpeed;
            }
        }
        // The race has eight physical karts. Additional roster entries are
        // inactive art donors that the selector can swap onto the player kart.
        GameObject artLibrary = new GameObject("Selectable Racer Art Library");
        for (int i = kartColors.Length; i < selectableVisuals.Length; i++)
        {
            GameObject donor = new GameObject("Art Donor " + RacerVisualIdentity.Names[i]);
            donor.transform.SetParent(artLibrary.transform);
            Material donorPaint = MaterialAsset("Kart " + i,
                Color.HSVToRGB(Mathf.Repeat(i * 0.17f, 1f), 0.62f, 0.88f));
            selectableVisuals[i] = RacerVisualFactory.Build(
                donor.transform, i, donorPaint, rubber, seat);
        }
        artLibrary.SetActive(false);
        director.Racers = racers;
        RacerSelection selection = new GameObject("Racer Selection")
            .AddComponent<RacerSelection>();
        selection.Director = director;
        selection.Karts = selectableVisuals;

        GameObject pickups = new GameObject("Pickups");
        // Frequent, tightly spaced diamonds form single and double trails
        // across different driving lines. Keep the groups between gift rows;
        // full-charge orange diamonds remain isolated from each trail.
        int[] trailStarts = { 120, 195, 320, 390, 470, 630, 815, 970 };
        float[] trailLanes = { -6f, 4f, -3f, 6f, -5f, 3f, 6f, -4f };
        for (int trail = 0; trail < trailStarts.Length; trail++)
        {
            bool doubleLine = trail % 3 == 2;
            for (int step = 0; step < 5; step++)
            {
                float angle = Angle(trailStarts[trail] + step * 8, 1000);
                if (doubleLine)
                {
                    BuildBoostPickup(pickups.transform, angle,
                        trailLanes[trail] - 2f, false,
                        boostYellow, boostOrange, tokenCore, tokenSpark);
                    BuildBoostPickup(pickups.transform, angle,
                        trailLanes[trail] + 2f, false,
                        boostYellow, boostOrange, tokenCore, tokenSpark);
                }
                else BuildBoostPickup(pickups.transform, angle,
                    trailLanes[trail], false, boostYellow, boostOrange,
                    tokenCore, tokenSpark);
            }
        }
        int[] fullPositions = { 285, 720, 900 };
        float[] fullLanes = { -7f, 7f, -2f };
        for (int i = 0; i < fullPositions.Length; i++)
            BuildBoostPickup(pickups.transform, Angle(fullPositions[i], 1000),
                fullLanes[i], true, boostYellow, boostOrange,
                tokenCore, tokenSpark);

        // Four boxes across each widened road section give eight racers more
        // routes into a pickup. Each package respawns independently.
        int[] rowPositions = { 75, 260, 570, 760, 930 };
        for (int row = 0; row < rowPositions.Length; row++)
        {
            float angle = Angle(rowPositions[row], 1000);
            for (int column = 0; column < 4; column++)
                BuildGiftBox(pickups.transform, row, column, angle,
                    giftGold, giftEdge, giftMark);
        }

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = hasGradientSky ? CameraClearFlags.Skybox :
            CameraClearFlags.SolidColor;
        camera.backgroundColor = damPrix
            ? new Color(0.55f, 0.40f, 0.70f)
            : rancid ? new Color(0.49f, 0.67f, 0.78f)
            : bikini ? new Color(0.07f, 0.74f, 0.82f)
            : new Color(0.07f, 0.39f, 0.81f);
        camera.fieldOfView = 58f;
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

        string trackScenePath = kind switch
        {
            TrackKind.Dam => DamScenePath,
            TrackKind.Rancid => RancidScenePath,
            TrackKind.Bikini => BikiniScenePath,
            _ => ScenePath
        };
        if (!EditorSceneManager.SaveScene(scene, trackScenePath))
            throw new IOException("Could not save playable race scene.");
        AssetDatabase.ImportAsset(trackScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true),
            new EditorBuildSettingsScene(DamScenePath, true),
            new EditorBuildSettingsScene(RancidScenePath, true),
            new EditorBuildSettingsScene(BikiniScenePath, true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("Playable race scene created: " + trackScenePath);
    }

    [MenuItem("Nicktoons Prototype/Create and Export Playable iOS")]
    public static void CreateAndExportPlayableIos()
    {
        CreatePlayableRace();
        CreateDamPrix();
        CreateRancidRaceway();
        CreateBikiniBottomBlowout();
        EditorSceneManager.OpenScene(ScenePath);
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.alishanpremani.kartprototype2026");
        PlayerSettings.iOS.targetOSVersionString = "16.0";
        PlayerSettings.iOS.appleEnableAutomaticSigning = true;
        PlayerSettings.iOS.appleDeveloperTeamID = "MG7Q4BWKS5";
        Directory.CreateDirectory("Builds");
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath, DamScenePath, RancidScenePath, BikiniScenePath },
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

    private static void BuildBoostPickup(Transform parent, float angle, float lane,
        bool isFull, Material yellow, Material orange, Material white, Material spark)
    {
        GameObject token = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        token.name = isFull ? "Full Orange Boost Diamond" : "Yellow Boost Diamond";
        token.transform.SetParent(parent);
        token.transform.position = Center(angle) + Normal(angle) * lane +
            Vector3.up * 0.72f;
        token.GetComponent<MeshRenderer>().enabled = false;
        SphereCollider trigger = token.GetComponent<SphereCollider>();
        trigger.radius = 0.78f;
        trigger.isTrigger = true;

        GameObject art = new GameObject("Token Art");
        art.transform.SetParent(token.transform, false);
        Material color = isFull ? orange : yellow;
        AddVisual(PrimitiveType.Cube, "Faceted Diamond", art.transform,
            Vector3.zero, new Vector3(0.54f, 0.54f, 0.54f),
            Quaternion.Euler(24f, 45f, 45f), color);
        AddVisual(PrimitiveType.Cube, "Light Core", art.transform,
            new Vector3(0f, 0f, -0.25f), new Vector3(0.18f, 0.18f, 0.05f),
            Quaternion.Euler(0f, 0f, 45f), white);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI * 0.5f;
            AddVisual(PrimitiveType.Cube, "Gold Spark Arc", art.transform,
                new Vector3(Mathf.Sin(a) * 0.41f, Mathf.Cos(a) * 0.41f, 0f),
                new Vector3(0.06f, 0.20f, 0.06f),
                Quaternion.Euler(0f, 0f, i * 90f + 25f), spark);
        }
        token.AddComponent<BoostToken>().Amount = isFull ? 5f : 1f;
    }

    private static void BuildGiftBox(Transform parent, int row, int column,
        float angle, Material gold, Material edge, Material mark)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Gift Row " + row.ToString("00") + " Lane " + column;
        box.transform.SetParent(parent);
        box.transform.position = Center(angle) + Normal(angle) *
            ((column - 1.5f) * 6f) + Vector3.up * 1.1f;
        box.GetComponent<MeshRenderer>().enabled = false;
        BoxCollider trigger = box.GetComponent<BoxCollider>();
        trigger.size = new Vector3(1.25f, 1.25f, 1.25f);
        trigger.isTrigger = true;
        GameObject art = new GameObject("Gift Art");
        art.transform.SetParent(box.transform, false);
        AddVisual(PrimitiveType.Cube, "Golden Package", art.transform,
            Vector3.zero, Vector3.one * 1.14f, Quaternion.identity, gold);
        for (int x = -1; x <= 1; x += 2)
        for (int z = -1; z <= 1; z += 2)
        {
            AddVisual(PrimitiveType.Cube, "Orange Corner Trim", art.transform,
                new Vector3(x * 0.57f, 0f, z * 0.57f),
                new Vector3(0.09f, 1.2f, 0.09f), Quaternion.identity, edge);
            AddVisual(PrimitiveType.Cube, "Orange Top Trim", art.transform,
                new Vector3(0f, x * 0.57f, z * 0.57f),
                new Vector3(1.2f, 0.09f, 0.09f), Quaternion.identity, edge);
            AddVisual(PrimitiveType.Cube, "Orange Side Trim", art.transform,
                new Vector3(x * 0.57f, z * 0.57f, 0f),
                new Vector3(0.09f, 0.09f, 1.2f), Quaternion.identity, edge);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            // The PS1 face print is unresolved at 502x360. A clean red mark
            // captures its contrast without pretending to trace exact pixels.
            AddVisual(PrimitiveType.Cube, "Reddish Face Mark", art.transform,
                new Vector3(0f, 0.12f, side * 0.6f),
                new Vector3(0.61f, 0.16f, 0.035f),
                Quaternion.Euler(0f, 0f, 26f), mark);
            AddVisual(PrimitiveType.Cube, "Reddish Face Mark", art.transform,
                new Vector3(0.18f, -0.1f, side * 0.6f),
                new Vector3(0.21f, 0.24f, 0.035f),
                Quaternion.identity, mark);
            AddVisual(PrimitiveType.Cube, "Reddish Side Mark", art.transform,
                new Vector3(side * 0.6f, 0.12f, 0f),
                new Vector3(0.035f, 0.16f, 0.61f),
                Quaternion.Euler(26f, 0f, 0f), mark);
        }
        box.AddComponent<ItemBox>();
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
            int surface = buildingTrack switch
            {
                TrackKind.Dam => route >= 0.34f && route < 0.51f ? 1 :
                    route >= 0.20f && route < 0.31f ? 2 : 0,
                TrackKind.Rancid => route >= 0.16f && route < 0.70f ?
                    (route >= 0.37f && route < 0.54f ? 2 : 1) : 0,
                TrackKind.Bikini => (route >= 0.13f && route < 0.18f) ||
                    (route >= 0.34f && route < 0.52f) ? 1 :
                    route >= 0.065f && route < 0.115f ? 2 : 0,
                _ => route >= 0.35f && route < 0.52f ? 1 :
                    route >= 0.57f && route < 0.94f ? 2 : 0
            };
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
        string meshPath = GeneratedFolder + (buildingTrack switch
        {
            TrackKind.Dam => "/DamPrixRoad.asset",
            TrackKind.Rancid => "/RancidRacewayRoad.asset",
            TrackKind.Bikini => "/BikiniBottomBlowoutRoad.asset",
            _ => "/RacewayRoad.asset"
        });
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
        Material bikiniSandCurb = buildingTrack == TrackKind.Bikini
            ? MaterialAsset("Bikini Town Sand Curb", new Color(0.86f, 0.77f, 0.58f))
            : null;
        Material bikiniCaveCurb = buildingTrack == TrackKind.Bikini
            ? MaterialAsset("Bikini Cave Stone Curb", new Color(0.19f, 0.25f, 0.37f))
            : null;
        for (int i = 0; i < 96; i++)
        {
            float angle = Angle(i, 96);
            float nextAngle = Angle(i + 1, 96);
            float route = i / 96f;
            float nextRoute = (i + 1) / 96f;
            for (int side = -1; side <= 1; side += 2)
            {
                bool visibleSeaEdge = buildingTrack != TrackKind.Reptar ||
                    (side < 0 && (route < 0.24f || route >= 0.83f));
                Vector3 first = Center(angle) +
                    Normal(angle) * side * BoundaryDistance(route, side);
                Vector3 second = Center(nextAngle) +
                    Normal(nextAngle) * side * BoundaryDistance(nextRoute, side);
                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = side < 0 ? "Sea Side Boundary" : "Land Side Boundary";
                wall.transform.SetParent(walls.transform);
                wall.transform.position = (first + second) * 0.5f + Vector3.up * 0.65f;
                wall.transform.rotation = Quaternion.LookRotation(second - first);
                wall.transform.localScale = new Vector3(0.6f, 1.3f,
                    Vector3.Distance(first, second) + 0.25f);
                MeshRenderer renderer = wall.GetComponent<MeshRenderer>();
                bool bikiniEdge = buildingTrack == TrackKind.Bikini;
                bool bikiniCave = (route >= 0.13f && route < 0.18f) ||
                    (route >= 0.34f && route < 0.52f);
                renderer.sharedMaterial = bikiniEdge
                    ? (bikiniCave ? bikiniCaveCurb : bikiniSandCurb)
                    : (i / 2) % 2 == 0 ? barrier : barrierBlue;
                if (bikiniEdge)
                {
                    // Keep the same physical boundary, but the source shows
                    // low rough edging under sand/rock rather than tall rails.
                    wall.transform.position -= Vector3.up * 0.37f;
                    wall.transform.localScale = new Vector3(0.9f, 0.56f,
                        Vector3.Distance(first, second) + 0.3f);
                }
                // Open grassy/sandy sections have spaced, physical scenery
                // instead of a continuous invisible wall. Cliff and tunnel
                // segments retain their guard edges.
                bool openLandscape = (route >= 0.07f && route < 0.19f) ||
                    (route >= 0.57f && route < 0.75f);
                if (buildingTrack == TrackKind.Bikini)
                    openLandscape = (route >= 0.03f && route < 0.12f) ||
                        (route >= 0.58f && route < 0.73f);
                if (openLandscape)
                {
                    renderer.enabled = false;
                    wall.GetComponent<Collider>().enabled = false;
                    if (i % 3 == 0)
                    {
                        GameObject berm = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        berm.name = "Natural Roadside Berm";
                        berm.transform.SetParent(walls.transform);
                        berm.transform.position = Center(angle) +
                            Normal(angle) * side * (RoadHalfWidth + 2.2f) +
                            Vector3.up * 0.45f;
                        berm.transform.localScale = new Vector3(3.6f,
                            1.55f + (i % 2) * 0.35f, 4.4f);
                        berm.GetComponent<MeshRenderer>().sharedMaterial =
                            bikiniEdge ? bikiniSandCurb : grassRoad;
                    }
                }
                else renderer.enabled = visibleSeaEdge;
            }
        }
    }

    private static float BoundaryDistance(float route, int side)
    {
        if (buildingTrack != TrackKind.Reptar)
            return route >= 0.33f && route < 0.52f
                ? RoadHalfWidth + 0.35f : RoadHalfWidth + 1.5f;
        float tunnel = Mathf.SmoothStep(0f, 1f,
            Mathf.InverseLerp(0.33f, 0.36f, route)) *
            (1f - Mathf.SmoothStep(0f, 1f,
                Mathf.InverseLerp(0.52f, 0.55f, route)));
        float sea = side < 0 ? Mathf.Max(
            1f - Mathf.SmoothStep(0f, 1f,
                Mathf.InverseLerp(0.22f, 0.26f, route)),
            Mathf.SmoothStep(0f, 1f,
                Mathf.InverseLerp(0.81f, 0.85f, route))) : 0f;
        float cliff = side > 0 ? 1f - Mathf.SmoothStep(0f, 1f,
            Mathf.InverseLerp(0.33f, 0.37f, route)) : 0f;
        float openDistance = Mathf.Lerp(RoadHalfWidth + 24f,
            RoadHalfWidth + 5f, cliff);
        return Mathf.Lerp(openDistance, RoadHalfWidth + 0.35f,
            Mathf.Max(sea, tunnel));
    }

    private static void BuildRoadMarkings(Material stripe)
    {
        GameObject markings = new GameObject("Road Markings");
        Material pebbles = MaterialAsset("Sand Pebbles", new Color(0.24f, 0.23f, 0.18f));
        for (int i = 0; i < 68; i++)
        {
            float section = (i * 0.6180339f) % 1f;
            float route = i < 52 ? 0.015f + section * 0.32f :
                0.94f + section * 0.055f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            float lane = ((i * 0.41421356f) % 1f - 0.5f) *
                (RoadHalfWidth * 1.6f);
            AddVisual(PrimitiveType.Cube, "Scattered Dark Pebble", markings.transform,
                Center(angle) + Normal(angle) * lane + Vector3.up * 0.08f,
                new Vector3(0.12f + i % 3 * 0.08f, 0.025f, 0.15f + i % 4 * 0.07f),
                Quaternion.Euler(0f, i * 37f, 0f), pebbles);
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
        GameObject figure = new GameObject("Distant Reptar Figure");
        float figureAngle = Angle(42, 64);
        figure.transform.position = Center(figureAngle) - Normal(figureAngle) *
            (RoadHalfWidth + 43f);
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

        // The recording shows a small tan hut near the fairground ride.
        GameObject carousel = new GameObject("Fairground Hut");
        float carouselAngle = Angle(45, 64);
        carousel.transform.position = Center(carouselAngle) - Normal(carouselAngle) *
            (RoadHalfWidth + 19f);
        AddVisual(PrimitiveType.Cube, "Tan Walls", carousel.transform,
            new Vector3(0f, 2.2f, 0f), new Vector3(5f, 4.4f, 4.4f),
            Quaternion.identity, pale);
        AddVisual(PrimitiveType.Cube, "Pink Roof", carousel.transform,
            new Vector3(0f, 4.8f, 0f), new Vector3(6f, 0.7f, 5.4f),
            Quaternion.Euler(0f, 0f, 5f), pink);
        AddVisual(PrimitiveType.Cube, "Dark Door", carousel.transform,
            new Vector3(0f, 1.55f, 2.24f), new Vector3(1.6f, 3.1f, 0.1f),
            Quaternion.identity, dark);
        AddVisual(PrimitiveType.Cube, "Yellow Wall Lamp", carousel.transform,
            new Vector3(1.75f, 3.25f, 2.31f), new Vector3(0.7f, 0.75f, 0.25f),
            Quaternion.identity, pale);
        AddVisual(PrimitiveType.Cube, "Lamp Dark Frame", carousel.transform,
            new Vector3(1.75f, 3.25f, 2.45f), new Vector3(0.83f, 0.87f, 0.05f),
            Quaternion.identity, dark);
        AddVisual(PrimitiveType.Cube, "Lamp Bright Face", carousel.transform,
            new Vector3(1.75f, 3.25f, 2.49f), new Vector3(0.56f, 0.6f, 0.05f),
            Quaternion.identity, pale);
    }

    private static void BuildTrackDressing(Material coral, Material cream,
        Material teal, Material foliage, Material bark)
    {
        GameObject scenery = new GameObject("Provisional Track Dressing");

        // The PS1 start is an open sandy line beneath the flying ride. Keep
        // the checkerboard, but leave the skyline clear of a generic arch.
        float start = Angle(0, GateCount);
        GameObject arch = new GameObject("Start Finish Checkerboard");
        arch.transform.SetParent(scenery.transform);
        arch.transform.position = Center(start);
        arch.transform.rotation = Quaternion.LookRotation(Tangent(start));
        Material checkerDark = MaterialAsset("Finish Dark", new Color(0.08f, 0.08f, 0.07f));
        for (int row = 0; row < 2; row++)
        {
            for (int column = 0; column < 20; column++)
            {
                AddVisual(PrimitiveType.Cube, "Finish Checker", arch.transform,
                    new Vector3((column - 9.5f) * 1f, 0.09f,
                        row == 0 ? -0.5f : 0.5f),
                    new Vector3(0.98f, 0.025f, 0.98f), Quaternion.identity,
                    (row + column) % 2 == 0 ? cream : checkerDark);
            }
        }

        // Distant palms and corner flags give the flat route distinct visual
        // sections. Place them beyond the walls; they have no collision.
        for (int i = 0; i < 12; i++)
        {
            float angle = i < 8 ? Angle(i + 1, 64) :
                Angle(57 + (i - 8) * 2, 64);
            float side = -1f;
            GameObject tree = new GameObject("Coastal Palm " + i.ToString("00"));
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
        for (int i = 0; i < 7; i++)
        {
            float angle = Angle(54 + i, 64);
            GameObject flag = new GameObject("Ride Exit Flag " + i.ToString("00"));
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
        Material sea = MaterialAsset("Coastal Sea", new Color(0.03f, 0.25f, 0.58f));
        Material island = MaterialAsset("Distant Island", new Color(0.21f, 0.55f, 0.32f));
        Material cloud = MaterialAsset("Coastal Cloud", new Color(0.94f, 0.97f, 0.94f));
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
        Material warmOrange = MaterialAsset("Flying Reptar Orange", new Color(0.83f, 0.33f, 0.1f));
        Material rideRed = MaterialAsset("Pirate Ride Red", new Color(0.69f, 0.12f, 0.13f));
        Material rideGreen = MaterialAsset("Pirate Ride Green", new Color(0.18f, 0.51f, 0.27f));
        Material lamp = MaterialAsset("Tunnel Lamp", new Color(1f, 0.93f, 0.68f));
        lamp.EnableKeyword("_EMISSION");
        lamp.SetColor("_EmissionColor", new Color(0.38f, 0.29f, 0.11f));
        EditorUtility.SetDirty(lamp);

        // Open sea begins beyond the southern edge of the broad sand island.
        AddVisual(PrimitiveType.Cube, "Sea Horizon", root.transform,
            new Vector3(0f, -0.12f, 170f), new Vector3(390f, 0.2f, 120f),
            Quaternion.identity, sea);
        for (int i = 0; i < 7; i++)
        {
            AddVisual(PrimitiveType.Sphere, "Distant Island " + i, root.transform,
                new Vector3(-145f + i * 48f, 1.1f, 214f - (i % 2) * 11f),
                new Vector3(27f + i % 3 * 8f, 5f + i % 3 * 2f, 16f),
                Quaternion.identity, island);
        }
        // The PS1 coastal straight has layered white cloud shapes above the
        // distant islands. Keep them far beyond the drivable shore.
        for (int i = 0; i < 8; i++)
        {
            Vector3 basePosition = new Vector3(-155f + i * 45f,
                16f + i % 3 * 2.5f, 226f + i % 2 * 12f);
            for (int puff = 0; puff < 3; puff++)
                AddVisual(PrimitiveType.Sphere, "Coastal Cloud Puff", root.transform,
                    basePosition + new Vector3((puff - 1) * 7f,
                        puff == 1 ? 1.8f : 0f, 0f),
                    new Vector3(puff == 1 ? 12f : 9f, 3.3f, 2.5f),
                    Quaternion.identity, cloud);
        }
        BuildCoastalWater(root.transform, sea);
        BuildFairgroundGround(root.transform, park);
        BuildFlyingReptar(root.transform, warmOrange, cliff, cream: yellow,
            dark: stoneDark);

        // A cliff and tower occupy the landward edge of the coastal opening.
        for (int i = 1; i <= 21; i++)
        {
            float angle = Angle(i, 64);
            float height = 14f + (i * 7 % 5) * 1.5f;
            GameObject segment = new GameObject("Coastal Cliff " + i.ToString("00"));
            segment.transform.SetParent(root.transform);
            segment.transform.position = Center(angle) + Normal(angle) *
                (RoadHalfWidth + 11f);
            segment.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Cliff Face", segment.transform,
                new Vector3(0f, height * 0.5f - 0.15f, 0f),
                new Vector3(12f, height, 9f), Quaternion.identity,
                i % 3 == 0 ? cliffLight : cliff);
            // Rock lobes stay beyond the driving edge and soften the repeated
            // rectangular cliff modules visible in the chase camera.
            for (int lobe = 0; lobe < 3; lobe++)
                AddVisual(PrimitiveType.Sphere, "Cliff Rock Lobe", segment.transform,
                    new Vector3(-5.7f, height * (0.22f + lobe * 0.24f),
                        (lobe - 1) * 2.8f),
                    new Vector3(2.5f + lobe * 0.4f, 3.7f + lobe * 0.5f, 4.2f),
                    Quaternion.Euler(0f, i * 17f + lobe * 31f, 0f),
                    lobe % 2 == 0 ? cliff : cliffLight);
            AddVisual(PrimitiveType.Cube, "Grass Lip", segment.transform,
                new Vector3(0f, height + 0.05f, 0f),
                new Vector3(12.2f, 0.45f, 9.2f), Quaternion.identity, park);
            for (int band = 1; band <= 2; band++)
                AddVisual(PrimitiveType.Cube, "Layered Cliff Strata", segment.transform,
                    new Vector3(-6.02f, height * band / 3f, 0f),
                    new Vector3(0.13f, 0.16f, 8.7f),
                    Quaternion.Euler(0f, 0f, i % 2 == 0 ? 4f : -4f),
                    i % 2 == 0 ? cliffLight : cliff);
            AddVisual(PrimitiveType.Sphere, "Uneven Grass Crest", segment.transform,
                new Vector3(-2f, height + 0.5f, i % 2 == 0 ? -2f : 2f),
                new Vector3(8f, 0.8f, 4.8f), Quaternion.identity, park);
        }
        float towerAngle = Angle(14, 64);
        GameObject tower = new GameObject("Castle Gap Left Of Cliff");
        tower.transform.SetParent(root.transform);
        tower.transform.position = Center(towerAngle) - Normal(towerAngle) *
            (RoadHalfWidth + 12f);
        tower.transform.rotation = Quaternion.LookRotation(Tangent(towerAngle));
        AddVisual(PrimitiveType.Cube, "Castle Main Wall", tower.transform,
            new Vector3(0f, 7.2f, 0f), new Vector3(8.8f, 14.4f, 12f),
            Quaternion.identity, stone);
        AddVisual(PrimitiveType.Cube, "Dark Doorway Facing Track", tower.transform,
            new Vector3(4.46f, 3.6f, 0f), new Vector3(0.16f, 7.2f, 3.1f),
            Quaternion.identity, stoneDark);
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Cylinder, "Gray Castle Turret", tower.transform,
                new Vector3(0f, 12.2f, side * 6.2f),
                new Vector3(3.5f, 12.2f, 3.5f), Quaternion.identity, stone);
            AddVisual(PrimitiveType.Cylinder, "Dark Castle Spire", tower.transform,
                new Vector3(0f, 25.8f, side * 6.2f),
                new Vector3(3.8f, 3.6f, 3.8f), Quaternion.identity, stoneDark);
            for (int slit = 0; slit < 2; slit++)
                AddVisual(PrimitiveType.Cube, "Turret Window", tower.transform,
                    new Vector3(3.58f, 10f + slit * 5f, side * 6.2f),
                    new Vector3(0.11f, 1.8f, 0.9f),
                    Quaternion.identity, stoneDark);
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
                    i % 3 == 0 ? tunnelLight : tunnel, solid: true);
            AddVisual(PrimitiveType.Cube, "Tunnel Roof", bay.transform,
                new Vector3(0f, 7.4f, 0f),
                new Vector3(RoadHalfWidth * 2f + 8f, 2f, 8.5f),
                Quaternion.identity, i % 4 == 0 ? tunnelLight : tunnel,
                solid: true);
            if (i % 3 == 0)
            {
                for (int side = -1; side <= 1; side += 2)
                    AddVisual(PrimitiveType.Cube, "Brown Green Portal Post", bay.transform,
                        new Vector3(side * (RoadHalfWidth + 2.4f), 3.7f, -3.9f),
                        new Vector3(1.6f, 7.4f, 1.5f),
                        Quaternion.identity, i == 0 ? tunnelLight : cliff,
                        solid: true);
                AddVisual(PrimitiveType.Cube, "Heavy Overhead Beam", bay.transform,
                    new Vector3(0f, 7.1f, -3.9f),
                    new Vector3(RoadHalfWidth * 2f + 3.2f, 1.1f, 1.7f),
                    Quaternion.identity, cliff, solid: true);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                AddVisual(PrimitiveType.Sphere, "Mossy Tunnel Boulder", bay.transform,
                    new Vector3(side * (RoadHalfWidth + 3f), 0.78f,
                        i % 2 == 0 ? 2.3f : -2.3f),
                    new Vector3(1.7f, 1.65f, 5.2f), Quaternion.identity,
                    i % 2 == 0 ? tunnelLight : tunnel, solid: true);
                AddVisual(PrimitiveType.Cube, "Layered Green Rock", bay.transform,
                    new Vector3(side * (RoadHalfWidth + 1.8f), 4.8f, 0f),
                    new Vector3(0.18f, 0.28f, 7.8f), Quaternion.identity,
                    tunnelLight);
            }
            if (i % 3 == 1)
            {
                AddVisual(PrimitiveType.Cylinder, "Hanging Lamp Stem", bay.transform,
                    new Vector3(0f, 6.25f, 0f),
                    new Vector3(0.09f, 0.85f, 0.09f), Quaternion.identity, stoneDark);
                AddVisual(PrimitiveType.Sphere, "Hanging Pale Lamp", bay.transform,
                    new Vector3(0f, 5.38f, 0f),
                    new Vector3(0.78f, 0.5f, 0.78f), Quaternion.identity, lamp);
            }
        }

        // The broad green apron is one terrain mesh so the course no longer
        // reads as a painted green road with strip-shaped verges.
        float rideAngle = Angle(49, 64);
        GameObject ride = new GameObject("Purple Ride Supports Over Grass");
        ride.transform.SetParent(root.transform);
        ride.transform.position = Center(rideAngle);
        ride.transform.rotation = Quaternion.LookRotation(Tangent(rideAngle));
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Cube, "Tall Tapered Purple Tower", ride.transform,
                new Vector3(side * (RoadHalfWidth + 4.8f), 12.5f, 0f),
                new Vector3(5.2f, 25f, 5.5f),
                Quaternion.Euler(0f, 0f, side * -4f), ridePurple);
            AddVisual(PrimitiveType.Cube, "Magenta Tower Face", ride.transform,
                new Vector3(side * (RoadHalfWidth + 4.8f), 12.5f, -2.82f),
                new Vector3(4.4f, 23.7f, 0.12f),
                Quaternion.Euler(0f, 0f, side * -4f), ridePink);
        }
        // The yellow star sign is a useful read in the fairground approach.
        GameObject starSign = new GameObject("Fairground Star Sign");
        starSign.transform.SetParent(root.transform);
        starSign.transform.position = Center(Angle(48, 64)) +
            Normal(Angle(48, 64)) * (RoadHalfWidth + 18f);
        starSign.transform.rotation = Quaternion.LookRotation(Tangent(Angle(48, 64)));
        AddVisual(PrimitiveType.Cylinder, "Star Sign Post", starSign.transform,
            new Vector3(0f, 3.8f, 0f), new Vector3(0.15f, 3.8f, 0.15f),
            Quaternion.identity, stoneDark);
        AddVisual(PrimitiveType.Cube, "Star Sign Center", starSign.transform,
            new Vector3(0f, 7.2f, 0f), new Vector3(2.8f, 2.8f, 0.3f),
            Quaternion.Euler(0f, 0f, 45f), yellow);
        for (int point = 0; point < 4; point++)
            AddVisual(PrimitiveType.Cube, "Star Sign Point", starSign.transform,
                new Vector3(Mathf.Sin(point * Mathf.PI * 0.5f) * 1.95f,
                    7.2f + Mathf.Cos(point * Mathf.PI * 0.5f) * 1.95f, 0f),
                new Vector3(0.8f, 1.45f, 0.28f),
                Quaternion.Euler(0f, 0f, point * 90f), yellow);
        AddVisual(PrimitiveType.Cylinder, "Ride Hub", ride.transform,
            new Vector3(0f, 25.6f, 0f), new Vector3(4f, 1.1f, 4f),
            Quaternion.Euler(90f, 0f, 0f), ridePurple);
        AddVisual(PrimitiveType.Cube, "Ride Crossbeam", ride.transform,
            new Vector3(0f, 24.3f, 0f),
            new Vector3(RoadHalfWidth * 2f + 10f, 1.2f, 1.5f),
            Quaternion.identity, yellow);
        BuildGiantReptarLegs(root.transform, park, tunnelLight, yellow);
        BuildPirateShipSwing(root.transform, rideRed, rideGreen, yellow, stoneDark);

        for (int i = 35; i < 46; i++)
        {
            float angle = Angle(i, 64);
            GameObject fence = new GameObject("Fairground Fence " + i.ToString("00"));
            fence.transform.SetParent(root.transform);
            fence.transform.position = Center(angle) + Normal(angle) *
                (RoadHalfWidth + 18f);
            fence.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Brown Fence", fence.transform,
                new Vector3(0f, 2.1f, 0f), new Vector3(0.35f, 4.2f, 8f),
                Quaternion.identity, cliff);
            AddVisual(PrimitiveType.Cube, "Green Pointed Fence Trim", fence.transform,
                new Vector3(0f, 4.55f, 0f), new Vector3(0.55f, 0.65f, 8.2f),
                Quaternion.identity, park);
        }

        // The recording shows repeating blue/yellow chevrons along the coast.
        for (int i = 0; i < 19; i++)
        {
            float angle = i < 11 ? Angle(i + 1, 64) :
                Angle(52 + i - 11, 64);
            GameObject sign = new GameObject("Coastal Chevron " + i.ToString("00"));
            sign.transform.SetParent(root.transform);
            sign.transform.position = Center(angle) - Normal(angle) *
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
        for (int i = 58; i <= 63; i++)
        {
            float angle = Angle(i, 64);
            GameObject flag = new GameObject("Coastal Return Red Flag " + i);
            flag.transform.SetParent(root.transform);
            flag.transform.position = Center(angle) - Normal(angle) *
                (RoadHalfWidth + 3.5f);
            flag.transform.rotation = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cylinder, "White Flag Pole", flag.transform,
                new Vector3(0f, 2.1f, 0f), new Vector3(0.09f, 2.1f, 0.09f),
                Quaternion.identity, yellow);
            AddVisual(PrimitiveType.Cube, "Red Flag", flag.transform,
                new Vector3(0.75f, 3.7f, 0f), new Vector3(1.5f, 0.8f, 0.08f),
                Quaternion.identity, rideRed);
        }
    }

    private static void BuildFairgroundGround(Transform parent, Material grass)
    {
        // The source shows open grass between the Reptar legs and rides, with
        // no painted lane or narrow strip of road. Fill the whole apron while
        // retaining the broad road collider for driving and checkpoints.
        GameObject terrain = new GameObject("Open Fairground Grass");
        terrain.transform.SetParent(parent);
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int i = 36; i <= 60; i++)
        {
            float angle = Angle(i, 64);
            Vector3 center = Center(angle) + Vector3.up * 0.018f;
            Vector3 normal = Normal(angle);
            vertices.Add(center - normal * 55f);
            vertices.Add(center + normal * 55f);
            if (i == 60) continue;
            int v = (i - 36) * 2;
            triangles.Add(v);
            triangles.Add(v + 2);
            triangles.Add(v + 1);
            triangles.Add(v + 1);
            triangles.Add(v + 2);
            triangles.Add(v + 3);
        }
        Mesh mesh = new Mesh { name = "Fairground Ground Mesh" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        string path = GeneratedFolder + "/FairgroundGround.asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            mesh = existing;
        }
        else AssetDatabase.CreateAsset(mesh, path);
        terrain.AddComponent<MeshFilter>().sharedMesh = mesh;
        terrain.AddComponent<MeshRenderer>().sharedMaterial = grass;
    }

    private static void BuildCoastalWater(Transform parent, Material sea)
    {
        // The broad sand plane hid the water in the phone screenshot. This
        // corridor follows the sea-side barrier without painting over the road.
        GameObject water = new GameObject("Visible Coastal Water");
        water.transform.SetParent(parent);
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int section = 0; section < 2; section++)
        {
            int first = section == 0 ? 0 : 56;
            // Sea remains visible behind the castle, but the near shore
            // recedes there so water never paints over the tower's sand base.
            int last = section == 0 ? 21 : 64;
            int start = vertices.Count;
            for (int i = first; i <= last; i++)
            {
                float angle = Angle(i, 64);
                Vector3 center = Center(angle);
                Vector3 normal = Normal(angle);
                float nearShore = RoadHalfWidth + 2.6f;
                if (section == 0)
                    nearShore += 75f * Mathf.SmoothStep(0f, 1f,
                        Mathf.InverseLerp(10f, 21f, i));
                vertices.Add(center - normal * nearShore +
                    Vector3.up * 0.045f);
                vertices.Add(center - normal * 105f + Vector3.up * 0.045f);
                if (i == last) continue;
                int v = start + (i - first) * 2;
                triangles.Add(v);
                triangles.Add(v + 1);
                triangles.Add(v + 2);
                triangles.Add(v + 1);
                triangles.Add(v + 3);
                triangles.Add(v + 2);
            }
        }
        Mesh mesh = new Mesh { name = "Coastal Water Mesh" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        string path = GeneratedFolder + "/CoastalWater.asset";
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            mesh = existing;
        }
        else AssetDatabase.CreateAsset(mesh, path);
        water.AddComponent<MeshFilter>().sharedMesh = mesh;
        water.AddComponent<MeshRenderer>().sharedMaterial = sea;
    }

    private static void BuildFlyingReptar(Transform parent, Material orange,
        Material warmBrown, Material cream, Material dark)
    {
        float angle = Angle(4, 64);
        GameObject flyer = new GameObject("Flying Orange Dinosaur Ride");
        flyer.transform.SetParent(parent);
        flyer.transform.position = Center(angle) - Normal(angle) *
            (RoadHalfWidth + 10f);
        flyer.transform.rotation = Quaternion.LookRotation(Tangent(angle));
        AddVisual(PrimitiveType.Sphere, "Flying Body", flyer.transform,
            new Vector3(0f, 15f, 0f), new Vector3(4.5f, 2.4f, 7f),
            Quaternion.identity, orange);
        AddVisual(PrimitiveType.Cube, "Flying Neck", flyer.transform,
            new Vector3(0f, 15.5f, 4f), new Vector3(1.2f, 1.6f, 4.2f),
            Quaternion.Euler(-12f, 0f, 0f), warmBrown);
        AddVisual(PrimitiveType.Sphere, "Flying Head", flyer.transform,
            new Vector3(0f, 16.1f, 6.5f), new Vector3(2.2f, 1.5f, 2.7f),
            Quaternion.identity, orange);
        AddVisual(PrimitiveType.Cube, "Flying Beak", flyer.transform,
            new Vector3(0f, 15.8f, 8.15f), new Vector3(1.4f, 0.45f, 2.4f),
            Quaternion.Euler(10f, 0f, 0f), cream);
        AddVisual(PrimitiveType.Cube, "Flying Tail", flyer.transform,
            new Vector3(0f, 14.65f, -5f), new Vector3(1.1f, 0.55f, 5f),
            Quaternion.Euler(15f, 0f, 0f), warmBrown);
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Cube, "Wide Orange Wing", flyer.transform,
                new Vector3(side * 5f, 15.6f, -0.5f),
                new Vector3(9.5f, 0.35f, 3.7f),
                Quaternion.Euler(0f, side * -12f, side * -13f), orange);
            AddVisual(PrimitiveType.Cube, "Wing Tip", flyer.transform,
                new Vector3(side * 9.8f, 15.1f, -1.1f),
                new Vector3(4.1f, 0.25f, 2.1f),
                Quaternion.Euler(0f, side * -25f, side * -28f), warmBrown);
            AddVisual(PrimitiveType.Sphere, "Eye", flyer.transform,
                new Vector3(side * 0.8f, 16.45f, 7.45f),
                new Vector3(0.33f, 0.33f, 0.33f), Quaternion.identity, dark);
        }
    }

    private static void BuildGiantReptarLegs(Transform parent, Material green,
        Material dark, Material claws)
    {
        float angle = Angle(41, 64);
        GameObject giant = new GameObject("Giant Reptar Legs Over Road");
        giant.transform.SetParent(parent);
        giant.transform.position = Center(angle);
        giant.transform.rotation = Quaternion.LookRotation(Tangent(angle));
        AddVisual(PrimitiveType.Sphere, "Body Above Road", giant.transform,
            new Vector3(0f, 17f, 0f), new Vector3(19f, 6f, 7f),
            Quaternion.identity, green);
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Capsule, "Giant Thigh", giant.transform,
                new Vector3(side * 10.5f, 10f, -0.7f),
                new Vector3(4.5f, 7f, 4.4f),
                Quaternion.Euler(0f, 0f, side * -7f), green);
            AddVisual(PrimitiveType.Capsule, "Giant Lower Leg", giant.transform,
                new Vector3(side * 10.8f, 4.6f, 0.7f),
                new Vector3(3.5f, 5.1f, 3.6f),
                Quaternion.Euler(12f, 0f, 0f), dark);
            AddVisual(PrimitiveType.Sphere, "Giant Foot", giant.transform,
                new Vector3(side * 10.7f, 1f, 2.9f),
                new Vector3(5.4f, 1.9f, 6.2f), Quaternion.identity, green);
            for (int claw = 0; claw < 4; claw++)
                AddVisual(PrimitiveType.Cube, "Pale Toe Claw", giant.transform,
                    new Vector3(side * 10.7f + (claw - 1.5f) * 1.05f, 0.55f, 5.7f),
                    new Vector3(0.65f, 0.45f, 1.6f),
                    Quaternion.Euler(-18f, 0f, 0f), claws);
        }
    }

    private static void BuildPirateShipSwing(Transform parent, Material red,
        Material green, Material yellow, Material dark)
    {
        float angle = Angle(55, 64);
        GameObject ride = new GameObject("Red Pirate Ship Swing");
        ride.transform.SetParent(parent);
        ride.transform.position = Center(angle);
        ride.transform.rotation = Quaternion.LookRotation(Tangent(angle));
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Cube, "Angled Red Support", ride.transform,
                new Vector3(side * (RoadHalfWidth + 3.8f), 10.5f, 0f),
                new Vector3(1.3f, 20f, 1.6f),
                Quaternion.Euler(0f, 0f, side * -18f), red);
            AddVisual(PrimitiveType.Cube, "Swing Cable", ride.transform,
                new Vector3(side * 4.3f, 14.2f, 0f),
                new Vector3(0.22f, 9f, 0.22f),
                Quaternion.Euler(0f, 0f, side * 5f), dark);
        }
        AddVisual(PrimitiveType.Cube, "Top Ride Beam", ride.transform,
            new Vector3(0f, 20f, 0f),
            new Vector3(RoadHalfWidth * 2f + 10f, 1.1f, 2f),
            Quaternion.identity, red);
        AddVisual(PrimitiveType.Cube, "Suspended Green Hull", ride.transform,
            new Vector3(0f, 8.3f, 0f), new Vector3(12f, 2.1f, 4.4f),
            Quaternion.Euler(0f, 0f, -9f), green);
        AddVisual(PrimitiveType.Cube, "Red Hull Rim", ride.transform,
            new Vector3(0f, 9.6f, 0f), new Vector3(12.7f, 0.7f, 4.8f),
            Quaternion.Euler(0f, 0f, -9f), red);
        AddVisual(PrimitiveType.Cube, "Ship Mast", ride.transform,
            new Vector3(0f, 12.5f, 0f), new Vector3(0.3f, 6f, 0.3f),
            Quaternion.Euler(0f, 0f, -9f), dark);
        AddVisual(PrimitiveType.Cube, "Yellow Ride Flag", ride.transform,
            new Vector3(1.2f, 15.2f, 0f), new Vector3(2.4f, 1.1f, 0.1f),
            Quaternion.identity, yellow);
    }

    private static void BuildBoostPads()
    {
        GameObject pads = new GameObject("Provisional Track Boost Arrows");
        Material sun = MaterialAsset("Boost Pad Sun Yellow", new Color(1f, 0.91f, 0.12f));
        Material amber = MaterialAsset("Boost Pad Amber", new Color(1f, 0.62f, 0.05f));
        Material flame = MaterialAsset("Boost Pad Flame Orange", new Color(1f, 0.31f, 0.03f));
        int[] routeSegments = { 2, 5, 8, 11, 14 };
        for (int i = 0; i < routeSegments.Length; i++)
        {
            float angle = Angle(routeSegments[i], CoursePoints.Length) + 0.018f;
            bool isStrong = i == 2;
            GameObject pad = new GameObject(isStrong ? "Strong Boost Arrow" : "Boost Arrow");
            pad.transform.SetParent(pads.transform);
            pad.transform.position = Center(angle) + Vector3.up * 0.1f;
            // The two diagonal bars form a chevron toward local -Z. Turn the
            // pad around so its visible point follows the driving direction.
            pad.transform.rotation = Quaternion.LookRotation(-Tangent(angle));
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
                Material stripeColor = isStrong ? (stripe == 1 ? sun : flame) :
                    (stripe == 1 ? sun : amber);
                AddVisual(PrimitiveType.Cube, "Left Arrow", pad.transform,
                    new Vector3(-0.7f, -0.02f, z),
                    new Vector3(0.3f, 0.03f, 1.55f),
                    Quaternion.Euler(0f, -45f, 0f), stripeColor);
                AddVisual(PrimitiveType.Cube, "Right Arrow", pad.transform,
                    new Vector3(0.7f, -0.02f, z),
                    new Vector3(0.3f, 0.03f, 1.55f),
                    Quaternion.Euler(0f, 45f, 0f), stripeColor);
            }
        }
    }

    private static void BuildDamRoadMarkings(Material yellow)
    {
        Transform root = new GameObject("Dam Prix Road Markings").transform;
        Material white = MaterialAsset("Dam Checker White", new Color(0.96f, 0.96f, 0.91f));
        Material black = MaterialAsset("Dam Checker Black", new Color(0.07f, 0.08f, 0.09f));
        for (int x = 0; x < 16; x++)
        for (int z = 0; z < 2; z++)
        {
            float lane = (x - 7.5f) * (RoadHalfWidth * 2f / 16f);
            Vector3 position = Center(Angle(0, GateCount)) +
                Normal(Angle(0, GateCount)) * lane +
                Tangent(Angle(0, GateCount)) * (z - 0.5f) * 0.95f +
                Vector3.up * 0.09f;
            AddVisual(PrimitiveType.Cube, "Checker", root, position,
                new Vector3(RoadHalfWidth * 2f / 16f, 0.025f, 0.95f),
                Quaternion.LookRotation(Tangent(Angle(0, GateCount))),
                (x + z) % 2 == 0 ? white : black);
        }
        for (int i = 2; i < 105; i++)
        {
            float route = i / 106f;
            if (route >= 0.34f && route < 0.52f) continue;
            float angle = Angle(i, 106);
            AddVisual(PrimitiveType.Cube, "Yellow Center Dash", root,
                Center(angle) + Vector3.up * 0.09f,
                buildingTrack == TrackKind.Bikini
                    ? new Vector3(0.18f, 0.025f, 1.1f)
                    : new Vector3(0.28f, 0.025f, 2.2f),
                Quaternion.LookRotation(Tangent(angle)), yellow);
        }
    }

    private static void BuildDamPrixScenery()
    {
        Transform root = new GameObject("Dam Prix Landmarks").transform;
        Material bank = MaterialAsset("Dam Golden Bank", new Color(0.91f, 0.68f, 0.23f));
        Material bankShade = MaterialAsset("Dam Bank Shade", new Color(0.61f, 0.35f, 0.18f));
        Material pine = MaterialAsset("Dam Pine Green", new Color(0.06f, 0.22f, 0.19f));
        Material pineLight = MaterialAsset("Dam Pine Highlight", new Color(0.10f, 0.36f, 0.28f));
        Material trunk = MaterialAsset("Dam Tree Trunk", new Color(0.35f, 0.21f, 0.13f));
        Material orange = MaterialAsset("Dam Autumn Orange", new Color(0.95f, 0.43f, 0.11f));
        Material plum = MaterialAsset("Dam Cave Plum", new Color(0.38f, 0.21f, 0.36f));
        Material caveDark = MaterialAsset("Dam Cave Shadow", new Color(0.14f, 0.11f, 0.22f));
        Material water = MaterialAsset("Dam Blue Water", new Color(0.10f, 0.51f, 0.77f));
        Material timber = MaterialAsset("Dam Timber", new Color(0.56f, 0.27f, 0.18f));
        Material white = MaterialAsset("Dam Sign White", new Color(0.91f, 0.90f, 0.80f));

        // Continuous ochre banks and conifers give the long open-road segment
        // the same broad color rhythm as the directly inspected PS1 frames.
        for (int i = 0; i < 64; i++)
        {
            float route = (i + 0.5f) / 64f;
            float angle = Angle(i, 64);
            // Timber walls and water define the cave. Decorative banks here
            // used to cut across its drivable road without a collider.
            if (route >= 0.28f && route < 0.58f) continue;
            for (int side = -1; side <= 1; side += 2)
            {
                float bankHeight = 1.8f + (i % 5) * 0.42f;
                Vector3 bankPosition = Center(angle) +
                    Normal(angle) * side * 24f + Vector3.up * (bankHeight * 0.45f);
                AddVisual(PrimitiveType.Sphere, "Rounded Golden Road Bank", root,
                    bankPosition, new Vector3(9f, bankHeight, 9f),
                    Quaternion.LookRotation(Tangent(angle)),
                    (i + side) % 3 == 0 ? bankShade : bank);
                if (i % 2 == 0)
                    BuildDamPine(root, Center(angle) + Normal(angle) * side *
                        (25f + i % 4 * 2f), 6f + (i % 4) * 1.1f,
                        pine, pineLight, trunk);
                if (i % 9 == 3)
                    BuildDamAutumnTree(root, Center(angle) + Normal(angle) * side * 23f,
                        trunk, orange);
            }
        }

        // The water/timber passage occupies a dedicated section of the route.
        // Roof beams and supports are visual only; the tested road collider and
        // checkpoints remain unobstructed by scenery.
        for (int i = 0; i < 13; i++)
        {
            float route = 0.35f + i * 0.013f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            Vector3 center = Center(angle);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Purple Cave Roof", root,
                center + Vector3.up * 7.3f,
                new Vector3(29f, 2.2f, 8f), along,
                i % 3 == 0 ? plum : caveDark);
            for (int side = -1; side <= 1; side += 2)
            {
                AddVisual(PrimitiveType.Cube, "Timber Passage Wall", root,
                    center + Normal(angle) * side * 13f + Vector3.up * 3.1f,
                    new Vector3(2.4f, 6.2f, 8.2f), along,
                    i % 2 == 0 ? timber : plum);
                AddVisual(PrimitiveType.Cube, "Blue Water Channel", root,
                    center + Normal(angle) * side * 18.2f + Vector3.up * 0.10f,
                    new Vector3(8.3f, 0.13f, 8f), along, water);
            }
        }
        for (int i = 0; i < 5; i++)
        {
            float angle = Angle(Mathf.RoundToInt((0.35f + i * 0.039f) * 1000f), 1000);
            Vector3 center = Center(angle);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Cross Timber Beam", root,
                center + Vector3.up * 5.7f,
                new Vector3(28f, 0.9f, 1.1f), along, timber);
        }

        // A simple dam gate and white roadside huts provide silhouette cues
        // visible in the open sandy stretches of the reference recording.
        for (int i = 0; i < 3; i++)
        {
            float angle = Angle(205 + i * 26, 1000);
            Vector3 place = Center(angle) + Normal(angle) * 22f;
            AddVisual(PrimitiveType.Cube, "White Dam Hut", root,
                place + Vector3.up * 1.6f,
                new Vector3(4f, 3.2f, 4.5f),
                Quaternion.LookRotation(Tangent(angle)), white);
            AddVisual(PrimitiveType.Cube, "Ochre Hut Roof", root,
                place + Vector3.up * 3.3f,
                new Vector3(4.6f, 0.6f, 5f),
                Quaternion.LookRotation(Tangent(angle)), bankShade);
        }
    }

    private static void BuildDamPine(Transform parent, Vector3 point, float height,
        Material dark, Material light, Material trunk)
    {
        AddVisual(PrimitiveType.Cylinder, "Pine Trunk", parent,
            point + Vector3.up * 0.9f,
            new Vector3(0.32f, 0.95f, 0.32f), Quaternion.identity, trunk);
        for (int tier = 0; tier < 3; tier++)
            AddVisual(PrimitiveType.Cylinder, "Pine Canopy", parent,
                point + Vector3.up * (2.2f + tier * height * 0.23f),
                new Vector3(2.2f - tier * 0.44f, 1.1f + tier * 0.18f,
                    2.2f - tier * 0.44f),
                Quaternion.identity, tier % 2 == 0 ? dark : light);
    }

    private static void BuildDamAutumnTree(Transform parent, Vector3 point,
        Material trunk, Material orange)
    {
        AddVisual(PrimitiveType.Cylinder, "Autumn Tree Trunk", parent,
            point + Vector3.up * 2.1f,
            new Vector3(0.38f, 2.1f, 0.38f), Quaternion.identity, trunk);
        for (int i = 0; i < 3; i++)
            AddVisual(PrimitiveType.Sphere, "Autumn Crown", parent,
                point + new Vector3((i - 1) * 1.2f, 4.5f + i % 2 * 0.5f, 0f),
                new Vector3(2.3f, 2.6f, 2.3f), Quaternion.identity, orange);
    }

    private static void BuildRancidScenery()
    {
        Transform root = new GameObject("Rancid Raceway Landmarks").transform;
        Material forest = MaterialAsset("Rancid Forest Green", new Color(0.08f, 0.31f, 0.13f));
        Material lime = MaterialAsset("Rancid Toxic Lime", new Color(0.19f, 0.81f, 0.12f));
        Material trunk = MaterialAsset("Rancid Tree Trunk", new Color(0.29f, 0.23f, 0.13f));
        Material concrete = MaterialAsset("Rancid Pale Concrete", new Color(0.65f, 0.65f, 0.60f));
        Material steel = MaterialAsset("Rancid Blue Steel", new Color(0.19f, 0.37f, 0.45f));
        Material dark = MaterialAsset("Rancid Interior Shadow", new Color(0.12f, 0.13f, 0.19f));
        Material magenta = MaterialAsset("Rancid Neon Magenta", new Color(0.84f, 0.22f, 0.66f));
        Material hazard = MaterialAsset("Rancid Hazard Yellow", new Color(0.95f, 0.84f, 0.12f));
        Material black = MaterialAsset("Rancid Hazard Black", new Color(0.07f, 0.07f, 0.08f));

        // 09:30–12:00 in the local PS1 longplay: outdoor greenery at the
        // start, pale factory passages, and a saturated green/pink interior.
        // All scenic pieces use AddVisual, which removes their colliders.
        for (int i = 0; i < 56; i++)
        {
            float route = (i + 0.5f) / 56f;
            if (route >= 0.15f && route < 0.72f) continue;
            float angle = Angle(i, 56);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 basePoint = Center(angle) + Normal(angle) * side *
                    (21f + i % 4 * 2f);
                AddVisual(PrimitiveType.Cylinder, "Roadside Tree Trunk", root,
                    basePoint + Vector3.up * 3f, new Vector3(0.55f, 3f, 0.55f),
                    Quaternion.identity, trunk);
                AddVisual(PrimitiveType.Sphere, "Dense Roadside Canopy", root,
                    basePoint + Vector3.up * 7f,
                    new Vector3(3.5f + i % 3, 3.1f, 3.7f + i % 2),
                    Quaternion.identity, i % 5 == 0 ? lime : forest);
            }
        }
        for (int i = 0; i < 43; i++)
        {
            float route = 0.16f + i * 0.0125f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            Vector3 center = Center(angle);
            Vector3 normal = Normal(angle);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            bool neonHall = route >= 0.37f && route < 0.54f;
            Material wall = neonHall ? dark : i % 3 == 0 ? steel : concrete;
            for (int side = -1; side <= 1; side += 2)
            {
                AddVisual(PrimitiveType.Cube, "Factory Corridor Wall", root,
                    center + normal * side * 16f + Vector3.up * 4.8f,
                    new Vector3(2.1f, 9.6f, 8.5f), along, wall);
                if (i % 3 == 0)
                    AddVisual(PrimitiveType.Cube, "Neon Wall Strip", root,
                        center + normal * side * 14.8f + Vector3.up * 6.4f,
                        new Vector3(0.3f, 0.4f, 7.2f), along,
                        neonHall ? (side < 0 ? lime : magenta) : steel);
            }
            if (i % 2 == 0)
                AddVisual(PrimitiveType.Cube, "Factory Roof Panel", root,
                    center + Vector3.up * 10.2f,
                    new Vector3(34f, 0.9f, 8.7f), along,
                    neonHall ? dark : steel);
        }
        for (int i = 0; i < 7; i++)
        {
            float angle = Angle(204 + i * 80, 1000);
            Vector3 center = Center(angle);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Black Direction Board", root,
                center + Normal(angle) * 16.4f + Vector3.up * 4f,
                new Vector3(0.35f, 4f, 8f), along, black);
            for (int arrow = 0; arrow < 3; arrow++)
                AddVisual(PrimitiveType.Cube, "Yellow Direction Chevron", root,
                    center + Normal(angle) * 16.1f +
                    Tangent(angle) * ((arrow - 1) * 2.1f) + Vector3.up * 4f,
                    new Vector3(0.4f, 0.42f, 1.3f),
                    along * Quaternion.Euler(0f, 0f, 35f), hazard);
        }
    }

    private static void BuildBikiniScenery()
    {
        Transform root = new GameObject("Bikini Bottom Landmarks").transform;
        Material sand = MaterialAsset("Bikini Dune Sand", new Color(0.72f, 0.63f, 0.48f));
        Material kelp = MaterialAsset("Bikini Kelp", new Color(0.08f, 0.42f, 0.23f));
        Material kelpLight = MaterialAsset("Bikini Kelp Sunlit Edge",
            new Color(0.19f, 0.61f, 0.30f));
        Material purple = MaterialAsset("Bikini Coral Purple", new Color(0.53f, 0.25f, 0.62f));
        Material pink = MaterialAsset("Bikini Coral Pink", new Color(0.94f, 0.41f, 0.65f));
        // These tints multiply the painted albedo; keep enough value for the
        // blue/violet rock detail to survive iPhone lighting and color grading.
        Material cave = MaterialAsset("Bikini Cave Blue", new Color(0.49f, 0.57f, 0.72f));
        Material caveHighlight = MaterialAsset("Bikini Cave Blue Highlight", new Color(0.68f, 0.77f, 0.89f));
        Material fence = MaterialAsset("Bikini Woven Fence", new Color(0.32f, 0.27f, 0.17f));
        Material greenSilt = MaterialAsset("Bikini Green Seabed", new Color(0.27f, 0.55f, 0.25f));
        Material grayStone = MaterialAsset("Bikini Road Stone", new Color(0.37f, 0.39f, 0.42f));
        Material plank = MaterialAsset("Bikini Plank Brown", new Color(0.51f, 0.28f, 0.13f));
        Material rope = MaterialAsset("Bikini Fence Rope", new Color(0.57f, 0.52f, 0.37f));
        Material house = MaterialAsset("Bikini House Blue", new Color(0.22f, 0.50f, 0.70f));
        Material red = MaterialAsset("Bikini House Red", new Color(0.75f, 0.29f, 0.24f));
        Material flowerBlue = MaterialAsset("Bikini Distant Flower Blue",
            new Color(0.12f, 0.42f, 0.69f));
        Material flowerPink = MaterialAsset("Bikini Distant Flower Pink",
            new Color(0.80f, 0.30f, 0.66f));
        Material caveLip = MaterialAsset("Bikini Cave Mouth Rust Lip",
            new Color(0.68f, 0.32f, 0.12f));
        Material caveCoral = MaterialAsset("Bikini Cave Amber Coral",
            new Color(0.85f, 0.43f, 0.15f));
        Material chevronBlack = MaterialAsset("Bikini Bridge Chevron Black",
            new Color(0.10f, 0.13f, 0.17f));
        Material chevronWhite = MaterialAsset("Bikini Bridge Chevron White",
            new Color(0.87f, 0.91f, 0.82f));
        ApplyAlbedo(cave, "BikiniCaveBlueRockAlbedo_v1.png", Vector2.one);
        ApplyAlbedo(caveHighlight, "BikiniCaveBlueRockAlbedo_v1.png", Vector2.one);
        ApplyAlbedo(purple, "UnderseaCoralStoneAlbedo_v1.png", Vector2.one);
        ApplyAlbedo(pink, "UnderseaCoralStoneAlbedo_v1.png", Vector2.one);
        ApplyAlbedo(sand, "CoastalSandAlbedo_v1.png", Vector2.one);

        // Local PS1 longplay 12:50–13:52, followed through one full lap:
        // bridge near the line, fence approach, dark cave, open green/coral
        // seabed, then the town. The route curvature remains a provisional
        // interpretation because chase footage does not reveal a plan view.
        // The track's sand Ground plane provides the seabed. The previous
        // pale cube sat entirely beneath it and added geometry with no image.
        // Scenic dunes sit beyond the drivable corridor to avoid false edges.
        for (int i = 0; i < 72; i++)
        {
            float route = (i + 0.5f) / 72f;
            if (route >= 0.34f && route < 0.52f) continue;
            float angle = Angle(i, 72);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 point = Center(angle) + Normal(angle) * side *
                    (22f + i % 4 * 1.7f);
                AddBikiniMesh("Undulating Sand Bank", root, BikiniDuneMesh(),
                    point + Vector3.up * 0.02f,
                    new Vector3(8f + i % 3, 1.1f + i % 3 * 0.25f,
                        9f + i % 4),
                    Quaternion.Euler(0f, i * 67f, 0f),
                    route >= 0.65f && route < 0.79f ? greenSilt : sand);
                if (i % 3 == 0)
                {
                    AddBikiniMesh("Ribbon Kelp Cluster", root, BikiniKelpMesh(),
                        point + Vector3.up * 0.18f,
                        new Vector3(0.85f + i % 3 * 0.2f,
                            1f + i % 4 * 0.16f, 1f),
                        Quaternion.Euler(0f, i * 41f, 0f),
                        i % 2 == 0 ? kelp : kelpLight,
                        5f + i % 3, i * 0.83f + side);
                }
                if (i % 8 == 0)
                    AddBikiniMesh("Branching Fan Coral", root, BikiniCoralFanMesh(),
                        point + Normal(angle) * side * 3f,
                        new Vector3(0.85f + i % 3 * 0.16f,
                            0.8f + i % 4 * 0.12f, 1f),
                        Quaternion.LookRotation(-Normal(angle) * side),
                        i % 16 == 0 ? pink : purple);
            }
        }
        // Chunky overlapping stone forms soften the silhouette of the cave
        // roof while maintaining a clear 9 m high corridor for every kart.
        for (int i = 0; i < 18; i++)
        {
            float route = 0.34f + i * 0.010f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            Vector3 center = Center(angle);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Sphere, "Deep Blue Cave Vault", root,
                center + Vector3.up * 13f,
                new Vector3(39f, 8f, 12f), along,
                i % 4 == 0 ? caveHighlight : cave);
            for (int side = -1; side <= 1; side += 2)
            {
                AddVisual(PrimitiveType.Sphere, "Deep Blue Cave Wall Rock", root,
                    center + Normal(angle) * side * (RoadHalfWidth + 9.5f) + Vector3.up * 5.4f,
                    new Vector3(14f, 12f + i % 3 * 2f, 13f), along,
                    i % 5 == 0 ? caveHighlight : cave);
                if (i % 3 == 0)
                    AddBikiniMesh("Cave Wall Amber Coral", root,
                        BikiniCoralFanMesh(),
                        center + Normal(angle) * side * (RoadHalfWidth + 4.7f) +
                            Vector3.up * (1.1f + i % 2 * 0.45f),
                        new Vector3(0.48f, 0.70f + i % 4 * 0.12f, 0.48f),
                        Quaternion.LookRotation(-Normal(angle) * side),
                        caveCoral);
            }
        }
        foreach (float route in new[] { 0.34f, 0.505f })
        {
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            if (route < 0.4f)
                AddBikiniMesh("Warm Cave Portal Outer Lip", root,
                    BikiniCaveMouthMesh(),
                    Center(angle) - Tangent(angle) * 0.42f + Vector3.up * 0.18f,
                    new Vector3(1.065f, 1.07f, 1f),
                    Quaternion.LookRotation(Tangent(angle)), caveLip);
            AddBikiniMesh("Sculpted Blue Cave Mouth", root,
                BikiniCaveMouthMesh(), Center(angle) + Vector3.up * 0.18f,
                Vector3.one, Quaternion.LookRotation(Tangent(angle)),
                route < 0.4f ? caveHighlight : cave);
        }
        // The source bridge reads as one continuous timber deck with cross
        // joints and substantial timber rails, rather than floating planks.
        for (int i = 0; i < 10; i++)
        {
            float route = 0.065f + i * 0.005f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            Vector3 center = Center(angle);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Crosswise Bridge Plank", root,
                center + Vector3.up * 0.09f,
                new Vector3(RoadHalfWidth * 2f + 0.8f, 0.08f, 3.6f), along, plank);
            for (int side = -1; side <= 1; side += 2)
            {
                AddVisual(PrimitiveType.Cube, "Bridge Solid Timber Guard", root,
                    center + Normal(angle) * side * (RoadHalfWidth + 1.2f) +
                        Vector3.up * 0.62f,
                    new Vector3(0.65f, 1.24f, 5.5f), along, plank,
                    solid: true);
                AddVisual(PrimitiveType.Cube, "Bridge Timber Rail", root,
                    center + Normal(angle) * side * (RoadHalfWidth + 1.2f) + Vector3.up * 1.7f,
                    new Vector3(0.45f, 0.45f, 5.5f), along, rope,
                    solid: true);
                if (i % 2 == 0)
                    AddVisual(PrimitiveType.Cylinder, "Bridge Rail Post", root,
                        center + Normal(angle) * side * (RoadHalfWidth + 1.2f) + Vector3.up * 1.1f,
                        new Vector3(0.45f, 1.2f, 0.45f), along, plank,
                        solid: true);
            }
        }
        for (int i = 0; i < 9; i++)
        {
            float angle = Angle(111 + i * 3, 1000);
            Transform sign = new GameObject("Bridge Exit Chevron " + i).transform;
            sign.SetParent(root, false);
            sign.localPosition = Center(angle) - Normal(angle) *
                (RoadHalfWidth + 2.6f) + Vector3.up * 2.1f;
            sign.localRotation = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Cube, "Chevron Dark Panel", sign,
                Vector3.zero, new Vector3(0.16f, 1.6f, 2.8f),
                Quaternion.identity, chevronBlack);
            for (int stripe = -1; stripe <= 1; stripe += 2)
                AddVisual(PrimitiveType.Cube, "Chevron Pale Stroke", sign,
                    new Vector3(0.1f, 0f, stripe * 0.55f),
                    new Vector3(0.05f, 1.22f, 0.25f),
                    Quaternion.Euler(stripe * 37f, 0f, 0f), chevronWhite);
        }
        BuildBikiniRouteDetails(root, sand, fence, kelp, purple, pink,
            greenSilt, grayStone, cave, caveHighlight);
        // The town appears just before the start/finish in the reference lap,
        // rather than beside the middle cave/bridge section.
        for (int i = 0; i < 6; i++)
        {
            float angle = Angle(820 + i * 27, 1000);
            int side = i % 2 == 0 ? -1 : 1;
            Vector3 point = Center(angle) + Normal(angle) * side * (26f + i % 3 * 2f);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddBikiniMesh("Tapered Undersea Town House", root,
                BikiniTownSpireMesh(), point,
                new Vector3(2.8f, 8f + i % 3 * 2f, 2.8f), along,
                i % 2 == 0 ? house : red);
            AddVisual(PrimitiveType.Sphere, "House Dome", root,
                point + Vector3.up * (8f + i % 3 * 2f),
                new Vector3(2.9f, 1.5f, 2.9f), Quaternion.identity,
                i % 2 == 0 ? red : house);
        }
        BuildBikiniTownLandmarks(root, sand, kelp, purple, pink);
        BuildBikiniAtmosphere(root, flowerBlue, flowerPink);
    }

    private static void BuildBikiniRouteDetails(Transform root, Material sand,
        Material fence, Material kelp, Material purple, Material pink,
        Material greenSilt, Material grayStone, Material cave,
        Material caveHighlight)
    {
        // Short dark overhang behind the start bridge, then a separate rocky
        // passage later. Distinct silhouettes follow the source lap sequence.
        for (int i = 0; i < 5; i++)
        {
            float angle = Angle(135 + i * 10, 1000);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddVisual(PrimitiveType.Sphere, "First Cave Overhang", root,
                Center(angle) + Vector3.up * 13f,
                new Vector3(38f, 8f, 15f), along, cave);
            for (int side = -1; side <= 1; side += 2)
                AddVisual(PrimitiveType.Sphere, "First Cave Shoulder", root,
                    Center(angle) + Normal(angle) * side * (RoadHalfWidth + 10f) + Vector3.up * 4f,
                    new Vector3(14f, 10f, 15f), along, caveHighlight);
        }

        // A continuous uneven reed fence follows the PS1 approach. Each
        // panel is one low-poly mesh rather than dozens of identical posts.
        for (int i = 0; i < 17; i++)
        {
            float angle = Angle(190 + i * 8, 1000);
            Vector3 edge = Center(angle) - Normal(angle) *
                (RoadHalfWidth + 3.2f);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            AddBikiniMesh("Woven Reed Fence Panel", root,
                BikiniFenceMesh(), edge, Vector3.one,
                along, i % 5 == 0 ? kelp : fence);
        }

        // Pale shoulders, long green mound and clustered coral occupy the
        // open section after the cave, visible in both sampled laps.
        for (int i = 0; i < 24; i++)
        {
            float route = 0.55f + i * 0.010f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            int side = i % 3 == 0 ? -1 : 1;
            Vector3 edge = Center(angle) + Normal(angle) * side * (RoadHalfWidth + 8.5f);
            Material bank = route >= 0.62f && route < 0.78f ? greenSilt : sand;
            AddVisual(PrimitiveType.Sphere, "Organic Roadside Berm", root,
                edge + Vector3.up * 0.22f,
                new Vector3(11f, 1.3f + i % 4 * 0.33f, 9f),
                Quaternion.identity, bank);
            if (i % 4 == 0)
            {
                Vector3 sprig = edge + Normal(angle) * side * 3f;
                AddBikiniMesh("Open Seabed Kelp", root, BikiniKelpMesh(),
                    sprig, new Vector3(0.8f, 0.95f, 0.8f),
                    Quaternion.Euler(0f, i * 61f, 0f), kelp,
                    5.8f, i * 0.67f);
                AddBikiniMesh("Open Seabed Coral Fan", root,
                    BikiniCoralFanMesh(), sprig + Normal(angle) * side * 2f,
                    new Vector3(0.9f, 0.8f, 0.9f),
                    Quaternion.LookRotation(-Normal(angle) * side),
                    i % 8 == 0 ? pink : purple);
            }
        }
        Material chalk = MaterialAsset("Bikini Pale Seabed Flecks",
            new Color(0.88f, 0.91f, 0.78f));
        for (int i = 0; i < 35; i++)
        {
            float angle = Angle(555 + i * 6, 1000);
            int side = i % 3 == 0 ? -1 : 1;
            Vector3 point = Center(angle) + Normal(angle) * side *
                (RoadHalfWidth + 5.5f + i % 4 * 1.1f);
            AddBikiniMesh("Flat White Seabed Fleck", root, BikiniDuneMesh(),
                point + Vector3.up * 0.015f,
                new Vector3(0.65f + i % 3 * 0.2f, 0.045f,
                    0.45f + i % 4 * 0.12f),
                Quaternion.Euler(0f, i * 43f, 0f), chalk);
        }
        // A low orange drainage grate accents the green verge in the source.
        float grateAngle = Angle(735, 1000);
        Transform grate = new GameObject("Orange Seabed Grate").transform;
        grate.SetParent(root, false);
        grate.localPosition = Center(grateAngle) + Normal(grateAngle) *
            (RoadHalfWidth + 4.5f) + Vector3.up * 0.06f;
        grate.localRotation = Quaternion.LookRotation(Tangent(grateAngle));
        Material grateOrange = MaterialAsset("Bikini Grate Rust Orange",
            new Color(0.83f, 0.37f, 0.09f));
        Material grateDark = MaterialAsset("Bikini Grate Deep Shadow",
            new Color(0.16f, 0.14f, 0.14f));
        AddVisual(PrimitiveType.Cube, "Grate Dark Inset", grate,
            Vector3.zero, new Vector3(3.8f, 0.035f, 3f),
            Quaternion.identity, grateDark);
        for (int i = 0; i < 7; i++)
            AddVisual(PrimitiveType.Cube, "Rust Grate Rib", grate,
                new Vector3((i - 3) * 0.56f, 0.035f, 0f),
                new Vector3(0.14f, 0.055f, 3f),
                Quaternion.identity, grateOrange);
        for (int side = -1; side <= 1; side += 2)
            AddVisual(PrimitiveType.Cube, "Rust Grate Rim", grate,
                new Vector3(side * 1.92f, 0.035f, 0f),
                new Vector3(0.16f, 0.07f, 3.2f),
                Quaternion.identity, grateOrange);

        // The reference has low rough stone edging and isolated corner
        // hazards, rather than a continuous tall toy-colored guardrail.
        Material yellow = MaterialAsset("Bikini Turn Marker Yellow",
            new Color(0.92f, 0.72f, 0.13f));
        Material black = MaterialAsset("Bikini Turn Marker Black",
            new Color(0.10f, 0.12f, 0.15f));
        for (int i = 0; i < 8; i++)
        {
            float angle = Angle(550 + i * 19, 1000);
            Quaternion along = Quaternion.LookRotation(Tangent(angle));
            Vector3 marker = Center(angle) + Normal(angle) * -1f * 16f;
            AddVisual(PrimitiveType.Cube, "Cave Exit Turn Marker", root,
                marker + Vector3.up * 1.5f,
                new Vector3(0.45f, 3f, 2.8f), along, black);
            AddVisual(PrimitiveType.Cube, "Yellow Diagonal Marker", root,
                marker + Normal(angle) * 0.28f + Vector3.up * 1.5f,
                new Vector3(0.1f, 0.38f, 2.2f),
                along * Quaternion.Euler(0f, 0f, 32f), yellow);
        }
        for (int i = 0; i < 10; i++)
        {
            float angle = Angle(675 + i * 11, 1000);
            Vector3 edge = Center(angle) + Normal(angle) * (RoadHalfWidth + 3.5f);
            AddVisual(PrimitiveType.Sphere, "Low Roadside Stone", root,
                edge + Vector3.up * 0.28f,
                new Vector3(2.0f + i % 3 * 0.4f, 0.6f, 1.5f),
                Quaternion.identity, grayStone);
        }
    }

    private static void BuildBikiniTownLandmarks(Transform root, Material sand,
        Material kelp, Material purple, Material pink)
    {
        // Local longplay 14:58–15:02 (lap 2, just before the line): a broad
        // gray road bends between cream sand banks, a violet rock arch, a
        // massive blue T-shaped porthole building and a tall coral-red tower.
        // These parts sit beyond the physical 14 m road half-width. Their
        // silhouettes are newly constructed; no PS1 pixels are imported.
        Material blueFace = MaterialAsset("Bikini Town Blue Porthole Stucco",
            new Color(0.46f, 0.67f, 1f));
        ApplyAlbedo(blueFace, "UnderseaTownBlueAlbedo_v1.png", Vector2.one);
        Material blueShadow = MaterialAsset("Bikini Town Deep Blue",
            new Color(0.10f, 0.26f, 0.65f));
        Material blueRim = MaterialAsset("Bikini Town Porthole Rim",
            new Color(0.39f, 0.68f, 0.88f));
        Material glass = MaterialAsset("Bikini Town Window Glass",
            new Color(0.13f, 0.34f, 0.63f));
        Material coralRed = MaterialAsset("Bikini Tall Red Tower",
            new Color(0.73f, 0.27f, 0.20f));
        Material towerShade = MaterialAsset("Bikini Tower Warm Shade",
            new Color(0.53f, 0.19f, 0.18f));
        Material baseGray = MaterialAsset("Bikini Tower Sea Gray Base",
            new Color(0.42f, 0.62f, 0.65f));
        Material violetShade = MaterialAsset("Bikini Violet Rock Shade",
            new Color(0.37f, 0.22f, 0.57f));
        Material roadPebble = MaterialAsset("Bikini Road Pebble Inset",
            new Color(0.31f, 0.33f, 0.37f));
        Material skylineBlue = MaterialAsset("Bikini Blue Town Skyline",
            new Color(0.12f, 0.48f, 0.76f));
        Material skylinePurple = MaterialAsset("Bikini Violet Skyline",
            new Color(0.37f, 0.34f, 0.70f));

        // The longplay's town bend has a red-and-cream striped shopfront on
        // the left before the giant blue T building. Stage it as a broad,
        // low landmark so it reads from a moving chase camera.
        BuildBikiniTownStorefront(root, blueRim, glass, blueShadow,
            sand, kelp, purple, pink);

        for (int i = 0; i < 24; i++)
        {
            float route = 0.82f + i * 0.007f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 point = Center(angle) + Normal(angle) * side *
                    (RoadHalfWidth + 5f + i % 3 * 0.75f);
                AddBikiniMesh("Town Rolling Sand Bank", root,
                    BikiniDuneMesh(), point + Vector3.up * 0.015f,
                    new Vector3(7.2f, 1.5f + i % 4 * 0.2f, 7.2f),
                    Quaternion.Euler(0f, i * 29f, 0f), sand);
            }
            if (i % 2 == 0)
            {
                // Very flat marks read as worn road, not raised obstacles.
                Vector3 mark = Center(angle) + Normal(angle) * ((i % 3 - 1) * 3.2f);
                AddVisual(PrimitiveType.Sphere, "Road Pebble Inset", root,
                    mark + Vector3.up * 0.045f,
                    new Vector3(0.8f + i % 3 * 0.24f, 0.018f, 0.55f),
                    Quaternion.identity, roadPebble);
            }
        }

        float archAngle = Angle(855, 1000);
        Transform arch = BikiniTownGroup(root, "Violet Coral Arch", archAngle, -1, 24f);
        AddVisual(PrimitiveType.Capsule, "Violet Arch Front Leg", arch,
            new Vector3(0f, 4.6f, -4f), new Vector3(3.7f, 5.3f, 3.7f),
            Quaternion.Euler(-13f, 0f, 0f), purple);
        AddVisual(PrimitiveType.Capsule, "Violet Arch Rear Leg", arch,
            new Vector3(0f, 4.4f, 4f), new Vector3(3.6f, 5.1f, 3.6f),
            Quaternion.Euler(13f, 0f, 0f), violetShade);
        AddVisual(PrimitiveType.Sphere, "Violet Arch Crown", arch,
            new Vector3(0f, 9.5f, 0f), new Vector3(4.5f, 2.6f, 10f),
            Quaternion.identity, purple);
        for (int i = 0; i < 5; i++)
            AddBikiniMesh("Arch Ribbon Kelp Garden", arch,
                BikiniKelpMesh(),
                new Vector3(1f + i % 2, 0f, (i - 2) * 1.7f),
                new Vector3(0.55f, 0.75f + i % 3 * 0.12f, 0.55f),
                Quaternion.Euler(0f, i * 37f, 0f), kelp,
                4.5f, i * 1.4f);

        float blueAngle = Angle(908, 1000);
        Transform blue = BikiniTownGroup(root, "Blue Porthole Civic Building",
            blueAngle, -1, RoadHalfWidth + 11f);
        AddVisual(PrimitiveType.Capsule, "Blue Civic T Stem", blue,
            new Vector3(0f, 6.3f, 0f), new Vector3(4.8f, 7.5f, 5.3f),
            Quaternion.identity, blueFace);
        AddVisual(PrimitiveType.Capsule, "Blue Civic T Shoulder", blue,
            new Vector3(0f, 12f, 0f), new Vector3(4.6f, 6.5f, 5f),
            Quaternion.Euler(0f, 0f, 90f), blueFace);
        for (int side = -1; side <= 1; side += 2)
        {
            AddVisual(PrimitiveType.Capsule, "Blue Civic T Buttress", blue,
                new Vector3(side * 3.4f, 7.5f, 0f), new Vector3(2f, 5f, 3.8f),
                Quaternion.Euler(0f, 0f, side * 27f), blueShadow);
            AddVisual(PrimitiveType.Sphere, "Blue Civic Roof Lobe", blue,
                new Vector3(side * 5.1f, 13.8f, 0f),
                new Vector3(3.7f, 3.2f, 4.4f), Quaternion.identity, blueFace);
        }
        BikiniTownPorthole(blue, new Vector3(2.6f, 6.0f, -0.8f), true,
            blueRim, glass);
        BikiniTownPorthole(blue, new Vector3(2.6f, 10.2f, 0.8f), true,
            blueRim, glass);

        float redAngle = Angle(934, 1000);
        Transform red = BikiniTownGroup(root, "Tall Coral Red Tower", redAngle, 1,
            RoadHalfWidth + 7f);
        AddVisual(PrimitiveType.Cylinder, "Sea Gray Tower Base", red,
            new Vector3(0f, 2.5f, 0f), new Vector3(5.2f, 2.6f, 5.2f),
            Quaternion.identity, baseGray);
        AddVisual(PrimitiveType.Cylinder, "Tall Coral Red Cylinder", red,
            new Vector3(0f, 11.0f, 0f), new Vector3(5.7f, 7.3f, 5.7f),
            Quaternion.Euler(0f, 0f, -2f), coralRed);
        AddVisual(PrimitiveType.Sphere, "Red Tower Soft Crown", red,
            new Vector3(0f, 18.1f, 0f), new Vector3(5.7f, 2.1f, 5.7f),
            Quaternion.identity, towerShade);
        for (int level = 0; level < 3; level++)
            AddVisual(PrimitiveType.Cylinder, "Tower Aged Horizontal Band", red,
                new Vector3(0f, 6.3f + level * 4.1f, 0f),
                new Vector3(5.85f, 0.11f, 5.85f),
                Quaternion.identity, towerShade);
        AddVisual(PrimitiveType.Cube, "Tower Arched Door Recess", red,
            new Vector3(-2.65f, 1.3f, 0f), new Vector3(0.12f, 2.6f, 1.25f),
            Quaternion.identity, blueShadow);
        AddVisual(PrimitiveType.Sphere, "Tower Arched Door Top", red,
            new Vector3(-2.68f, 2.52f, 0f), new Vector3(0.12f, 0.85f, 1.25f),
            Quaternion.identity, blueShadow);
        BikiniTownPorthole(red, new Vector3(-2.73f, 3.6f, -1.3f), false,
            blueRim, glass);
        BikiniTownPorthole(red, new Vector3(-2.73f, 3.6f, 1.3f), false,
            blueRim, glass);
        AddVisual(PrimitiveType.Capsule, "Tower Vertical Rust Rib", red,
            new Vector3(-2.1f, 10.9f, -1.8f), new Vector3(0.22f, 5.7f, 0.22f),
            Quaternion.identity, towerShade);

        BuildBikiniNeighborhood(root, blueRim, glass, blueShadow);
        BuildBikiniStreetCorridor(root, sand, blueRim, glass, blueShadow);

        // Distant saturated silhouettes make the town read as a place rather
        // than six isolated cylinders, while staying well outside the road.
        for (int i = 0; i < 14; i++)
        {
            float route = 0.80f + i * 0.014f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            int side = i % 2 == 0 ? -1 : 1;
            Vector3 point = Center(angle) + Normal(angle) * side *
                (38f + i % 4 * 4f);
            AddBikiniMesh("Asymmetric Distant Town Spire", root,
                BikiniTownSpireMesh(), point,
                new Vector3(2.5f + i % 3, 16f + i % 4 * 4f,
                    2.5f + i % 2), Quaternion.Euler(0f, i * 37f, 0f),
                i % 3 == 0 ? skylinePurple : skylineBlue);
            if (i % 3 == 0)
                AddVisual(PrimitiveType.Sphere, "Far Town Round Roof", root,
                    point + Vector3.up * (14f + i % 4 * 4f),
                    new Vector3(3f, 2.1f, 3f), Quaternion.identity,
                    i % 2 == 0 ? pink : skylinePurple);
        }
    }

    private static void BuildBikiniStreetCorridor(Transform root, Material sand,
        Material rim, Material glass, Material shadow)
    {
        // The PS1 town road winds between tall, close-set facades and sand
        // walls. Keep the 28 m driveable road and its existing colliders, but
        // fill its skyline with large silhouettes just beyond the low curb.
        // All new pieces are visual-only; gaps preserve the violet arch,
        // blue civic T, and red tower as distinct landmarks.
        Material[] walls =
        {
            MaterialAsset("Bikini Street Ochre", new Color(0.60f, 0.44f, 0.36f)),
            MaterialAsset("Bikini Street Slate Blue", new Color(0.23f, 0.46f, 0.61f)),
            MaterialAsset("Bikini Street Lilac", new Color(0.45f, 0.37f, 0.59f)),
            MaterialAsset("Bikini Street Coral", new Color(0.63f, 0.33f, 0.34f))
        };
        Material trim = MaterialAsset("Bikini Street Cream Trim",
            new Color(0.77f, 0.66f, 0.52f));
        Material duneShade = MaterialAsset("Bikini Street Sand Wall",
            new Color(0.53f, 0.44f, 0.34f));
        ApplyAlbedo(duneShade, "CoastalSandAlbedo_v1.png", Vector2.one);
        for (int i = 0; i < 12; i++)
        {
            float route = 0.78f + i * 0.018f;
            float angle = Angle(Mathf.RoundToInt(route * 1000f), 1000);
            for (int side = -1; side <= 1; side += 2)
            {
                // Sculpted banks occupy the visual gaps between town fronts.
                Vector3 bank = Center(angle) + Normal(angle) * side *
                    (RoadHalfWidth + 6.1f);
                AddBikiniMesh("Town Raised Sand Wall", root, BikiniDuneMesh(),
                    bank, new Vector3(8.0f, 4.2f + i % 3 * 0.8f, 10.0f),
                    Quaternion.LookRotation(Tangent(angle)),
                    i % 3 == 0 ? duneShade : sand);

                bool landmarkGap = (side < 0 && route >= 0.84f && route <= 0.925f) ||
                    (side > 0 && route >= 0.925f && route <= 0.945f);
                if (landmarkGap) continue;
                Transform front = BikiniTownGroup(root,
                    "Near Road Town Facade " + i + " " + side, angle, side,
                    RoadHalfWidth + 8.0f + i % 3 * 0.9f);
                float height = 10.5f + (i * 3 + (side > 0 ? 1 : 0)) % 4 * 2.1f;
                float inward = side < 0 ? 1f : -1f;
                Material paint = walls[(i + (side > 0 ? 2 : 0)) % walls.Length];
                AddBikiniMesh("Tall Curved Town Front", front,
                    BikiniTownSpireMesh(), Vector3.zero,
                    new Vector3(5.2f, height, 6.4f), Quaternion.identity, paint);
                AddVisual(PrimitiveType.Sphere, "Soft Facade Crown", front,
                    new Vector3(0f, height - 0.2f, 0f),
                    new Vector3(5.5f, 1.6f, 6.7f), Quaternion.identity, trim);
                AddVisual(PrimitiveType.Capsule, "Inset Arch Door", front,
                    new Vector3(inward * 2.38f, 1.8f, 0f),
                    new Vector3(0.15f, 2.8f, 1.8f),
                    Quaternion.identity, shadow);
                BikiniTownPorthole(front,
                    new Vector3(inward * 2.42f, height * 0.59f, -2.15f),
                    side < 0, rim, glass);
                BikiniTownPorthole(front,
                    new Vector3(inward * 2.42f, height * 0.59f, 2.15f),
                    side < 0, rim, glass);
            }
        }
    }

    private static void BuildBikiniTownStorefront(Transform root,
        Material portholeRim, Material glass, Material doorShadow,
        Material sand, Material kelp, Material purple, Material pink)
    {
        Material stucco = MaterialAsset("Bikini Storefront Warm Stucco",
            new Color(0.57f, 0.31f, 0.34f));
        ApplyAlbedo(stucco, "UnderseaCoralStoneAlbedo_v1.png", Vector2.one);
        Material trim = MaterialAsset("Bikini Storefront Pale Trim",
            new Color(0.77f, 0.61f, 0.52f));
        Material awningRed = MaterialAsset("Bikini Storefront Awning Red",
            new Color(0.46f, 0.09f, 0.13f));
        Material awningCream = MaterialAsset("Bikini Storefront Awning Cream",
            new Color(0.89f, 0.79f, 0.66f));
        Transform store = BikiniTownGroup(root, "Striped Town Storefront",
            Angle(881, 1000), -1, RoadHalfWidth + 17f);
        // Increase height and canopy width so the shop is visible above the
        // sand bank from the chase camera. The canopy front remains well past
        // the road edge and the whole shop is decorative, without colliders.
        AddBikiniMesh("Rounded Storefront Wall", store,
            BikiniTownSpireMesh(), Vector3.zero,
            new Vector3(6.1f, 12.4f, 6.1f), Quaternion.identity, stucco);
        AddVisual(PrimitiveType.Sphere, "Storefront Soft Roof", store,
            new Vector3(0f, 12.1f, 0f), new Vector3(6.3f, 2.2f, 6.5f),
            Quaternion.identity, trim);
        AddVisual(PrimitiveType.Capsule, "Storefront Shadow Door", store,
            new Vector3(5.25f, 2.2f, 0f),
            new Vector3(0.14f, 3.3f, 2.5f), Quaternion.identity, doorShadow);
        BikiniTownPorthole(store, new Vector3(5.72f, 7.0f, -3.7f), true,
            portholeRim, glass);
        BikiniTownPorthole(store, new Vector3(5.72f, 7.0f, 3.7f), true,
            portholeRim, glass);
        AddVisual(PrimitiveType.Cube, "Storefront Awning Shadow", store,
            new Vector3(6.4f, 6.35f, 0f),
            new Vector3(3.2f, 0.18f, 12.8f),
            Quaternion.Euler(0f, 0f, -11f), doorShadow);
        for (int stripe = 0; stripe < 12; stripe++)
        {
            AddVisual(PrimitiveType.Cube, "Striped Fabric Canopy", store,
                new Vector3(6.4f, 6.52f, (stripe - 5.5f) * 1.06f),
                new Vector3(3.25f, 0.12f, 1.06f),
                Quaternion.Euler(0f, 0f, -11f),
                stripe % 2 == 0 ? awningRed : awningCream);
            AddVisual(PrimitiveType.Sphere, "Awning Scalloped Hem", store,
                new Vector3(7.97f, 5.98f, (stripe - 5.5f) * 1.06f),
                new Vector3(0.26f, 0.39f, 0.98f), Quaternion.identity,
                stripe % 2 == 0 ? awningRed : awningCream);
        }
        AddBikiniMesh("Shop Sand Apron", store, BikiniDuneMesh(),
            new Vector3(3.8f, 0.02f, 0f),
            new Vector3(7.5f, 0.65f, 10f), Quaternion.identity, sand);
        for (int i = 0; i < 5; i++)
        {
            AddBikiniMesh("Shop Kelp Planter", store, BikiniKelpMesh(),
                new Vector3(4.5f + i % 2, 0f, (i - 2) * 2.8f),
                new Vector3(0.55f, 0.72f + i % 2 * 0.18f, 0.55f),
                Quaternion.Euler(0f, i * 47f, 0f), kelp,
                3.4f, i * 0.71f);
        }
        AddBikiniMesh("Shop Coral Fan", store, BikiniCoralFanMesh(),
            new Vector3(5f, 0f, -5.4f), new Vector3(0.88f, 0.9f, 0.88f),
            Quaternion.identity, purple);
        AddBikiniMesh("Shop Coral Fan", store, BikiniCoralFanMesh(),
            new Vector3(5f, 0f, 5.4f), new Vector3(0.75f, 0.75f, 0.75f),
            Quaternion.Euler(0f, 53f, 0f), pink);
    }

    private static void BuildBikiniNeighborhood(Transform root, Material rim,
        Material glass, Material doorShadow)
    {
        // Layer colorful inhabited shapes behind the three large reference
        // landmarks. Their rounded roofs and portholes register at chase-view
        // distance, while their footprints stay well outside the road edge.
        Material[] walls =
        {
            MaterialAsset("Bikini Neighborhood Aqua", new Color(0.23f, 0.66f, 0.70f)),
            MaterialAsset("Bikini Neighborhood Lavender", new Color(0.50f, 0.39f, 0.69f)),
            MaterialAsset("Bikini Neighborhood Coral", new Color(0.79f, 0.43f, 0.32f)),
            MaterialAsset("Bikini Neighborhood Seafoam", new Color(0.49f, 0.70f, 0.53f))
        };
        Material roof = MaterialAsset("Bikini Neighborhood Roof Trim",
            new Color(0.85f, 0.72f, 0.48f));
        int[] routes = { 802, 823, 848, 874, 896, 927, 958 };
        for (int i = 0; i < routes.Length; i++)
        {
            int side = i % 2 == 0 ? 1 : -1;
            float angle = Angle(routes[i], 1000);
            Transform home = BikiniTownGroup(root,
                "Rounded Porthole Neighborhood Home " + i, angle, side,
                RoadHalfWidth + 17f + i % 3 * 3f);
            float height = 8.5f + i % 3 * 2.2f;
            Material wall = walls[i % walls.Length];
            AddBikiniMesh("Curved House Wall", home, BikiniTownSpireMesh(),
                Vector3.zero, new Vector3(3.2f + i % 2 * 0.5f, height, 3.2f),
                Quaternion.Euler(0f, i * 11f, 0f), wall);
            AddVisual(PrimitiveType.Sphere, "Soft House Dome", home,
                new Vector3(0f, height - 0.1f, 0f),
                new Vector3(3.3f, 1.9f, 3.3f), Quaternion.identity,
                i % 2 == 0 ? roof : wall);
            AddVisual(PrimitiveType.Sphere, "House Roof Finial", home,
                new Vector3(0f, height + 1.3f, 0f),
                new Vector3(0.48f, 1.1f, 0.48f), Quaternion.identity, roof);
            float facing = side == -1 ? 1f : -1f;
            AddVisual(PrimitiveType.Capsule, "Arched Shadow Door", home,
                new Vector3(facing * 3.05f, 1.55f, 0f),
                new Vector3(0.12f, 2.3f, 1.35f),
                Quaternion.identity, doorShadow);
            BikiniTownPorthole(home,
                new Vector3(facing * 2.93f, height * 0.58f, -1.2f),
                side == -1, rim, glass);
            if (i % 2 == 0)
                BikiniTownPorthole(home,
                    new Vector3(facing * 2.93f, height * 0.58f, 1.2f),
                    side == -1, rim, glass);
        }
    }

    private static void BuildBikiniAtmosphere(Transform root,
        Material flowerBlue, Material flowerPink)
    {
        // Sparse line-art sea flowers echo the cyan distance in the PS1 lap.
        // They are distant, non-colliding silhouettes rather than billboards
        // copied from a game frame.
        int[] routes = { 42, 165, 286, 560, 682, 815, 951 };
        for (int i = 0; i < routes.Length; i++)
        {
            float angle = Angle(routes[i], 1000);
            int side = i % 2 == 0 ? -1 : 1;
            Vector3 center = Center(angle) + Normal(angle) * side *
                (RoadHalfWidth + 74f) + Vector3.up * (34f + i % 3 * 7f);
            AddBikiniMesh("Distant Undersea Flower Silhouette", root,
                BikiniFlowerMesh(), center,
                Vector3.one * (1.2f + i % 3 * 0.25f),
                Quaternion.LookRotation(-Normal(angle) * side),
                i % 3 == 0 ? flowerPink : flowerBlue,
                2.2f, i * 0.9f);
        }
    }

    private static Transform BikiniTownGroup(Transform parent, string name,
        float angle, int side, float distance)
    {
        Transform group = new GameObject(name).transform;
        group.SetParent(parent, false);
        group.localPosition = Center(angle) + Normal(angle) * side * distance;
        group.localRotation = Quaternion.LookRotation(Tangent(angle));
        return group;
    }

    private static void BikiniTownPorthole(Transform parent, Vector3 localPosition,
        bool facingRight, Material rim, Material glass)
    {
        float sign = facingRight ? 1f : -1f;
        Quaternion facingRoad = Quaternion.Euler(0f, 0f, 90f);
        AddVisual(PrimitiveType.Cylinder, "Town Porthole Outer Ring", parent,
            localPosition, new Vector3(0.82f, 0.12f, 0.82f), facingRoad, rim);
        AddVisual(PrimitiveType.Cylinder, "Town Porthole Blue Glass", parent,
            localPosition + Vector3.right * sign * 0.13f,
            new Vector3(0.56f, 0.08f, 0.56f), facingRoad, glass);
    }

    private static void AddBikiniMesh(string name, Transform parent, Mesh mesh,
        Vector3 position, Vector3 scale, Quaternion rotation, Material material,
        float swayDegrees = 0f, float swayPhase = 0f)
    {
        GameObject part = new GameObject(name);
        part.transform.SetParent(parent);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.transform.localRotation = rotation;
        part.AddComponent<MeshFilter>().sharedMesh = mesh;
        part.AddComponent<MeshRenderer>().sharedMaterial = material;
        part.isStatic = swayDegrees <= 0f;
        if (swayDegrees > 0f)
        {
            BikiniAmbientSway sway = part.AddComponent<BikiniAmbientSway>();
            sway.Degrees = swayDegrees;
            sway.Phase = swayPhase;
            sway.CyclesPerSecond = 0.34f + Mathf.Repeat(swayPhase * 0.13f, 0.18f);
        }
    }

    private static Mesh SaveBikiniMesh(string fileName, Mesh mesh)
    {
        Vector3[] positions = mesh.vertices;
        var uv = new Vector2[positions.Length];
        for (int i = 0; i < positions.Length; i++)
            uv[i] = new Vector2(positions[i].x * 0.15f + positions[i].z * 0.08f,
                positions[i].y * 0.13f + positions[i].z * 0.11f);
        mesh.uv = uv;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        string path = GeneratedFolder + "/" + fileName;
        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (existing != null)
        {
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            return existing;
        }
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static void BikiniQuad(List<Vector3> vertices, List<int> triangles,
        Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int first = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
        vertices.Add(a); vertices.Add(d); vertices.Add(c); vertices.Add(b);
        triangles.Add(first); triangles.Add(first + 1); triangles.Add(first + 2);
        triangles.Add(first); triangles.Add(first + 2); triangles.Add(first + 3);
        triangles.Add(first + 4); triangles.Add(first + 5); triangles.Add(first + 6);
        triangles.Add(first + 4); triangles.Add(first + 6); triangles.Add(first + 7);
    }

    private static Mesh BikiniDuneMesh()
    {
        if (bikiniDuneMesh != null) return bikiniDuneMesh;
        Mesh mesh = new Mesh { name = "Bikini Rolling Sand Bank" };
        const int sides = 14;
        var vertices = new List<Vector3> { new Vector3(-0.08f, 1f, 0.06f) };
        var triangles = new List<int>();
        for (int ring = 0; ring < 2; ring++)
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            float radius = ring == 0 ? 0.24f : 0.52f + 0.035f * Mathf.Sin(i * 4.7f);
            float height = ring == 0 ? 0.67f + 0.10f * Mathf.Sin(i * 2.3f) : 0f;
            vertices.Add(new Vector3(Mathf.Cos(angle) * radius,
                height, Mathf.Sin(angle) * radius));
        }
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            triangles.Add(0); triangles.Add(1 + next); triangles.Add(1 + i);
            triangles.Add(1 + i); triangles.Add(1 + next);
            triangles.Add(1 + sides + i);
            triangles.Add(1 + next); triangles.Add(1 + sides + next);
            triangles.Add(1 + sides + i);
        }
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        bikiniDuneMesh = SaveBikiniMesh("BikiniRollingBank_v1.asset", mesh);
        return bikiniDuneMesh;
    }

    private static Mesh BikiniKelpMesh()
    {
        if (bikiniKelpMesh != null) return bikiniKelpMesh;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int blade = 0; blade < 5; blade++)
        for (int segment = 0; segment < 5; segment++)
        {
            float y0 = segment * 0.86f;
            float y1 = (segment + 1) * 0.86f;
            float baseX = (blade - 2) * 0.38f;
            float phase = blade * 1.31f;
            float x0 = baseX + Mathf.Sin(y0 * 0.73f + phase) * y0 * 0.13f;
            float x1 = baseX + Mathf.Sin(y1 * 0.73f + phase) * y1 * 0.13f;
            float z0 = Mathf.Cos(phase) * 0.28f + y0 * 0.065f;
            float z1 = Mathf.Cos(phase) * 0.28f + y1 * 0.065f;
            float w0 = Mathf.Lerp(0.20f, 0.035f, segment / 5f);
            float w1 = Mathf.Lerp(0.20f, 0.035f, (segment + 1) / 5f);
            BikiniQuad(vertices, triangles,
                new Vector3(x0 - w0, y0, z0), new Vector3(x0 + w0, y0, z0),
                new Vector3(x1 + w1, y1, z1), new Vector3(x1 - w1, y1, z1));
        }
        Mesh mesh = new Mesh { name = "Bikini Ribbon Kelp Cluster" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        bikiniKelpMesh = SaveBikiniMesh("BikiniRibbonKelp_v1.asset", mesh);
        return bikiniKelpMesh;
    }

    private static Mesh BikiniCoralFanMesh()
    {
        if (bikiniCoralFanMesh != null) return bikiniCoralFanMesh;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        BikiniQuad(vertices, triangles,
            new Vector3(-0.2f, 0f, 0f), new Vector3(0.2f, 0f, 0f),
            new Vector3(0.16f, 2f, 0f), new Vector3(-0.16f, 2f, 0f));
        for (int branch = -3; branch <= 3; branch++)
        {
            float startY = 0.8f + Mathf.Abs(branch) * 0.18f;
            float middleX = branch * 0.39f;
            float tipX = branch * 0.74f;
            float tipY = 3.8f - Mathf.Abs(branch) * 0.24f;
            float z = branch % 2 * 0.08f;
            BikiniQuad(vertices, triangles,
                new Vector3(-0.13f, startY, z),
                new Vector3(0.13f, startY, z),
                new Vector3(middleX + 0.10f, 2.5f, z),
                new Vector3(middleX - 0.10f, 2.5f, z));
            BikiniQuad(vertices, triangles,
                new Vector3(middleX - 0.10f, 2.5f, z),
                new Vector3(middleX + 0.10f, 2.5f, z),
                new Vector3(tipX + 0.025f, tipY, z),
                new Vector3(tipX - 0.025f, tipY, z));
        }
        Mesh mesh = new Mesh { name = "Bikini Branching Coral Fan" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        bikiniCoralFanMesh = SaveBikiniMesh("BikiniCoralFan_v1.asset", mesh);
        return bikiniCoralFanMesh;
    }

    private static Mesh BikiniFenceMesh()
    {
        if (bikiniFenceMesh != null) return bikiniFenceMesh;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int reed = 0; reed < 17; reed++)
        {
            float z = -4.1f + reed * 0.51f;
            float height = 5.2f + (reed * 7 % 6) * 0.28f;
            float lean = (reed % 4 - 1.5f) * 0.11f;
            BikiniQuad(vertices, triangles,
                new Vector3(0f, 0f, z - 0.12f),
                new Vector3(0f, 0f, z + 0.12f),
                new Vector3(lean, height, z + 0.07f),
                new Vector3(lean, height, z - 0.07f));
        }
        foreach (float y in new[] { 1.9f, 4.1f })
            BikiniQuad(vertices, triangles,
                new Vector3(0.10f, y, -4.2f),
                new Vector3(0.10f, y + 0.15f, -4.2f),
                new Vector3(0.10f, y + 0.26f, 4.2f),
                new Vector3(0.10f, y + 0.11f, 4.2f));
        Mesh mesh = new Mesh { name = "Bikini Woven Reed Fence" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        bikiniFenceMesh = SaveBikiniMesh("BikiniReedFence_v1.asset", mesh);
        return bikiniFenceMesh;
    }

    private static Mesh BikiniCaveMouthMesh()
    {
        if (bikiniCaveMouthMesh != null) return bikiniCaveMouthMesh;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        const int segments = 16;
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI / segments;
            float b = (i + 1) * Mathf.PI / segments;
            Vector3 innerA = new Vector3(Mathf.Cos(a) * 16.6f,
                Mathf.Sin(a) * 9.7f, 0f);
            Vector3 outerA = new Vector3(Mathf.Cos(a) * 21.4f,
                Mathf.Sin(a) * (13.7f + 0.35f * Mathf.Sin(i * 3f)), 0f);
            Vector3 innerB = new Vector3(Mathf.Cos(b) * 16.6f,
                Mathf.Sin(b) * 9.7f, 0f);
            Vector3 outerB = new Vector3(Mathf.Cos(b) * 21.4f,
                Mathf.Sin(b) * (13.7f + 0.35f * Mathf.Sin((i + 1) * 3f)), 0f);
            BikiniQuad(vertices, triangles, innerA, outerA, outerB, innerB);
        }
        Mesh mesh = new Mesh { name = "Bikini Sculpted Cave Mouth" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        bikiniCaveMouthMesh = SaveBikiniMesh("BikiniCaveMouth_v1.asset", mesh);
        return bikiniCaveMouthMesh;
    }

    private static Mesh BikiniFlowerMesh()
    {
        if (bikiniFlowerMesh != null) return bikiniFlowerMesh;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int petal = 0; petal < 5; petal++)
        {
            float angle = petal * Mathf.PI * 2f / 5f;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 tangent = new Vector2(-direction.y, direction.x);
            Vector2[] outline =
            {
                direction * 0.75f,
                direction * 1.5f + tangent * 1.45f,
                direction * 3.4f + tangent * 1.35f,
                direction * 4.2f,
                direction * 3.4f - tangent * 1.35f,
                direction * 1.5f - tangent * 1.45f,
                direction * 0.75f
            };
            for (int i = 0; i < outline.Length - 1; i++)
            {
                Vector2 edge = (outline[i + 1] - outline[i]).normalized;
                Vector2 normal = new Vector2(-edge.y, edge.x) * 0.12f;
                Vector2 a = outline[i] - normal;
                Vector2 b = outline[i] + normal;
                Vector2 c = outline[i + 1] + normal;
                Vector2 d = outline[i + 1] - normal;
                BikiniQuad(vertices, triangles,
                    new Vector3(a.x, a.y, 0f), new Vector3(b.x, b.y, 0f),
                    new Vector3(c.x, c.y, 0f), new Vector3(d.x, d.y, 0f));
            }
        }
        Mesh mesh = new Mesh { name = "Bikini Sea Flower Outline" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        bikiniFlowerMesh = SaveBikiniMesh("BikiniSeaFlower_v1.asset", mesh);
        return bikiniFlowerMesh;
    }

    private static Mesh BikiniTownSpireMesh()
    {
        if (bikiniTownSpireMesh != null) return bikiniTownSpireMesh;
        const int sides = 10;
        float[] heights = { 0f, 0.36f, 0.76f, 1f };
        float[] radii = { 0.88f, 1f, 0.80f, 0.63f };
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (int ring = 0; ring < heights.Length; ring++)
        for (int i = 0; i < sides; i++)
        {
            float angle = i * Mathf.PI * 2f / sides;
            float radius = radii[ring] *
                (1f + 0.06f * Mathf.Sin(i * 2.8f + ring));
            vertices.Add(new Vector3(Mathf.Cos(angle) * radius,
                heights[ring], Mathf.Sin(angle) * radius));
        }
        for (int ring = 0; ring < heights.Length - 1; ring++)
        for (int i = 0; i < sides; i++)
        {
            int next = (i + 1) % sides;
            int a = ring * sides + i;
            int b = (ring + 1) * sides + i;
            int c = ring * sides + next;
            int d = (ring + 1) * sides + next;
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(b); triangles.Add(d); triangles.Add(c);
        }
        vertices.Add(new Vector3(0f, 1.03f, 0f));
        int crown = vertices.Count - 1;
        for (int i = 0; i < sides; i++)
        {
            triangles.Add((heights.Length - 1) * sides + i);
            triangles.Add(crown);
            triangles.Add((heights.Length - 1) * sides + (i + 1) % sides);
        }
        Mesh mesh = new Mesh { name = "Bikini Tapered Town Spire" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        bikiniTownSpireMesh = SaveBikiniMesh("BikiniTownSpire_v1.asset", mesh);
        return bikiniTownSpireMesh;
    }

    private static void AddVisual(PrimitiveType primitive, string name, Transform parent,
        Vector3 position, Vector3 scale, Quaternion rotation, Material material,
        bool solid = false)
    {
        // Round primitive spheres read as identical beads in the chase view.
        // The sculpted shared mesh varies their outline without adding a
        // collider or changing the road geometry.
        bool organicBikiniRock = buildingTrack == TrackKind.Bikini &&
            primitive == PrimitiveType.Sphere &&
            (name.Contains("Cave") || name.Contains("Coral") ||
             name.Contains("Berm") || name.Contains("Dune") ||
             name.Contains("Arch Crown") || name.Contains("Roadside Stone"));
        GameObject part;
        if (organicBikiniRock)
        {
            part = new GameObject(name);
            part.AddComponent<MeshFilter>().sharedMesh = BikiniOrganicRockMesh();
            part.AddComponent<MeshRenderer>();
        }
        else part = GameObject.CreatePrimitive(primitive);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = position;
        part.transform.localRotation = rotation;
        part.transform.localScale = scale;
        part.GetComponent<MeshRenderer>().sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null && !solid) UnityEngine.Object.DestroyImmediate(collider);
    }

    private static Mesh BikiniOrganicRockMesh()
    {
        if (bikiniOrganicRockMesh != null) return bikiniOrganicRockMesh;
        const string path = GeneratedFolder + "/BikiniOrganicRock_v1.asset";
        bikiniOrganicRockMesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (bikiniOrganicRockMesh != null) return bikiniOrganicRockMesh;

        const int latitude = 14;
        const int longitude = 28;
        var vertices = new Vector3[(latitude + 1) * (longitude + 1)];
        var uv = new Vector2[vertices.Length];
        var triangles = new int[latitude * longitude * 6];
        for (int row = 0; row <= latitude; row++)
        {
            float v = row / (float)latitude;
            float polar = v * Mathf.PI;
            for (int column = 0; column <= longitude; column++)
            {
                float u = column / (float)longitude;
                float azimuth = u * Mathf.PI * 2f;
                Vector3 sphere = new Vector3(
                    Mathf.Sin(polar) * Mathf.Cos(azimuth),
                    Mathf.Cos(polar),
                    Mathf.Sin(polar) * Mathf.Sin(azimuth));
                float radius = 0.48f + Mathf.Sin(polar) * (
                    0.044f * Mathf.Sin(azimuth * 3f + polar * 1.8f) +
                    0.033f * Mathf.Sin(azimuth * 5f - polar * 2.4f) +
                    0.018f * Mathf.Cos(azimuth * 7f + polar * 4.1f));
                int index = row * (longitude + 1) + column;
                vertices[index] = sphere * radius;
                uv[index] = new Vector2(u, v);
            }
        }
        int triangle = 0;
        for (int row = 0; row < latitude; row++)
        for (int column = 0; column < longitude; column++)
        {
            int a = row * (longitude + 1) + column;
            int b = a + longitude + 1;
            triangles[triangle++] = a;
            triangles[triangle++] = a + 1;
            triangles[triangle++] = b;
            triangles[triangle++] = a + 1;
            triangles[triangle++] = b + 1;
            triangles[triangle++] = b;
        }
        bikiniOrganicRockMesh = new Mesh { name = "Bikini Organic Rock" };
        bikiniOrganicRockMesh.vertices = vertices;
        bikiniOrganicRockMesh.uv = uv;
        bikiniOrganicRockMesh.triangles = triangles;
        bikiniOrganicRockMesh.RecalculateNormals();
        bikiniOrganicRockMesh.RecalculateBounds();
        AssetDatabase.CreateAsset(bikiniOrganicRockMesh, path);
        return bikiniOrganicRockMesh;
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

    private static void ApplyAlbedo(Material material, string fileName, Vector2 tiling)
    {
        if (material == null) return;
        string path = "Assets/Game/Art/Textures/" + fileName;
        Texture2D image = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (image == null && File.Exists(path))
        {
            AssetDatabase.ImportAsset(path);
            image = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        if (image == null) return;
        material.mainTexture = image;
        material.mainTextureScale = tiling;
        material.SetFloat("_Glossiness", 0.12f);
        EditorUtility.SetDirty(material);
    }

    private static bool ConfigureTrackSky(TrackKind kind)
    {
        Shader shader = Shader.Find("Skybox/Procedural");
        if (shader == null) return false;
        string path = GeneratedFolder + "/" + kind + "GradientSky.mat";
        Material sky = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (sky == null)
        {
            sky = new Material(shader) { name = kind + " Gradient Sky" };
            AssetDatabase.CreateAsset(sky, path);
        }
        sky.shader = shader;
        sky.SetColor("_SkyTint", kind == TrackKind.Bikini
            ? new Color(0.16f, 0.60f, 0.78f) :
            kind == TrackKind.Dam ? new Color(0.69f, 0.50f, 0.80f) :
            kind == TrackKind.Rancid ? new Color(0.45f, 0.70f, 0.77f) :
            new Color(0.21f, 0.51f, 0.94f));
        sky.SetColor("_GroundColor", kind == TrackKind.Bikini
            ? new Color(0.06f, 0.36f, 0.53f) :
            kind == TrackKind.Dam ? new Color(0.58f, 0.42f, 0.60f) :
            kind == TrackKind.Rancid ? new Color(0.42f, 0.53f, 0.55f) :
            new Color(0.55f, 0.68f, 0.83f));
        sky.SetFloat("_AtmosphereThickness", kind == TrackKind.Bikini ? 0.72f : 1.25f);
        sky.SetFloat("_Exposure", kind == TrackKind.Bikini ? 0.88f : 1.25f);
        sky.SetFloat("_SunSize", 0.02f);
        RenderSettings.skybox = sky;
        EditorUtility.SetDirty(sky);
        return true;
    }

    private static void BuildDistantClouds(TrackKind kind)
    {
        // A few distant, low-poly cloud banks add depth to the chase camera
        // without placing geometry above the drivable road or its pickups.
        if (kind == TrackKind.Bikini) return;
        Transform root = new GameObject("Distant Sky Layers").transform;
        Material cloud = MaterialAsset(kind == TrackKind.Dam
            ? "Dam Mauve Cloud" : "Coastal Soft Cloud", kind == TrackKind.Dam
            ? new Color(0.87f, 0.76f, 0.84f) : new Color(0.94f, 0.96f, 0.93f));
        for (int cluster = 0; cluster < 12; cluster++)
        {
            float angle = cluster * Mathf.PI * 2f / 12f + 0.13f;
            Vector3 center = new Vector3(Mathf.Cos(angle) * 190f,
                25f + cluster % 4 * 4f, Mathf.Sin(angle) * 190f);
            for (int puff = 0; puff < 3; puff++)
                AddVisual(PrimitiveType.Sphere, "Soft Cloud Puff", root,
                    center + new Vector3((puff - 1) * 8f,
                        puff == 1 ? 1.4f : -0.8f, (puff % 2) * 2f),
                    new Vector3(puff == 1 ? 13f : 9f,
                        2.8f + cluster % 2, 4.5f), Quaternion.identity, cloud);
        }
    }

    private static float Angle(int index, int count) => -Mathf.PI / 2f + index * Mathf.PI * 2f / count;

    private static float RoadElevation(float route)
    {
        // Two launch lips and two shallow bumps per course. The short descent
        // after each lip lets a gravity-driven kart leave the road briefly.
        float offset = buildingTrack switch
        {
            TrackKind.Dam => 0.025f,
            TrackKind.Rancid => 0.05f,
            TrackKind.Bikini => 0.075f,
            _ => 0f
        };
        return RampProfile(route, 0.20f + offset, 1.7f) +
            RampProfile(route, 0.58f + offset, 1.45f) +
            BumpProfile(route, 0.36f + offset) +
            BumpProfile(route, 0.78f + offset);
    }

    private static float RampProfile(float route, float start, float height)
    {
        float rise = Mathf.Clamp01((route - start) / 0.018f);
        float descent = 1f - Mathf.Clamp01((route - start - 0.018f) / 0.007f);
        return Mathf.Min(rise, descent) * height;
    }

    private static float BumpProfile(float route, float start)
    {
        float t = (route - start) / 0.024f;
        return t > 0f && t < 1f ? Mathf.Sin(t * Mathf.PI) * 0.42f : 0f;
    }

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
        // The old interpolating Catmull-Rom curve made turns tighter than the
        // road half-width, folding inner road edges into triangular obstacles.
        // A cubic B-spline rounds those corners while retaining each course's
        // overall route and broad 28 m driving corridor.
        Vector3 point = (1.65f / 6f) *
            ((p0 + 4f * p1 + p2) +
             (-3f * p0 + 3f * p2) * t +
             (3f * p0 - 6f * p1 + 3f * p2) * t * t +
             (-p0 + 3f * p1 - 3f * p2 + p3) * t * t * t);
        return new Vector3(point.x, point.y + RoadElevation(route), -point.z);
    }

    private static Vector3 Tangent(float angle) =>
        (Center(angle + 0.002f) - Center(angle - 0.002f)).normalized;
    private static Vector3 Normal(float angle) => Vector3.Cross(Vector3.up, Tangent(angle)).normalized;
}
