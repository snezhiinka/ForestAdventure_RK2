using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;
using UnityEngine;

// RK2: one-click Android builds (Tools > Magic Forest).
// The result is written to Builds/ (ignored by git) and to Temp/RK2Build.txt.
public static class AndroidBuildRK2
{
    const string Folder = "Builds";

    [MenuItem("Tools/Magic Forest/Build Android/1. Test APK")]
    public static void BuildTestApk()
    {
        Build(false, false, "MagicForest_" + PlayerSettings.bundleVersion + "_test.apk");
    }

    // for the Profiler proof (GC Alloc): Development Build + profiler connection
    [MenuItem("Tools/Magic Forest/Build Android/2. Development APK (Profiler)")]
    public static void BuildProfilerApk()
    {
        Build(false, true, "MagicForest_" + PlayerSettings.bundleVersion + "_dev.apk");
    }

    // for Google Play: needs YOUR keystore in Player Settings > Publishing Settings
    [MenuItem("Tools/Magic Forest/Build Android/3. Signed AAB (Google Play)")]
    public static void BuildAab()
    {
        if (!PlayerSettings.Android.useCustomKeystore ||
            string.IsNullOrEmpty(PlayerSettings.Android.keystoreName))
        {
            Report("FAILED: choose your keystore first " +
                   "(Player Settings > Publishing Settings).");
            return;
        }

        Build(true, false, "MagicForest_" + PlayerSettings.bundleVersion +
                           "_" + PlayerSettings.Android.bundleVersionCode + ".aab");
    }

    static void Build(bool appBundle, bool development, string fileName)
    {
        // Build only after the scripts were compiled for Android:
        // the Google Ads plugin adds the AdMob App ID to the manifest only
        // under UNITY_ANDROID. Without it the app closes at start.
        // Unity 6: the active Build Profile decides the platform
        // (it was iOS, so a simple switch went back to iOS).
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            BuildProfile android = AssetDatabase.LoadAssetAtPath<BuildProfile>(
                "Assets/Settings/Build Profiles/Android\u2122.asset");

            if (android != null)
                BuildProfile.SetActiveBuildProfile(android);
            else
                EditorUserBuildSettings.SwitchActiveBuildTarget(
                    BuildTargetGroup.Android, BuildTarget.Android);

            Report("NOT BUILT: switched to Android. Wait for the scripts " +
                   "to reload, then run the build again.");
            return;
        }

        UseNewInputSystemOnly();

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        Directory.CreateDirectory(Folder);

        bool oldBundle = EditorUserBuildSettings.buildAppBundle;
        EditorUserBuildSettings.buildAppBundle = appBundle;

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = Path.Combine(Folder, fileName),
            target = BuildTarget.Android,
            options = development
                ? BuildOptions.Development | BuildOptions.ConnectWithProfiler
                : BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        EditorUserBuildSettings.buildAppBundle = oldBundle;

        BuildSummary s = report.summary;
        string text = s.result + " | " + options.locationPathName +
                      " | " + (s.totalSize / (1024f * 1024f)).ToString("0.0") +
                      " MB | " + s.totalTime.TotalMinutes.ToString("0.0") +
                      " min | errors: " + s.totalErrors +
                      " | scenes: " + string.Join(", ", scenes);
        Report(text);
    }

    // Unity 6.6 does not build Android with Active Input Handling = "Both".
    // The game (Player2D, EventSystem) uses the new Input System only;
    // the old Input class is only in practice scenes that are not in the build.
    static void UseNewInputSystemOnly()
    {
        Object settings = AssetDatabase.LoadAllAssetsAtPath(
            "ProjectSettings/ProjectSettings.asset")[0];
        SerializedObject so = new SerializedObject(settings);
        SerializedProperty handler = so.FindProperty("activeInputHandler");

        if (handler != null && handler.intValue != 1)
        {
            handler.intValue = 1;   // 0 = old, 1 = new Input System, 2 = both
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            Debug.Log("RK2 BUILD: Active Input Handling set to Input System (new)");
        }
    }

    static void Report(string text)
    {
        Debug.Log("RK2 BUILD: " + text);
        File.WriteAllText("Temp/RK2Build.txt", text);
    }
}
