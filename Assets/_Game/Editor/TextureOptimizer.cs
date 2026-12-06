#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Tools > Optimize Textures (Android): ASTC compression + max sizes for UI textures only.
// Only changes the Android override in each texture's import settings.
public static class TextureOptimizer
{
    static readonly string[] Folders = { "Assets/UIAssets", "Assets/Resources" };

    [MenuItem("Tools/Optimize Textures (Android)")]
    public static void Run()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", Folders);
        int changed = 0;
        try
        {
            AssetDatabase.StartAssetEditing();
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp == null) continue;
                if (imp.textureType == TextureImporterType.Cursor || imp.textureType == TextureImporterType.Lightmap) continue;

                string lower = path.ToLowerInvariant();
                bool isUi = lower.StartsWith("assets/uiassets") || lower.StartsWith("assets/resources");
                bool isBackground = lower.Contains("_bg") || lower.Contains("backdrop") || lower.Contains("splash");
                int maxSize = isUi ? (isBackground ? 2048 : 1024) : 2048;
                bool normal = imp.textureType == TextureImporterType.NormalMap;

                var s = imp.GetPlatformTextureSettings("Android");
                var wanted = normal ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;
                if (s.overridden && s.format == wanted && s.maxTextureSize == maxSize) continue;

                s.overridden = true;
                s.maxTextureSize = maxSize;
                s.format = wanted;
                s.textureCompression = TextureImporterCompression.Compressed;
                imp.SetPlatformTextureSettings(s);
                if (isUi && imp.textureType == TextureImporterType.Sprite) imp.mipmapEnabled = false;
                imp.SaveAndReimport();
                changed++;
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.SaveAssets();
        Debug.Log("[TextureOptimizer] Updated " + changed + " of " + guids.Length + " textures.");
    }
}
#endif
