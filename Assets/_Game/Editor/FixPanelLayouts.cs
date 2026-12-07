using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Garage > Fix Rewards + Settings Layout
// The canvas matches height, so on wide phones anything anchored to the left/right screen edge drifts away from the
// centred panel. This re-anchors the Daily Reward cards and the Settings buttons to the panel centre.
public static class FixPanelLayouts
{
    [MenuItem("Tools/Garage/Fix Rewards + Settings Layout")]
    public static void Run()
    {
        int n = 0;
        // ---- Daily rewards ----
        var rewardUI = FindRoot("RewardUI");
        if (rewardUI != null)
        {
            var mid = rewardUI.Find("MidPanal");
            string[] days = { "Day", "Day (1)", "Day (2)", "Day (3)", "Day (4)", "Day (5)", "Day (6)" };
            for (int i = 0; i < days.Length; i++)
            {
                var rt = mid != null ? mid.Find(days[i]) as RectTransform : null;
                if (rt == null) continue;
                Centre(rt, new Vector2((i - 3) * 204f, rt.anchoredPosition.y));
                n++;
            }
            var gift = mid != null ? mid.Find("RwTop/Gift") as RectTransform : null;
            if (gift != null)
            {
                gift.anchorMin = gift.anchorMax = new Vector2(0.5f, 1f);
                gift.anchoredPosition = new Vector2(-470f, gift.anchoredPosition.y);
                n++;
            }
        }
        // ---- Settings ----
        Transform box = null;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "Box" && t.parent != null && t.parent.name == "PopUI" && t.Find("PrivacyBtn") != null) { box = t; break; }
        if (box != null)
        {
            Set(box, "PrivacyBtn", new Vector2(-443f, float.NaN), 0.5f);
            Set(box, "RateBtn", new Vector2(0f, float.NaN), 0.5f);
            Set(box, "ShareBtn", new Vector2(446f, float.NaN), 0.5f);
            foreach (var nm in new[] { "Sound", "SoundGreen", "Music", "MusicGreen" })
                Set(box, nm, new Vector2(375f, float.NaN), 0.5f);
            n += 7;
        }
        else Debug.LogWarning("Settings box not found");

        var sc = (rewardUI != null ? rewardUI.gameObject : box.gameObject).scene;
        EditorSceneManager.MarkSceneDirty(sc);
        EditorSceneManager.SaveScene(sc);
        Debug.Log("FixPanelLayouts: updated " + n + " objects");
    }

    static void Centre(RectTransform rt, Vector2 pos)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
    }

    static void Set(Transform parent, string name, Vector2 pos, float anchorX)
    {
        var rt = parent.Find(name) as RectTransform;
        if (rt == null) return;
        rt.anchorMin = new Vector2(anchorX, rt.anchorMin.y);
        rt.anchorMax = new Vector2(anchorX, rt.anchorMax.y);
        rt.anchoredPosition = new Vector2(pos.x, float.IsNaN(pos.y) ? rt.anchoredPosition.y : pos.y);
    }

    static Transform FindRoot(string n)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == n && t.GetComponent<RectTransform>() != null) return t;
        return null;
    }
}
