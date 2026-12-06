#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Dump Level Report  ->  writes LevelReport.txt in the project root
public static class DumpLevelReport
{
    const string ScenePath = "Assets/NewAssets/Scenes/Gameplay.unity";

    [MenuItem("Tools/Dump Level Report")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("[Report] Stop Play mode first."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var gm = Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include);
        var tf = Object.FindFirstObjectByType<TutorialFlow>(FindObjectsInactive.Include);
        var lp = Object.FindFirstObjectByType<LevelPassengers>(FindObjectsInactive.Include);
        var sb = new StringBuilder();

        for (int i = 0; i < gm.Levels.Length; i++)
            Describe(sb, "LEVEL " + i, gm.Levels[i]);

        if (tf != null) for (int i = 0; i < tf.Trains.Length; i++) Describe(sb, "TRAIN " + i, tf.Trains[i]);
        if (lp != null)
        {
            Group(sb, "PASSENGERS L1", lp.Lvl1Passengers); Group(sb, "PASSENGERS L2", lp.Lvl2Passengers);
            Group(sb, "PASSENGERS L3", lp.Lvl3Passengers); Group(sb, "PASSENGERS L4", lp.Lvl4Passengers);
        }

        string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "LevelReport.txt");
        File.WriteAllText(path, sb.ToString());
        Debug.Log("[Report] Written: " + path);
    }

    static void Group(StringBuilder sb, string title, GameObject[] arr)
    {
        if (arr == null) return;
        sb.AppendLine("== " + title + " (" + arr.Length + ")");
        foreach (var g in arr) if (g != null) sb.AppendLine("   " + g.name + "  prefab=" + PrefabName(g) + "  mats=" + Mats(g));
        sb.AppendLine();
    }

    static string PrefabName(GameObject g)
    {
        var src = PrefabUtility.GetCorrespondingObjectFromSource(g);
        return src ? AssetDatabase.GetAssetPath(src) : "(scene object)";
    }

    static string Mats(GameObject g)
    {
        var set = new HashSet<string>();
        foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            foreach (var m in r.sharedMaterials) if (m) set.Add(m.name);
        return string.Join(",", set);
    }

    static void Describe(StringBuilder sb, string title, GameObject root)
    {
        if (root == null) return;
        long tris = 0; int rends = 0;
        var mats = new Dictionary<string, string>();
        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
            if (mf.sharedMesh) { tris += mf.sharedMesh.triangles.Length / 3; rends++; }
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            foreach (var m in r.sharedMaterials)
                if (m && !mats.ContainsKey(m.name))
                {
                    string tex = (m.HasProperty("_MainTex") && m.mainTexture) ? m.mainTexture.name + " " + m.mainTexture.width + "x" + m.mainTexture.height : "-";
                    mats[m.name] = m.shader.name + " | " + tex;
                }
        sb.AppendLine("== " + title + ": " + root.name + "  children=" + root.transform.childCount + "  meshes=" + rends + "  tris=" + tris);
        foreach (Transform c in root.transform)
            sb.AppendLine("   - " + c.name + (c.gameObject.activeSelf ? "" : " (inactive)") + "  prefab=" + PrefabName(c.gameObject));
        foreach (var kv in mats) sb.AppendLine("   mat " + kv.Key + "  [" + kv.Value + "]");
        sb.AppendLine();
    }
}
#endif
