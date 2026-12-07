using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Tools > Themes > Add Passenger Clothes (All Levels): recolors clothes (not skin/greys) per level and adds the swaps to Theme_L0..L4.
public static class BuildPassengerThemes
{
    static readonly float[] HueShift = { 0.55f, 0.30f, 0.65f, 0.10f, 0.80f };

    [MenuItem("Tools/Themes/Add Passenger Clothes (All Levels)")]
    static void Run()
    {
        var mats = new List<Material>();
        foreach (var g in AssetDatabase.FindAssets("t:Material Character_Diffuse"))
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            if (p.StartsWith("Assets/_Game/Themes")) continue;
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m != null && m.name.StartsWith("Character_Diffuse") && m.mainTexture != null) mats.Add(m);
        }

        int added = 0;
        for (int lv = 0; lv < 5; lv++)
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeData>($"Assets/_Game/Resources/Themes/Theme_L{lv}.asset");
            if (theme == null) { Debug.LogWarning($"[Clothes] Theme_L{lv} missing, build it first"); continue; }
            theme.pairs.RemoveAll(x => x.from != null && x.from.name.StartsWith("Character_Diffuse"));
            string dir = $"Assets/_Game/Themes/L{lv}/Chars";
            Directory.CreateDirectory(dir);
            var texCache = new Dictionary<Texture, Texture2D>();
            foreach (var src in mats)
            {
                var tex = src.mainTexture;
                if (!texCache.TryGetValue(tex, out var shifted))
                {
                    shifted = Shift(tex, HueShift[lv], $"{dir}/{tex.name}_L{lv}.png");
                    texCache[tex] = shifted;
                }
                var c = new Material(src) { name = src.name + "_L" + lv };
                c.mainTexture = shifted;
                AssetDatabase.CreateAsset(c, $"{dir}/{c.name}.mat");
                theme.pairs.Add(new ThemeData.Pair { from = src, to = c });
                added++;
            }
            EditorUtility.SetDirty(theme);
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[Clothes] added {added} character swaps from {mats.Count} materials.");
    }

    static Texture2D Shift(Texture tex, float shift, string path)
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
            Color col = px[i];
            Color.RGBToHSV(col, out float h, out float s, out float v);
            bool skin = h < 0.11f && s < 0.65f;
            if (s < 0.15f || v < 0.12f || skin) continue;
            h = Mathf.Repeat(h + shift, 1f);
            var o = Color.HSVToRGB(h, s, v); o.a = px[i].a / 255f;
            px[i] = o;
        }
        t2.SetPixels32(px);
        File.WriteAllBytes(path, t2.EncodeToPNG());
        Object.DestroyImmediate(t2);
        AssetDatabase.ImportAsset(path);
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null) { imp.maxTextureSize = 512; imp.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
