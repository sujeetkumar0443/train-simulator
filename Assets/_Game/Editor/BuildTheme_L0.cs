using System.IO;
using UnityEditor;
using UnityEngine;

// Tools > Themes > Build Level 0 (Modern City). Clones materials into Themes/L0 and writes Resources/Themes/Theme_L0.asset.
public static class BuildTheme_L0
{
    const string Root = "Assets/_Game/Themes/L0";
    const string TexDir = Root + "/Textures";

    [MenuItem("Tools/Themes/Build Level 0 (Modern City)")]
    static void Build()
    {
        Directory.CreateDirectory(TexDir);
        Directory.CreateDirectory("Assets/_Game/Resources/Themes");
        AssetDatabase.Refresh();

        var theme = ScriptableObject.CreateInstance<ThemeData>();
        int n = 0, miss = 0;

        // Platform / ground: cool grey concrete
        n += Tint(theme, "TexturesCom_FloorsRegular0299_1_seamless_S (1)", new Color(0.80f, 0.83f, 0.88f), ref miss);
        n += Tint(theme, "TexturesCom_Pavement_ConcreteSquare2_512_albedo", new Color(0.66f, 0.70f, 0.76f), ref miss);
        // Kiosks: blue-grey
        foreach (var k in new[] { "stall 1", "stall 2", "stall 3", "stall 4" })
            n += Tint(theme, k, new Color(0.55f, 0.65f, 0.80f), ref miss);
        // Buildings: pale cool tint
        foreach (var b in new[] { "3RD 6 BUILDINGS", "2nd 4 buildings", "FIRST 4 BUILDINGS", "apartmentF_tex", "village house pack" })
            n += Tint(theme, b, new Color(0.85f, 0.90f, 1.0f), ref miss);
        // Locomotive: red body (texture swap)
        n += Retex(theme, "Locomotive_01_Blue", "Loco_red.png", ref miss);
        // Wagons / containers: neutral palette
        n += Tint(theme, "Container_Green_12_19", new Color(0.62f, 0.68f, 0.78f), ref miss);

        AssetDatabase.CreateAsset(theme, "Assets/_Game/Resources/Themes/Theme_L0.asset");
        AssetDatabase.SaveAssets();
        Debug.Log($"[Theme L0] built {n} material swaps, {miss} not found. Play Level 0 to check.");
    }

    static Material Find(string name)
    {
        foreach (var g in AssetDatabase.FindAssets("t:Material " + name))
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
            if (m != null && m.name == name && !AssetDatabase.GetAssetPath(m).StartsWith(Root)) return m;
        }
        return null;
    }

    static Material Clone(Material src, string suffix)
    {
        var c = new Material(src) { name = src.name + suffix };
        string safe = c.name.Replace("/", "_").Replace(":", "_");
        AssetDatabase.CreateAsset(c, $"{Root}/{safe}.mat");
        return c;
    }

    static int Tint(ThemeData t, string name, Color tint, ref int miss)
    {
        var src = Find(name);
        if (src == null) { miss++; Debug.LogWarning("[Theme L0] missing " + name); return 0; }
        var c = Clone(src, "_L0");
        c.color = src.HasProperty("_Color") ? src.color * tint : tint;
        t.pairs.Add(new ThemeData.Pair { from = src, to = c });
        return 1;
    }

    static int Retex(ThemeData t, string name, string tex, ref int miss)
    {
        var src = Find(name);
        if (src == null) { miss++; Debug.LogWarning("[Theme L0] missing " + name); return 0; }
        string path = TexDir + "/" + tex;
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null) { imp.maxTextureSize = 1024; imp.textureCompression = TextureImporterCompression.Compressed; imp.SaveAndReimport(); }
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (texture == null) { miss++; Debug.LogWarning("[Theme L0] missing texture " + path); return 0; }
        var c = Clone(src, "_L0");
        c.mainTexture = texture;
        t.pairs.Add(new ThemeData.Pair { from = src, to = c });
        return 1;
    }
}
