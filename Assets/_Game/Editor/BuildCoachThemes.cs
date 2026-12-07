using System.IO;
using UnityEditor;
using UnityEngine;

// Tools > Themes > Add Coach Colors (All Levels): recolors the metro coach exterior per level (doors/animations untouched).
public static class BuildCoachThemes
{
    static readonly float[] HueShift = { 0.00f, 0.08f, 0.60f, 0.92f, 0.45f };
    static readonly float[] SatMul   = { 1.0f, 0.9f, 1.0f, 1.0f, 0.9f };

    [MenuItem("Tools/Themes/Add Coach Colors (All Levels)")]
    static void Run()
    {
        Material src = null;
        foreach (var g in AssetDatabase.FindAssets("t:Material TrainMetro_London_Exterior_D"))
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m != null && m.name == "TrainMetro_London_Exterior_D" && !p.StartsWith("Assets/_Game/Themes")) { src = m; break; }
        }
        if (src == null || src.mainTexture == null) { Debug.LogWarning("[Coach] exterior material not found"); return; }

        for (int lv = 0; lv < 5; lv++)
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeData>($"Assets/_Game/Resources/Themes/Theme_L{lv}.asset");
            if (theme == null) continue;
            theme.pairs.RemoveAll(x => x.from == src);
            string dir = $"Assets/_Game/Themes/L{lv}/Coach";
            Directory.CreateDirectory(dir);
            string png = $"{dir}/Exterior_L{lv}.png";
            var tex = Shift(src.mainTexture, HueShift[lv], SatMul[lv], png);
            var c = new Material(src) { name = src.name + "_L" + lv };
            c.mainTexture = tex;
            AssetDatabase.CreateAsset(c, $"{dir}/{c.name}.mat");
            theme.pairs.Add(new ThemeData.Pair { from = src, to = c });
            EditorUtility.SetDirty(theme);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[Coach] coach exterior themed for levels 0-4.");
    }

    static Texture2D Shift(Texture tex, float shift, float sat, string path)
    {
        var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(tex, rt);
        var prev = RenderTexture.active; RenderTexture.active = rt;
        var t2 = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
        t2.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0); t2.Apply();
        RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
        var px = t2.GetPixels32();
        for (int i = 0; i < px.Length; i++)
        {
            Color.RGBToHSV(px[i], out float h, out float s, out float v);
            if (s < 0.12f) continue;
            var o = Color.HSVToRGB(Mathf.Repeat(h + shift, 1f), Mathf.Clamp01(s * sat), v); o.a = px[i].a / 255f;
            px[i] = o;
        }
        t2.SetPixels32(px);
        File.WriteAllBytes(path, t2.EncodeToPNG());
        Object.DestroyImmediate(t2);
        AssetDatabase.ImportAsset(path);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null) { imp.maxTextureSize = 1024; imp.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
