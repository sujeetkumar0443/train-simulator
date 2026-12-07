using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tools > Profile > Apply New Flags: puts Assets/_Game/UI/Profile/flag_0..7 on the country picker and every flag display.
public static class ApplyProfileArt
{
    const string Dir = "Assets/_Game/UI/Profile/";
    static readonly string[] Flags = { "flag_0_usa", "flag_1_uk", "flag_2_canada", "flag_3_australia", "flag_4_germany", "flag_5_france", "flag_6_italy", "flag_7_japan" };

    [MenuItem("Tools/Profile/Apply New Avatars")]
    static void ApplyAvatars()
    {
        var sprites = new Sprite[8];
        for (int i = 0; i < 8; i++)
        {
            string path = Dir + "avatar_" + i + ".png";
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) { Debug.LogError("Missing " + path); return; }
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.maxTextureSize = 512; ti.SaveAndReimport();
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ProfileData pd = null;
        foreach (var bs in EditorBuildSettings.scenes)
        {
            if (string.IsNullOrEmpty(bs.path)) continue;
            EditorSceneManager.OpenScene(bs.path);
            pd = Object.FindFirstObjectByType<ProfileData>(FindObjectsInactive.Include);
            if (pd != null) break;
        }
        if (pd == null) { Debug.LogError("ProfileData not found in any build scene"); return; }
        int set = Apply(pd.profileButtons, sprites) + Apply(pd.Profile_Pic, sprites) + Apply(pd.Profile_Pic2, sprites);
        EditorSceneManager.MarkSceneDirty(pd.gameObject.scene);
        EditorSceneManager.SaveScene(pd.gameObject.scene);
        Debug.Log($"[Profile] avatars updated on {set} images.");
    }

    [MenuItem("Tools/Profile/Apply New Flags")]
    static void ApplyFlags()
    {
        var sprites = new Sprite[Flags.Length];
        for (int i = 0; i < Flags.Length; i++)
        {
            string path = Dir + Flags[i] + ".png";
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) { Debug.LogError("Missing " + path); return; }
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.maxTextureSize = 512; ti.SaveAndReimport();
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ProfileData pd = null;
        foreach (var bs in EditorBuildSettings.scenes)
        {
            if (string.IsNullOrEmpty(bs.path)) continue;
            EditorSceneManager.OpenScene(bs.path);
            pd = Object.FindFirstObjectByType<ProfileData>(FindObjectsInactive.Include);
            if (pd != null) { Debug.Log("[Profile] found ProfileData in " + bs.path); break; }
        }
        if (pd == null) { Debug.LogError("ProfileData not found in any build scene"); return; }

        int set = 0;
        set += Apply(pd.countryButtons, sprites);
        set += Apply(pd.country_show, sprites);
        set += Apply(pd.country_show5, sprites);
        EditorSceneManager.MarkSceneDirty(pd.gameObject.scene);
        EditorSceneManager.SaveScene(pd.gameObject.scene);
        Debug.Log($"[Profile] flags updated on {set} images.");
    }

    static int Apply(Button[] arr, Sprite[] sp)
    {
        int n = 0;
        if (arr == null) return 0;
        for (int i = 0; i < arr.Length && i < sp.Length; i++)
            if (arr[i] != null) n += Set(arr[i].gameObject, sp[i]);
        return n;
    }
    static int Apply(GameObject[] arr, Sprite[] sp)
    {
        int n = 0;
        if (arr == null) return 0;
        for (int i = 0; i < arr.Length && i < sp.Length; i++)
            if (arr[i] != null) n += Set(arr[i], sp[i]);
        return n;
    }
    static int Set(GameObject go, Sprite s)
    {
        var img = go.GetComponent<Image>();
        if (img == null) { Debug.LogWarning("[Profile] no Image on " + go.name); return 0; }
        Undo.RecordObject(img, "flag"); img.sprite = s; EditorUtility.SetDirty(img);
        return 1;
    }
}
