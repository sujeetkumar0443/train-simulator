using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Make UI Responsive (current scene)
// 1) Every CanvasScaler -> Scale With Screen Size 1920x1080, Match = Expand (nothing is ever cut off).
// 2) The UI blocks (HubUI, TrainUI, ...) fill the whole screen, and every element inside is anchored to the
//    left / centre / right and top / middle / bottom (or stretched when it spans the screen), measured from its
//    design position. So on wide phones the content uses the full width instead of leaving empty side strips.
// Safe to run more than once. Also repairs the 6000x6000 panel damage of the previous version.
public static class BuildResponsive
{
    static readonly string[] Roots = { "HubUI", "TrainUI", "ModeUI", "LevelUI", "PopUI", "RewardUI", "LoadUI" };
    const float DW = 1920f, DH = 1080f;

    [MenuItem("Train Simulator/Make UI Responsive (current scene)")]
    public static void Apply()
    {
        string msg = Run();
        EditorUtility.DisplayDialog("Responsive", msg + "\nNow Ctrl+S.", "OK");
    }

    public static string Run()
    {
        int scalers = 0, roots = 0, moved = 0, shades = 0, repaired = 0;
        foreach (var cs in Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!cs.gameObject.scene.IsValid() || EditorUtility.IsPersistent(cs.gameObject)) continue;
            if (cs.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) continue;
            Undo.RecordObject(cs, "scaler");
            cs.referenceResolution = new Vector2(DW, DH);
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            EditorUtility.SetDirty(cs);
            scalers++;
        }
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!t.gameObject.scene.IsValid() || EditorUtility.IsPersistent(t.gameObject)) continue;
            if (System.Array.IndexOf(Roots, t.name) < 0) continue;
            var r = t as RectTransform;
            if (r == null || r.parent == null) continue;
            bool centred = r.anchorMin == new Vector2(0.5f, 0.5f) && r.anchorMax == new Vector2(0.5f, 0.5f) && Mathf.Approximately(r.sizeDelta.x, DW);
            bool stretched = r.anchorMin == Vector2.zero && r.anchorMax == Vector2.one;
            if (!centred && !stretched) continue;
            Undo.RecordObject(r, "fit");
            if (centred)
            {
                r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(0.5f, 0.5f);
                r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            }
            EditorUtility.SetDirty(r);
            roots++;
            Process(r, ref moved, ref shades, ref repaired);
        }
        PlayerSettings.Android.renderOutsideSafeArea = true;
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        return scalers + " canvas scaler(s) set to Expand, " + roots + " UI block(s) made full-screen, " + moved + " element(s) anchored, " + shades + " shade(s) widened, " + repaired + " panel(s) repaired.";
    }

    static void Process(RectTransform container, ref int moved, ref int shades, ref int repaired)
    {
        foreach (Transform c in container)
        {
            var cr = c as RectTransform; if (cr == null) continue;
            bool stretch = cr.anchorMin == Vector2.zero && cr.anchorMax == Vector2.one;
            if (stretch)
            {
                var im = c.GetComponent<Image>();
                if (c.childCount > 0)
                {
                    // a holder panel: it must be exactly screen size (repair the old 6000x6000 damage), then handle what is inside it
                    if (cr.offsetMin.x < -100f || cr.offsetMax.x > 100f)
                    { Undo.RecordObject(cr, "repair"); cr.offsetMin = Vector2.zero; cr.offsetMax = Vector2.zero; repaired++; }
                    Process(cr, ref moved, ref shades, ref repaired);
                }
                else if (im != null && im.sprite == null)
                {
                    Undo.RecordObject(cr, "shade");
                    cr.offsetMin = new Vector2(-3000, -3000); cr.offsetMax = new Vector2(3000, 3000); shades++;
                }
                continue;
            }
            if (cr.anchorMin == new Vector2(0, 1) && cr.anchorMax == new Vector2(0, 1))
            { Undo.RecordObject(cr, "anchor"); Reanchor(cr); moved++; }
        }
    }

    // element anchored top-left in the 1920x1080 design -> anchored to the nearest sides, same design position
    static void Reanchor(RectTransform r)
    {
        float w = r.sizeDelta.x, h = r.sizeDelta.y;
        Vector2 p = r.pivot, pos = r.anchoredPosition;
        float x0 = pos.x - p.x * w;                 // left edge, design space (from left)
        float y0 = -pos.y - (1f - p.y) * h;         // top edge, design space (from top)
        float cx = x0 + w * 0.5f, cy = y0 + h * 0.5f;

        bool sx = w >= DW * 0.9f, sy = h >= DH * 0.9f;
        float ax = sx ? 0f : (cx < DW / 3f ? 0f : (cx > DW * 2f / 3f ? 1f : 0.5f));
        float ay = sy ? 0f : (cy < DH / 3f ? 1f : (cy > DH * 2f / 3f ? 0f : 0.5f));

        r.anchorMin = new Vector2(sx ? 0f : ax, sy ? 0f : ay);
        r.anchorMax = new Vector2(sx ? 1f : ax, sy ? 1f : ay);
        r.pivot = new Vector2(0.5f, 0.5f);
        if (!sx) { r.sizeDelta = new Vector2(w, r.sizeDelta.y); r.anchoredPosition = new Vector2(cx - ax * DW, r.anchoredPosition.y); }
        if (!sy) { r.sizeDelta = new Vector2(r.sizeDelta.x, h); r.anchoredPosition = new Vector2(r.anchoredPosition.x, -(cy - (1f - ay) * DH)); }
        if (sx) r.offsetMin = new Vector2(x0, r.offsetMin.y);
        if (sx) r.offsetMax = new Vector2((x0 + w) - DW, r.offsetMax.y);
        if (sy) r.offsetMax = new Vector2(r.offsetMax.x, -y0);
        if (sy) r.offsetMin = new Vector2(r.offsetMin.x, DH - (y0 + h) > 0 ? (DH - (y0 + h)) : (DH - (y0 + h)));
    }
}
