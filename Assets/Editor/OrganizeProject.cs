#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Tools > Organize Project (scripts)
// Moves our own scripts into Assets/_Game/Scripts/<Group> and editor tools into Assets/_Game/Editor.
// Uses AssetDatabase.MoveAsset, so every scene / prefab reference stays intact.
public static class OrganizeProject
{
    const string Root = "Assets/_Game";

    static readonly Dictionary<string, string[]> Groups = new Dictionary<string, string[]>
    {
        { "Core",  new[] { "GameManager", "MainMenu", "MainMenuManager", "PlayerSelectionEnabler", "Cameras", "CameraRotation",
                           "Trigger", "AiTrainCollision", "SplashController", "LoadingBar" } },
        { "Save",  new[] { "SaveService", "ProfileData" } },
        { "Trains", new[] { "VehicleSelection", "TrainCatalog", "SelectedTrainApplier", "TrainStatsPanel", "TrainThumbs" } },
        { "UI",    new[] { "HubStats", "LevelPager", "PressFeedback", "SliderFillColor", "UiPopIn", "UiPulse", "UiSlideIn",
                           "ClickRelay", "SevenDayRewards", "GameLinks" } },
        { "Ads",   new[] { "AdsManager" } },
    };

    [MenuItem("Tools/Organize Project (scripts)")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("[Organize] Stop Play mode first."); return; }
        int moved = 0, skipped = 0;
        EnsureFolder(Root);
        EnsureFolder(Root + "/Scripts");

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var kv in Groups)
            {
                EnsureFolder(Root + "/Scripts/" + kv.Key);
                foreach (string name in kv.Value)
                    Move("Assets/Scripts/" + name + ".cs", Root + "/Scripts/" + kv.Key + "/" + name + ".cs", ref moved, ref skipped);
            }

            // editor tools
            EnsureFolder(Root + "/Editor");
            foreach (string guid in AssetDatabase.FindAssets("t:MonoScript", new[] { "Assets/Editor" }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetDirectoryName(p).Replace('\\', '/') != "Assets/Editor") continue;   // top level only
                Move(p, Root + "/Editor/" + System.IO.Path.GetFileName(p), ref moved, ref skipped);
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Organize] Moved " + moved + " scripts, skipped " + skipped + ". Check the Console for errors, then commit.");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }

    static void Move(string from, string to, ref int moved, ref int skipped)
    {
        if (AssetDatabase.LoadAssetAtPath<Object>(from) == null) { skipped++; return; }
        string err = AssetDatabase.MoveAsset(from, to);
        if (string.IsNullOrEmpty(err)) moved++;
        else { skipped++; Debug.LogWarning("[Organize] " + from + " -> " + err); }
    }
}
#endif
