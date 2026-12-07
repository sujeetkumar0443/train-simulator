using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Garage > Centre Select + Buy Buttons
public static class FixGarageButtons
{
    [MenuItem("Tools/Garage/Centre Select + Buy Buttons")]
    public static void Run()
    {
        Transform ui = null;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "TrainUI" && t.Find("ThumbStrip") != null && t.Find("Select") != null) { ui = t; break; }
        if (ui == null) { Debug.LogError("TrainUI not found"); return; }
        var strip = ui.Find("ThumbStrip") as RectTransform;
        int n = 0;
        foreach (var nm in new[] { "Select", "Buy", "NotEnoughMsg" })
        {
            var rt = ui.Find(nm) as RectTransform;
            if (rt == null) continue;
            var c = rt.GetComponent<CenterInGap>();
            if (c == null) c = rt.gameObject.AddComponent<CenterInGap>();
            c.leftRef = strip; c.rightMargin = 40f;
            EditorUtility.SetDirty(c); n++;
        }
        EditorSceneManager.MarkSceneDirty(ui.gameObject.scene);
        EditorSceneManager.SaveScene(ui.gameObject.scene);
        Debug.Log("CenterInGap added to " + n + " objects");
    }
}
