using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Gameplay Panels (open the Gameplay scene)
// Open the MainMenu scene, run this, then Ctrl+S. Existing buttons (and their wiring) are kept and re-skinned.
// To go back: close the scene WITHOUT saving.
public static class BuildGamePanels
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);
    static readonly Color Pale = new Color(0.62f, 0.78f, 1f, 1f);

    [MenuItem("Train Simulator/Build New Gameplay Panels (Pause, Complete, Failed)")]
    public static void Build()
    {
        Sprite sPanel = SetupB(Dir, "panel_stats.png", 512, new Vector4(70, 70, 70, 70));
        Sprite sRow = SetupB(Dir, "row_card.png", 256, new Vector4(30, 30, 30, 30));
        Sprite wGreen = Setup(Dir, "wbtn_green.png", 2048);
        Sprite wOrange = Setup(Dir, "wbtn_orange.png", 2048);
        Sprite wBlue = Setup(Dir, "wbtn_blue.png", 2048);
        Sprite iCheck = Setup(Dir, "ico_check.png", 256);
        Sprite iTrain = Setup(Dir, "ico_train.png", 512);
        Sprite iPlay = Setup(Dir, "icon_play_white.png", 256);
        Sprite iExit = Setup(Dir, "ico_exit.png", 256);
        Sprite iRoute = Setup(Dir, "ico_route.png", 512);
        foreach (var sp in new[] { sPanel, sRow, wGreen, wOrange, wBlue, iCheck, iTrain, iPlay, iExit, iRoute })
            if (sp == null) { EditorUtility.DisplayDialog("Gameplay panels", "Some sprites are missing. See Console.", "OK"); return; }
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Transform pause = FindOne("Pause", "UiCanvas"), failed = FindOne("FailedPanal", "UiCanvas"), done = FindOne("CompletePanal", "UiCanvas");
        if (pause == null || failed == null || done == null) { EditorUtility.DisplayDialog("Gameplay panels", "Could not find Pause / FailedPanal / CompletePanal under UiCanvas. Open the Gameplay scene.", "OK"); return; }

        // PAUSE
        {
            Transform resume = Deep(pause, "Resume"), replay = Deep(pause, "Replay"), home = Deep(pause, "Home");
            if (resume == null || replay == null || home == null) { Debug.LogError("Pause: buttons not found"); return; }
            var re = new List<Transform> { resume, replay, home };
            RectTransform box = Popup(pause, re, 1000, 620, sPanel, "PAUSED", font);
            HideOld(pause, "Panel");
            Btn(resume, box, wGreen, "RESUME", 64, (1000 - 560) / 2f, 160, 560, 135, font, iPlay);
            Btn(replay, box, wOrange, "RESTART", 52, 60, 360, 410, 100, font, iRoute);
            Btn(home, box, wBlue, "HOME", 52, 530, 360, 410, 100, font, iExit);
        }
        // COMPLETE
        {
            Transform replay = Deep(done, "Replay"), next = Deep(done, "Next"), home = Deep(done, "Home");
            Transform tTime = Deep(done, "LevelTime"), tScore = Deep(done, "LevelScore"), tTotal = Deep(done, "TotalScore");
            if (replay == null || next == null || home == null || tTime == null || tScore == null || tTotal == null) { Debug.LogError("Complete: objects not found"); return; }
            var re = new List<Transform> { replay, next, home, tTime, tScore, tTotal };
            RectTransform box = Popup(done, re, 1100, 640, sPanel, "LEVEL <color=#FFC933>COMPLETE</color>", font);
            HideOld(done, "MIdPanal");
            Stats(box, tTime, tScore, tTotal, sRow, font, 1100);
            Btn(home, box, wBlue, "HOME", 46, 35, 440, 330, 80, font, iExit);
            Btn(replay, box, wOrange, "REPLAY", 46, 385, 440, 330, 80, font, iRoute);
            Btn(next, box, wGreen, "NEXT", 46, 735, 440, 330, 80, font, iPlay);
        }
        // FAILED
        {
            Transform replay = Deep(failed, "Replay"), home = Deep(failed, "Home");
            Transform tTime = Deep(failed, "LevelTime"), tScore = Deep(failed, "LevelScore"), tTotal = Deep(failed, "TotalScore");
            if (replay == null || home == null || tTime == null || tScore == null || tTotal == null) { Debug.LogError("Failed: objects not found"); return; }
            var re = new List<Transform> { replay, home, tTime, tScore, tTotal };
            RectTransform box = Popup(failed, re, 1100, 640, sPanel, "LEVEL <color=#FF5A4A>FAILED</color>", font);
            HideOld(failed, "Panel (1)");
            Stats(box, tTime, tScore, tTotal, sRow, font, 1100);
            Btn(home, box, wBlue, "HOME", 52, 80, 420, 440, 105, font, iExit);
            Btn(replay, box, wOrange, "TRY AGAIN", 52, 580, 420, 440, 105, font, iRoute);
        }
        EditorSceneManager.MarkSceneDirty(pause.gameObject.scene);
        FinishAll.Info("Gameplay panels", "Pause, Level Complete and Level Failed rebuilt.\nTurn the panels on to preview, then Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }

    static void HideOld(Transform panel, string name)
    {
        Transform t = panel.Find(name);
        if (t != null) t.gameObject.SetActive(false);
    }

    // three stat cards (time / score / total): reuse the old objects so the GameManager text links keep working
    static void Stats(RectTransform box, Transform tTime, Transform tScore, Transform tTotal, Sprite sRow, Font font, float W)
    {
        string[] names = { "TIME", "SCORE", "TOTAL CASH" };
        Transform[] ts = { tTime, tScore, tTotal };
        const float cw = 300, ch = 150, gap = 30;
        float x0 = (W - (3 * cw + 2 * gap)) / 2f;
        for (int i = 0; i < 3; i++)
        {
            Transform t = ts[i];
            t.SetParent(box, false);
            t.gameObject.SetActive(true);
            t.localScale = Vector3.one;
            TL((RectTransform)t, x0 + i * (cw + gap), 190, cw, ch);
            var img = t.GetComponent<Image>();
            if (img == null) img = t.gameObject.AddComponent<Image>();
            img.sprite = sRow; img.type = Image.Type.Sliced; img.color = Color.white; img.raycastTarget = false;
            Destroy(t, "Lbl");
            Label(t, font, names[i], 28, TextAnchor.MiddleCenter, Pale, 0, 8, cw, 44);
            foreach (Transform c in t)
            {
                if (c.name == "Lbl") continue;
                var tx = c.GetComponent<Text>();
                if (tx == null) continue;
                c.gameObject.SetActive(true);
                TL((RectTransform)c, 0, 52, cw, 84);
                StyleText(tx, font, 50, TextAnchor.MiddleCenter, Color.white);
            }
        }
    }

    static Transform FindOne(string name, string parentName = null)
    {
        var found = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject) &&
                (parentName == null || (t.parent != null && t.parent.name == parentName))) found.Add(t);
        return found.Count == 1 ? found[0] : null;
    }

    // dim popup with a centred box of size w x h; returns the box (children use TL coordinates inside it)
    static RectTransform Popup(Transform panel, List<Transform> reused, float w, float h, Sprite sPanel, string titleRich, Font font)
    {
        var dim = panel.GetComponent<Image>();
        Undo.RecordObject(dim, "dim");
        dim.sprite = null; dim.type = Image.Type.Simple; dim.color = new Color(0.01f, 0.03f, 0.1f, 0.82f); dim.raycastTarget = true;
        Transform old = panel.Find("PopUI");
        if (old != null)
        {
            foreach (var t in reused) if (t != null && t.IsChildOf(old)) t.SetParent(panel, false);
            Undo.DestroyObjectImmediate(old.gameObject);
        }
        RectTransform ui = NewRt("PopUI", panel);
        Undo.RegisterCreatedObjectUndo(ui.gameObject, "PopUI");
        Stretch(ui);
        RectTransform box = NewRt("Box", ui);
        TL(box, (1920 - w) / 2f, (1080 - h) / 2f, w, h);
        Img(box, sPanel, Image.Type.Sliced, Color.white, true);
        RectTransform title = NewRt("Title", box);
        TL(title, 0, 28, w, 100);
        var tt = AddText(title, font, titleRich, 62, TextAnchor.MiddleCenter, Color.white, false);
        tt.supportRichText = true;
        var o = title.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(3, -3);
        return box;
    }

    static void Btn(Transform b, Transform parent, Sprite art, string label, int size, float x, float y, float w, float h, Font font, Sprite ico = null)
    {
        if (label != null) h = w / 4.15f;
        b.SetParent(parent, false);
        b.gameObject.SetActive(true);
        b.localScale = Vector3.one;
        TL((RectTransform)b, x, y, w, h);
        Skin(b, art, Color.white);
        b.GetComponent<Image>().preserveAspect = false;
        HideChildren(b);
        Destroy(b, "NewLabel"); Destroy(b, "Ico");
        if (label != null)
        {
            RectTransform lr = NewRt("NewLabel", b);
            TLc(lr, 0.645f * w, h * 0.5f, 0.60f * w, h);
            var lt = AddText(lr, font, label, size, TextAnchor.MiddleCenter, Color.white, false);
            lt.horizontalOverflow = HorizontalWrapMode.Wrap; lt.verticalOverflow = VerticalWrapMode.Truncate;
            lt.resizeTextForBestFit = true; lt.resizeTextMinSize = 16; lt.resizeTextMaxSize = size;
            var o = lr.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(3, -3);
        }
        if (ico != null)
        {
            float isz = h * 0.56f;
            RectTransform ir = NewRt("Ico", b);
            TLc(ir, 0.186f * w, h * 0.5f, isz, isz);
            Img(ir, ico, Image.Type.Simple, Color.white, false).preserveAspect = true;
        }
        AddOnce<PressFeedback>(b);
        var btn = b.GetComponent<Button>();
        if (btn != null) { var cb = btn.colors; cb.disabledColor = Color.white; btn.colors = cb; }
    }

    static Text Label(Transform parent, Font font, string text, int size, TextAnchor a, Color c, float x, float y, float w, float h)
    {
        RectTransform r = NewRt("Lbl", parent);
        TL(r, x, y, w, h);
        var t = AddText(r, font, text, size, a, c, false);
        var o = r.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(2, -2);
        return t;
    }

    static void Icon(Transform parent, Sprite s, float x, float y, float w, float h, Color c)
    {
        RectTransform r = NewRt("Ico", parent);
        TL(r, x, y, w, h);
        Img(r, s, Image.Type.Simple, c, false).preserveAspect = true;
    }

    static void Tile(Transform b, Sprite s, float x, float y, float size)
    {
        b.gameObject.SetActive(true);
        b.localScale = Vector3.one;
        TL((RectTransform)b, x, y, size, size);
        Skin(b, s, Color.white);
        b.GetComponent<Image>().preserveAspect = true;
        HideChildren(b);
        AddOnce<PressFeedback>(b);
    }

    // ---------------- layout helpers ----------------
    static Vector2 V(float x, float y) { return new Vector2(x, y); }
    static float W(Sprite s, float sc) { return s.rect.width * sc; }
    static float Hh(Sprite s, float sc) { return s.rect.height * sc; }
    static void SetSize(Transform t, Sprite s, float sc) { }

    // top-left anchored, top-left pivot; y measured downward
    static void TL(RectTransform r, float x, float y, float w, float h)
    {
        r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0, 1);
        r.anchoredPosition = V(x, -y); r.sizeDelta = V(w, h);
    }
    // top-left anchored, centre pivot
    static void TLc(RectTransform r, float cx, float cy, float w, float h)
    {
        r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0.5f, 0.5f);
        r.anchoredPosition = V(cx, -cy); r.sizeDelta = V(w, h);
    }
    static void SetRect(Transform t, Vector2 amin, Vector2 amax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        var r = (RectTransform)t; r.anchorMin = amin; r.anchorMax = amax; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size;
    }
    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = V(0.5f, 0.5f);
        r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
    }
    static RectTransform NewRt(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    // ---------------- finders ----------------
    static Transform Deep(Transform root, string n)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t != root && t.name == n) return t;
        return null;
    }
    static void HideByName(Transform root, string n) { Transform t = Deep(root, n); if (t != null) t.gameObject.SetActive(false); }
    static void HideChildren(Transform t) { foreach (Transform c in t) c.gameObject.SetActive(false); }
    static void HideChildrenExcept(Transform t, string keep) { foreach (Transform c in t) c.gameObject.SetActive(c.name == keep); }
    static void Destroy(Transform parent, string childName)
    {
        Transform c = parent.Find(childName);
        if (c != null) Object.DestroyImmediate(c.gameObject);
    }
    static void AddOnce<T>(Transform t) where T : Component { if (t.GetComponent<T>() == null) t.gameObject.AddComponent<T>(); }

    // ---------------- sprites / graphics ----------------
    static Sprite SetupOptional(string dir, string file, int maxSize)
    {
        if (!System.IO.File.Exists(dir + file)) return null;
        return Setup(dir, file, maxSize);
    }
    static Sprite Setup(string dir, string file, int maxSize) { return SetupB(dir, file, maxSize, Vector4.zero); }
    static Sprite SetupB(string dir, string file, int maxSize, Vector4 border)
    {
        string path = dir + file;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("Missing sprite file: " + path); return null; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.maxTextureSize = maxSize;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.spriteBorder = border;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static Image Img(RectTransform r, Sprite s, Image.Type type, Color c, bool raycast)
    {
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = s; img.type = type; img.color = c; img.raycastTarget = raycast;
        return img;
    }
    static void Skin(Transform t, Sprite s, Color c)
    {
        var img = t.GetComponent<Image>();
        if (img == null) img = t.gameObject.AddComponent<Image>();
        img.sprite = s; img.type = Image.Type.Simple; img.color = c; img.preserveAspect = false; img.raycastTarget = true;
    }
    static Text AddText(RectTransform r, Font font, string text, int size, TextAnchor anchor, Color c, bool outline)
    {
        var t = r.gameObject.AddComponent<Text>();
        t.font = font; t.text = text; t.fontSize = size; t.fontStyle = FontStyle.Normal;
        t.alignment = anchor; t.color = c;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        if (outline)
        {
            var o = r.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0, 0, 0, 0.85f); o.effectDistance = V(2, -2);
        }
        return t;
    }
    static void StyleText(Text tx, Font font, int size, TextAnchor a, Color c)
    {
        if (tx == null) return;
        tx.font = font; tx.fontSize = size; tx.fontStyle = FontStyle.Normal; tx.alignment = a; tx.color = c;
        tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.verticalOverflow = VerticalWrapMode.Overflow;
        tx.raycastTarget = false;
        var o = tx.GetComponent<Outline>(); if (o == null) o = tx.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0, 0, 0, 0.85f); o.effectDistance = V(2, -2);
    }
    // icon centred at (cx,cy) measured from the parent's top-left
    static void AddIconC(Transform parent, Sprite s, float cx, float cy, float w, float h)
    {
        Destroy(parent, "NewIcon");
        RectTransform r = NewRt("NewIcon", parent);
        TLc(r, cx, cy, w, h);
        Img(r, s, Image.Type.Simple, Color.white, false).preserveAspect = true;
    }
    // label whose rectangle starts at (x, y) from top-left with size (w, h)
    static void AddLabelC(Transform parent, Font font, string text, int size, Color color, Color outline,
                          float x, float y, float w, float h, float dist)
    {
        Destroy(parent, "NewLabel");
        RectTransform r = NewRt("NewLabel", parent);
        TL(r, x, y, w - x + 0, h);
        r.sizeDelta = V(w - x, h);
        AddText(r, font, text, size, TextAnchor.MiddleCenter, color, false);
        var o = r.gameObject.AddComponent<Outline>();
        o.effectColor = outline; o.effectDistance = V(dist, -dist);
    }
}
