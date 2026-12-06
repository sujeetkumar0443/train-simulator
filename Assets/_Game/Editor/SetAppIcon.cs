using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Menu: Train Simulator > Set App Icon
// Uses Assets/UIAssets/Store/app_icon.png as the default icon and for every Android icon slot.
public static class SetAppIcon
{
    const string Path = "Assets/UIAssets/Store/app_icon.png";

    [MenuItem("Train Simulator/Set App Icon")]
    public static void Run()
    {
        if (!System.IO.File.Exists(Path)) { EditorUtility.DisplayDialog("App icon", "Missing " + Path, "OK"); return; }
        AssetDatabase.ImportAsset(Path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(Path) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Default;
            ti.mipmapEnabled = false;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.maxTextureSize = 1024;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        if (tex == null) { EditorUtility.DisplayDialog("App icon", "Could not load the icon texture.", "OK"); return; }
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { tex }, IconKind.Application);
        var android = NamedBuildTarget.Android;
        int n = PlayerSettings.GetIcons(android, IconKind.Application).Length;
        if (n > 0)
        {
            var arr = new Texture2D[n];
            for (int i = 0; i < n; i++) arr[i] = tex;
            PlayerSettings.SetIcons(android, arr, IconKind.Application);
        }
        AssetDatabase.SaveAssets();
        FinishAll.Info("App icon", "App icon set (default + " + n + " Android slots).\nCheck Project Settings > Player > Icon.", "OK");
    }
}
