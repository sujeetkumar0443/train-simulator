#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Dump Environment Report -> EnvReport.txt in the project root
// Lists every material used by the shared environment and Lvl0, with usage counts and an example object path.
public static class DumpEnvReport
{
    const string ScenePath = "Assets/NewAssets/Scenes/Gameplay.unity";

    class Info { public int count; public string example; public string shader; public string tex; public string color; public string asset; public HashSet<string> roots = new HashSet<string>(); }

    [MenuItem("Tools/Dump Environment Report")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("[EnvReport] Stop Play mode first."); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var map = new Dictionary<string, Info>();

        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                foreach (var m in r.sharedMaterials)
                {
                    if (m == null) continue;
                    string key = AssetDatabase.GetAssetPath(m) + "::" + m.name;
                    if (!map.TryGetValue(key, out var i))
                    {
                        i = new Info();
                        i.example = Path(r.transform);
                        i.shader = m.shader.name;
                        i.asset = AssetDatabase.GetAssetPath(m);
                        i.tex = (m.HasProperty("_MainTex") && m.mainTexture) ? m.mainTexture.name + " " + m.mainTexture.width + "x" + m.mainTexture.height : "-";
                        i.color = m.HasProperty("_Color") ? ColorUtility.ToHtmlStringRGB(m.color) : "-";
                        map[key] = i;
                    }
                    i.count++;
                    i.roots.Add(root.name);
                }
            }
        }

        var sb = new StringBuilder();
        foreach (var kv in map.OrderByDescending(k => k.Value.count))
        {
            var i = kv.Value;
            sb.AppendLine(kv.Key.Substring(kv.Key.IndexOf("::") + 2) + "  x" + i.count + "  [" + i.shader + " | " + i.tex + " | color " + i.color + "]");
            sb.AppendLine("    asset: " + i.asset);
            sb.AppendLine("    roots: " + string.Join(", ", i.roots) + "   e.g. " + i.example);
        }
        string path = System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "EnvReport.txt");
        File.WriteAllText(path, sb.ToString());
        Debug.Log("[EnvReport] " + map.Count + " materials -> " + path);
    }

    static string Path(Transform t)
    {
        var s = new List<string>();
        for (; t != null; t = t.parent) s.Add(t.name);
        s.Reverse();
        return string.Join("/", s.Take(5));
    }
}
#endif
