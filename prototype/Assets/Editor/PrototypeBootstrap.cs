using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrototypeBootstrap
{
    private const string ScenePath = "Assets/Scenes/Prototype.unity";

    [MenuItem("Nicktoons Prototype/Prepare Blank Scene")]
    public static void PrepareBlankScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        camera.backgroundColor = new Color(0.38f, 0.65f, 0.93f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.transform.SetPositionAndRotation(
            new Vector3(0f, 5f, -10f),
            Quaternion.Euler(22f, 0f, 0f));

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightObject.transform.rotation = Quaternion.Euler(45f, -35f, 0f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Graybox Ground";
        ground.transform.localScale = new Vector3(4f, 1f, 4f);

        GameObject kart = GameObject.CreatePrimitive(PrimitiveType.Cube);
        kart.name = "Placeholder Kart";
        kart.transform.position = new Vector3(0f, 0.5f, 0f);
        kart.transform.localScale = new Vector3(1.4f, 1f, 2.2f);

        if (!EditorSceneManager.SaveScene(scene, ScenePath))
            throw new IOException("Could not save the prototype scene.");

        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Blank prototype scene created and added to Build Settings.");
    }

    [MenuItem("Nicktoons Prototype/Export iOS Xcode Project")]
    public static void ExportIosProject()
    {
        if (!File.Exists(ScenePath))
            PrepareBlankScene();

        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.alishanpremani.kartprototype2026");
        PlayerSettings.iOS.targetOSVersionString = "16.0";
        PlayerSettings.iOS.appleEnableAutomaticSigning = true;
        PlayerSettings.iOS.appleDeveloperTeamID = "MG7Q4BWKS5";
        Directory.CreateDirectory("Builds");
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Builds/iOS",
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        BuildReportGuard(BuildPipeline.BuildPlayer(options));
        DisableXcodeScriptSandboxing();
    }

    [MenuItem("Nicktoons Prototype/Prepare and Export iOS")]
    public static void PrepareAndExportIos()
    {
        PrepareBlankScene();
        ExportIosProject();
    }

    private static void BuildReportGuard(UnityEditor.Build.Reporting.BuildReport report)
    {
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("iOS export failed. Check the Unity Console for details.");
        Debug.Log("iOS Xcode project exported to Builds/iOS.");
    }

    private static void DisableXcodeScriptSandboxing()
    {
        // Unity's generated IL2CPP build phase accesses files Xcode does not declare
        // as script inputs and outputs. Xcode's user script sandbox blocks that phase.
        string projectFile = "Builds/iOS/Unity-iPhone.xcodeproj/project.pbxproj";
        string project = File.ReadAllText(projectFile);
        project = project.Replace(
            "ENABLE_USER_SCRIPT_SANDBOXING = YES;",
            "ENABLE_USER_SCRIPT_SANDBOXING = NO;");
        // Xcode's module verifier rejects several headers in Unity's generated framework.
        project = project.Replace(
            "ENABLE_MODULE_VERIFIER = YES;",
            "ENABLE_MODULE_VERIFIER = NO;");
        File.WriteAllText(projectFile, project);
    }
}
