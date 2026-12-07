using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tools > Profile > Fix Privacy Layout: bigger popup, single-line button labels that stay inside the buttons.
public static class FixPrivacyLayout
{
    [MenuItem("Tools/Profile/Fix Privacy Layout")]
    static void Run()
    {
        Transform priv = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "PrivacyPolicy" && t.parent != null && t.parent.name == "Canvas") { priv = t; break; }
        if (priv == null) { Debug.LogError("[Privacy] PrivacyPolicy panel not found - open the MainMenu scene"); return; }

        Transform box = Find(priv, "Box");
        if (box == null) { Debug.LogError("[Privacy] Box not found"); return; }
        const float W = 1300, H = 700;
        Undo.RecordObject(box, "privacy");
        Place((RectTransform)box, (1920 - W) / 2f, (1080 - H) / 2f, W, H);

        var title = Find(box, "Title"); if (title != null) Place((RectTransform)title, 0, 28, W, 100);

        var body = Find(box, "Lbl");
        if (body != null)
        {
            Place((RectTransform)body, 90, 160, W - 180, 260);
            var tx = body.GetComponent<Text>();
            if (tx != null) { tx.fontSize = 40; tx.horizontalOverflow = HorizontalWrapMode.Wrap; tx.verticalOverflow = VerticalWrapMode.Truncate; tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 24; tx.resizeTextMaxSize = 40; }
        }

        float bw = 540, bh = bw / 4.15f, by = H - bh - 70;
        Button(Find(box, "PP"), 90, by, bw, bh);
        Button(Find(box, "Accept"), W - 90 - bw, by, bw, bh);

        priv.gameObject.SetActive(false);
        EditorSceneManager.MarkSceneDirty(priv.gameObject.scene);
        EditorSceneManager.SaveScene(priv.gameObject.scene);
        Debug.Log("[Privacy] layout fixed and scene saved.");
    }

    static void Button(Transform b, float x, float y, float w, float h)
    {
        if (b == null) return;
        Place((RectTransform)b, x, y, w, h);
        var lbl = Find(b, "NewLabel");
        if (lbl != null)
        {
            var r = (RectTransform)lbl;
            r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2(0.62f * w, -h * 0.5f); r.sizeDelta = new Vector2(0.60f * w, h);
            var t = lbl.GetComponent<Text>();
            if (t != null) { t.resizeTextForBestFit = false; t.fontSize = 40; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.alignment = TextAnchor.MiddleCenter; }
        }
        var ico = Find(b, "Ico");
        if (ico != null)
        {
            var r = (RectTransform)ico; float s = h * 0.56f;
            r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2(0.17f * w, -h * 0.5f); r.sizeDelta = new Vector2(s, s);
        }
    }

    static void Place(RectTransform r, float x, float y, float w, float h)
    {
        r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1);
        r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h);
    }

    static Transform Find(Transform root, string n)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) if (t != root && t.name == n) return t;
        return null;
    }
}
