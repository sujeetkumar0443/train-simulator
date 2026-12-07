using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Garage > Fix Thumb Strip : spreads the 4 train thumbnails evenly between the two arrows
// and pulls the arrows inside the frame's end caps.
public static class FixThumbStrip
{
    [MenuItem("Tools/Garage/Fix Thumb Strip")]
    public static void Run()
    {
        var strip = FindDeep("ThumbStrip") as RectTransform;
        if (strip == null) { Debug.LogError("ThumbStrip not found"); return; }
        var left = strip.Find("LEft") as RectTransform;
        var right = strip.Find("Right") as RectTransform;
        var thumbs = new RectTransform[4];
        for (int i = 0; i < 4; i++) thumbs[i] = strip.Find("Thumb" + i) as RectTransform;
        if (left == null || right == null || thumbs[0] == null) { Debug.LogError("strip children missing"); return; }

        float stripW = strip.rect.width;               // ~1380
        float inL = 70f, inR = stripW - 70f;           // inside the frame end caps
        left.anchoredPosition = new Vector2(inL - left.rect.width * 0.5f - 6f + 50f, left.anchoredPosition.y);
        left.anchoredPosition = new Vector2(52f, left.anchoredPosition.y);
        right.anchoredPosition = new Vector2(stripW - 52f - right.rect.width, right.anchoredPosition.y);

        float areaL = left.anchoredPosition.x + left.rect.width;
        float areaR = right.anchoredPosition.x;
        float tw = thumbs[0].rect.width;
        float gap = ((areaR - areaL) - tw * 4f) / 5f;
        for (int i = 0; i < 4; i++)
            thumbs[i].anchoredPosition = new Vector2(areaL + gap * (i + 1) + tw * i, thumbs[i].anchoredPosition.y);

        EditorSceneManager.MarkSceneDirty(strip.gameObject.scene);
        EditorSceneManager.SaveScene(strip.gameObject.scene);
        Debug.Log("FixThumbStrip done. gap=" + gap + " stripW=" + stripW);
    }

    static Transform FindDeep(string n)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == n && t.GetComponent<RectTransform>() != null) return t;
        return null;
    }
}
