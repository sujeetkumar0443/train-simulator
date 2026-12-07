using System.IO;
using UnityEditor;
using UnityEngine;

// Tools > Themes > Build Level N. Clones materials into Themes/L{n} and writes Resources/Themes/Theme_L{n}.asset.
public static class BuildThemes
{
    struct Cfg
    {
        public Color floor, pavement, stall, building, container;
        public string loco;
    }

    [MenuItem("Tools/Themes/Build Level 0 (Modern City)")] static void L0() => Build(0, new Cfg {
        floor = new Color(0.80f, 0.83f, 0.88f), pavement = new Color(0.66f, 0.70f, 0.76f),
        stall = new Color(0.55f, 0.65f, 0.80f), building = new Color(0.85f, 0.90f, 1f),
        container = new Color(0.62f, 0.68f, 0.78f), loco = "Loco_red.png" });

    [MenuItem("Tools/Themes/Build Level 1 (Modern City)")] static void L1() => Build(1, new Cfg {
        floor = new Color(0.72f, 0.76f, 0.82f), pavement = new Color(0.60f, 0.64f, 0.70f),
        stall = new Color(0.45f, 0.62f, 0.78f), building = new Color(0.80f, 0.86f, 0.95f),
        container = new Color(0.70f, 0.75f, 0.85f), loco = "Loco_white.png" });

    [MenuItem("Tools/Themes/Build Level 2 (Modern City)")] static void L2() => Build(2, new Cfg {
        floor = new Color(0.78f, 0.80f, 0.84f), pavement = new Color(0.64f, 0.67f, 0.72f),
        stall = new Color(0.40f, 0.52f, 0.72f), building = new Color(0.88f, 0.90f, 0.96f),
        container = new Color(0.60f, 0.66f, 0.80f), loco = "Loco_navy.png" });

    [MenuItem("Tools/Themes/Build Level 3 (Modern City)")] static void L3() => Build(3, new Cfg {
        floor = new Color(0.86f, 0.82f, 0.80f), pavement = new Color(0.72f, 0.67f, 0.65f),
        stall = new Color(0.75f, 0.50f, 0.50f), building = new Color(1f, 0.92f, 0.88f),
        container = new Color(0.78f, 0.70f, 0.68f), loco = "Loco_red.png" });

    [MenuItem("Tools/Themes/Build Level 4 (Modern City)")] static void L4() => Build(4, new Cfg {
        floor = new Color(0.60f, 0.64f, 0.72f), pavement = new Color(0.48f, 0.52f, 0.60f),
        stall = new Color(0.35f, 0.45f, 0.65f), building = new Color(0.68f, 0.74f, 0.88f),
        container = new Color(0.55f, 0.60f, 0.72f), loco = "Loco_white.png" });

    [MenuItem("Tools/Themes/Build Levels 2-4")] static void L234() { L2(); L3(); L4(); }

    static void Build(int level, Cfg c)
    {
        string root = $"Assets/_Game/Themes/L{level}";
        Directory.CreateDirectory(root + "/Textures");
        Directory.CreateDirectory("Assets/_Game/Resources/Themes");
        AssetDatabase.Refresh();

        var theme = ScriptableObject.CreateInstance<ThemeData>();
        int n = 0, miss = 0;
        n += Tint(theme, root, level, "TexturesCom_FloorsRegular0299_1_seamless_S (1)", c.floor, ref miss);
        n += Tint(theme, root, level, "TexturesCom_Pavement_ConcreteSquare2_512_albedo", c.pavement, ref miss);
        foreach (var k in new[] { "stall 1", "stall 2", "stall 3", "stall 4" }) n += Tint(theme, root, level, k, c.stall, ref miss);
        foreach (var b in new[] { "3RD 6 BUILDINGS", "2nd 4 buildings", "FIRST 4 BUILDINGS", "apartmentF_tex", "village house pack" }) n += Tint(theme, root, level, b, c.building, ref miss);
        n += Tint(theme, root, level, "Container_Green_12_19", c.container, ref miss);
        n += Retex(theme, root, level, "Locomotive_01_Blue", c.loco, ref miss);

        AssetDatabase.CreateAsset(theme, $"Assets/_Game/Resources/Themes/Theme_L{level}.asset");
        AssetDatabase.SaveAssets();
        Debug.Log($"[Theme L{level}] built {n} swaps, {miss} not found.");
    }

    static Material Find(string name)
    {
        foreach (var g in AssetDatabase.FindAssets("t:Material " + name))
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m != null && m.name == name && !p.StartsWith("Assets/_Game/Themes")) return m;
        }
        return null;
    }

    static Material Clone(Material src, string root, int level)
    {
        var c = new Material(src) { name = src.name + "_L" + level };
        AssetDatabase.CreateAsset(c, $"{root}/{c.name}.mat");
        return c;
    }

    static int Tint(ThemeData t, string root, int level, string name, Color tint, ref int miss)
    {
        var src = Find(name);
        if (src == null) { miss++; Debug.LogWarning("[Theme] missing " + name); return 0; }
        var c = Clone(src, root, level);
        c.color = src.HasProperty("_Color") ? src.color * tint : tint;
        t.pairs.Add(new ThemeData.Pair { from = src, to = c });
        return 1;
    }

    static int Retex(ThemeData t, string root, int level, string name, string tex, ref int miss)
    {
        var src = Find(name);
        string path = "Assets/_Game/Themes/L0/Textures/" + tex; // shared texture folder
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null && imp.maxTextureSize != 1024) { imp.maxTextureSize = 1024; imp.textureCompression = TextureImporterCompression.Compressed; imp.SaveAndReimport(); }
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (src == null || texture == null) { miss++; Debug.LogWarning("[Theme] missing " + name + " / " + path); return 0; }
        var c = Clone(src, root, level);
        c.mainTexture = texture;
        t.pairs.Add(new ThemeData.Pair { from = src, to = c });
        return 1;
    }
}
