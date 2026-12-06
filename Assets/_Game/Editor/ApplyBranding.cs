#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Tools > Apply Branding (Release)
public static class ApplyBranding
{
    const string Company = "Water Sort Puzzles";
    const string Product = "Train Simulator 3d";
    const string Package = "trainsimulator.simulatorgames.traingames";

    [MenuItem("Tools/Apply Branding (Release)")]
    public static void Run()
    {
        PlayerSettings.companyName = Company;
        PlayerSettings.productName = Product;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, Package);
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        EditorUserBuildSettings.buildAppBundle = true;
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        AssetDatabase.SaveAssets();
        Debug.Log("[Branding] " + Company + " / " + Product + " / " + Package + " v1.0 (code 1), AAB on.");
    }
}
#endif
