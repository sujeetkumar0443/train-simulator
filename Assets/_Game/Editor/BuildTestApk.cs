using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Menu: Train Simulator > Build Test APK
// Builds a debug-signed APK of the scenes in Build Settings into <project>/Builds/TrainSim_test.apk
public static class BuildTestApk
{
    [MenuItem("Train Simulator/Build Test APK")]
    public static void Build()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0) { EditorUtility.DisplayDialog("Test APK", "No scenes enabled in Build Settings.", "OK"); return; }

        // landscape only (the whole UI is designed for landscape)
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        EditorUserBuildSettings.buildAppBundle = false;       // APK for testing, not AAB
        EditorUserBuildSettings.development = false;
        PlayerSettings.Android.useCustomKeystore = false;     // debug keystore is fine for testing

        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds"));
        Directory.CreateDirectory(dir);
        string apk = Path.Combine(dir, "TrainSim_test.apk");

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

        var opts = new BuildPlayerOptions { scenes = scenes, locationPathName = apk, target = BuildTarget.Android, options = BuildOptions.None };
        var report = BuildPipeline.BuildPlayer(opts);
        var sum = report.summary;
        if (sum.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            EditorUtility.RevealInFinder(apk);
            EditorUtility.DisplayDialog("Test APK", "Build finished (" + (sum.totalSize / (1024 * 1024)) + " MB):\n" + apk, "OK");
        }
        else
            EditorUtility.DisplayDialog("Test APK", "Build failed (" + sum.totalErrors + " errors). Check the Console.", "OK");
    }
}
