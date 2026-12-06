using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Loading Screens (run in MainMenu AND Gameplay scenes)
// Open the MainMenu scene, run this, then Ctrl+S. Existing buttons (and their wiring) are kept and re-skinned.
// To go back: close the scene WITHOUT saving.
public static class BuildLoadingScreens
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);
    static readonly Color Pale = new Color(0.62f, 0.78f, 1f, 1f);

    static bool finalArt;

    [MenuItem("Train Simulator/Build New Loading Screens")]
    public static void Build()
    {
        // final art (ld_* from the mockup) is used when present, otherwise the older sprites
        finalArt = System.IO.File.Exists(Dir + "ld_bg.jpg") && System.IO.File.Exists(Dir + "ld_bar_track.png") && System.IO.File.Exists(Dir + "ld_bar_fill.png");
        Sprite bg = Setup(Dir, finalArt ? "ld_bg.jpg" : "menu_bg2.jpg", 2048);
        Sprite sTrack = finalArt ? Setup(Dir, "ld_bar_track.png", 2048) : Setup(Dir, "bar_track.png", 1024);
        Sprite sFill = finalArt ? Setup(Dir, "ld_bar_fill.png", 2048) : Setup(Dir, "bar_fill.png", 1024);
        if (finalArt)
        {
            var fti = AssetImporter.GetAtPath(Dir + "ld_bar_fill.png") as TextureImporter;
            if (fti != null && fti.wrapMode != TextureWrapMode.Repeat) { fti.wrapMode = TextureWrapMode.Repeat; fti.SaveAndReimport(); sFill = AssetDatabase.LoadAssetAtPath<Sprite>(Dir + "ld_bar_fill.png"); }
        }
        foreach (var sp in new[] { bg, sTrack, sFill })
            if (sp == null) { EditorUtility.DisplayDialog("Loading", "Some sprites are missing. See Console.", "OK"); return; }
        Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UIAssets/Group 1f (1).png");
        if (finalArt && System.IO.File.Exists(Dir + "mm_logo.png")) logo = Setup(Dir, "mm_logo.png", 2048);
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // collect the panels first: rebuilding destroys child objects, so don't read names during the rebuild
        var panels = new System.Collections.Generic.List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!(t.name == "Loading" || t.name == "Loading (1)")) continue;
            if (!t.gameObject.scene.IsValid() || EditorUtility.IsPersistent(t.gameObject)) continue;
            if (t.parent == null || (t.parent.name != "Canvas" && t.parent.name != "UiCanvas")) continue;
            panels.Add(t);
        }
        int count = 0;
        foreach (Transform t in panels)
        {
            if (t == null) continue;
            BuildOne(t, bg, sTrack, sFill, logo, font);
            count++;
        }
        if (count == 0) { FinishAll.Info("Loading", "No Loading panels found in this scene.", "OK"); return; }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        FinishAll.Info("Loading", count + " loading panel(s) rebuilt. Turn one on to preview, then Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }

    static void BuildOne(Transform panel, Sprite bg, Sprite sTrack, Sprite sFill, Sprite logo, Font font)
    {
        var img = panel.GetComponent<Image>();
        if (img == null) img = panel.gameObject.AddComponent<Image>();
        Undo.RecordObject(img, "loading");
        img.sprite = bg; img.type = Image.Type.Simple; img.color = Color.white; img.preserveAspect = false; img.raycastTarget = true;
        Transform old = panel.Find("LoadUI");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        foreach (Transform c in panel) c.gameObject.SetActive(false);
        RectTransform ui = NewRt("LoadUI", panel);
        Undo.RegisterCreatedObjectUndo(ui.gameObject, "LoadUI");
        Stretch(ui);
        RectTransform shade = NewRt("Shade", ui); Stretch(shade);
        Img(shade, null, Image.Type.Simple, new Color(0.01f, 0.03f, 0.1f, finalArt ? 0.0f : 0.55f), false);
        if (logo != null)
        {
            RectTransform lg = NewRt("Logo", ui);
            float lw = finalArt ? 860 : 760, lh = lw * logo.rect.height / logo.rect.width;
            if (finalArt && lh > 400) { lh = 400; lw = lh * logo.rect.width / logo.rect.height; }
            TLc(lg, 960, finalArt ? 30 + lh / 2 : 330, lw, lh);
            Img(lg, logo, Image.Type.Simple, Color.white, false).preserveAspect = true;
        }
        RectTransform track = NewRt("BarTrack", ui);
        if (finalArt) TLc(track, 960, 975, 880, 92);   // slimmer than the art so it matches the mockup
        else TLc(track, 960, 790, 1000, 56);
        Img(track, sTrack, Image.Type.Simple, Color.white, false);
        RectTransform fillR = NewRt("BarFill", track);
        Stretch(fillR);
        // finalArt: insets measured inside the navy area of the bar art (880x92)
        if (finalArt) { fillR.offsetMin = V(44, 26); fillR.offsetMax = V(-100, -16); } else { fillR.offsetMin = V(6, 6); fillR.offsetMax = V(-6, -6); }
        Image fi = null;
        RectTransform stripeRt = null, leadRt = null;
        if (finalArt)
        {
            // animated bar: a mask grows with the progress; the stripes inside it scroll
            fillR.gameObject.AddComponent<RectMask2D>();
            fillR.anchorMin = V(0, 0); fillR.anchorMax = V(0, 1); fillR.pivot = V(0, 0.5f);
            fillR.offsetMin = V(44, 26); fillR.offsetMax = V(44 + 736, -16);
            stripeRt = NewRt("Stripes", fillR);
            stripeRt.anchorMin = V(0, 0); stripeRt.anchorMax = V(0, 1); stripeRt.pivot = V(0, 0.5f);
            stripeRt.offsetMin = V(0, 0); stripeRt.offsetMax = V(736, 0);
            var raw = stripeRt.gameObject.AddComponent<RawImage>();
            raw.texture = sFill.texture; raw.color = Color.white; raw.raycastTarget = false;
            leadRt = NewRt("LeadEdge", fillR);
            leadRt.anchorMin = V(1, 0); leadRt.anchorMax = V(1, 1); leadRt.pivot = V(1, 0.5f);
            leadRt.offsetMin = V(-10, 0); leadRt.offsetMax = V(0, 0);
            var lead = leadRt.gameObject.AddComponent<Image>();
            lead.color = new Color(1f, 0.97f, 0.7f, 0.9f); lead.raycastTarget = false;
        }
        else
        {
            fi = Img(fillR, sFill, Image.Type.Filled, Color.white, false);
            fi.fillMethod = Image.FillMethod.Horizontal; fi.fillOrigin = 0; fi.fillAmount = 0.6f;
        }
        RectTransform lab = NewRt("LoadingText", ui);
        TLc(lab, 960, finalArt ? 895 : 720, 700, 70);
        var lt = AddText(lab, font, "LOADING...", 52, TextAnchor.MiddleCenter, Color.white, false);
        var o = lab.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(3, -3);
        RectTransform tip = NewRt("Tip", ui);
        TLc(tip, 960, finalArt ? 1056 : 880, 1400, 50);
        var tt = AddText(tip, font, "Tip: brake early to stop exactly at the station.", finalArt ? 28 : 32, TextAnchor.MiddleCenter, Pale, false);
        var o2 = tip.gameObject.AddComponent<Outline>(); o2.effectColor = Navy; o2.effectDistance = V(2, -2);
        var bar = panel.GetComponent<LoadingBar>();
        if (bar == null) bar = panel.gameObject.AddComponent<LoadingBar>();
        bar.fill = fi; bar.label = lt; bar.tip = tt;
        // finalArt: LoadingBar builds its own shaped, animated fill inside the frame at runtime
        bar.useShapedFill = finalArt; bar.barFrame = finalArt ? track : null;
        if (finalArt) fillR.gameObject.SetActive(false);
        EditorUtility.SetDirty(bar);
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
