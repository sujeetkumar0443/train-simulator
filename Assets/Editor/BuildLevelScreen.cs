using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build Level Selection (final art)
// Open the MainMenu scene and run this (FINISH - MainMenu includes it).
// The existing Level buttons keep their onClick wiring and their Lock / Played state children.
public static class BuildLevelScreen
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static Sprite sCardG, sCardS, sNumG, sNumD, sStripG, sStripD, sLock, sCheck;
    static Sprite[] photos = new Sprite[10];
    static Font font;

    [MenuItem("Train Simulator/Build Level Selection (final art)")]
    public static void Build()
    {
        Sprite bg = Setup("mm_bg_menu.jpg", 2048);
        Sprite title = Setup("ms_title.png", 2048);
        Sprite back = Setup("ms_back.png", 512);
        Sprite iTrain = Setup("mm_ico_train.png", 512);
        sCardG = Setup("lv_card_gold.png", 1024); sCardS = Setup("lv_card_silver.png", 1024);
        sNumG = Setup("lv_num_gold.png", 512); sNumD = Setup("lv_num_dark.png", 512);
        sStripG = Setup("lv_strip_green.png", 1024); sStripD = Setup("lv_strip_dark.png", 1024);
        Sprite aL = Setup("lv_arrow_left.png", 512), aR = Setup("lv_arrow_right.png", 512), pill = Setup("lv_page.png", 1024);
        sLock = Setup("ms_lock.png", 256);
        sCheck = SetupOptional("ico_check.png", 256);
        for (int i = 0; i < 10; i++) photos[i] = SetupOptional("lv_ph" + (i + 1) + ".jpg", 1024);
        foreach (var s in new[] { bg, title, back, iTrain, sCardG, sCardS, sNumG, sNumD, sStripG, sStripD, aL, aR, pill, sLock })
            if (s == null) { FinishAll.Info("Level Selection", "Some sprites are missing from Assets/UIAssets/Menu. See Console."); return; }

        // find the Level panel (parent of LevelUI / LevelNew)
        Transform ui = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if ((t.name == "LevelUI" || t.name == "LevelNew") && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject)) { ui = t; break; }
        if (ui == null) { FinishAll.Info("Level Selection", "LevelUI not found. Open the MainMenu scene."); return; }
        Transform panel = ui.parent;

        var cardsT = new List<Transform>();
        Transform tBack = null;
        foreach (Transform c in ui)
        {
            if (c.name == "Back") tBack = c;
            else if (c.name.StartsWith("Level") && c.GetComponent<Button>() != null) cardsT.Add(c);
        }
        if (cardsT.Count == 0 || tBack == null) { FinishAll.Info("Level Selection", "Level buttons / Back not found."); return; }
        cardsT.Sort((a, b) => Order(a.name).CompareTo(Order(b.name)));

        font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        foreach (var b in cardsT) b.SetParent(panel, false);
        tBack.SetParent(panel, false);
        Undo.DestroyObjectImmediate(ui.gameObject);

        RectTransform root = NewRt("LevelNew", panel);
        Undo.RegisterCreatedObjectUndo(root.gameObject, "LevelNew");
        Stretch(root);
        root.gameObject.AddComponent<UiPopIn>();

        RectTransform bgr = NewRt("Bg", root);
        Stretch(bgr); bgr.pivot = V(0.8f, 0.5f);
        Img(bgr, bg, Image.Type.Simple, new Color(0.85f, 0.85f, 0.9f, 1f), false);
        var arf = bgr.gameObject.AddComponent<AspectRatioFitter>();
        arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; arf.aspectRatio = bg.rect.width / bg.rect.height;

        // title
        float tw = 940f, th = tw * title.rect.height / title.rect.width;
        RectTransform tt = NewRt("Title", root);
        Place(tt, V(0.5f, 1), V(0.5f, 1), V(0.5f, 1), V(0, -10), V(tw, th));     // centred on screen
        Img(tt, title, Image.Type.Simple, Color.white, false);
        // icon inside the banner, clear of the pointed left end; text centred in the space to its right
        float isz = th * 0.5f, icx = th * 0.62f;
        RectTransform ti = NewRt("TrainBadge", tt);
        Place(ti, V(0, 0.5f), V(0, 0.5f), V(0.5f, 0.5f), V(icx, th * 0.04f), V(isz, isz));
        Img(ti, iTrain, Image.Type.Simple, Color.white, false).preserveAspect = true;
        RectTransform tl = NewRt("Text", tt);
        tl.anchorMin = V((icx + isz * 0.5f + 12f) / tw, 0.30f); tl.anchorMax = V((tw - th * 0.45f) / tw, 0.78f); tl.offsetMin = tl.offsetMax = Vector2.zero;
        var tx = AddText(tl, font, "LEVEL <color=#FFC21A>SELECTION</color>", 70, TextAnchor.MiddleCenter, Color.white, false);
        tx.supportRichText = true; tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 24; tx.resizeTextMaxSize = 64;
        tx.horizontalOverflow = HorizontalWrapMode.Wrap;
        var to = tl.gameObject.AddComponent<Outline>(); to.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); to.effectDistance = V(3, -3);

        // back
        Undo.SetTransformParent(tBack, root, "Move");
        tBack.gameObject.SetActive(true); tBack.localScale = Vector3.one;
        Place((RectTransform)tBack, V(0, 1), V(0, 1), V(0, 1), V(34, -26), V(124, 124 * back.rect.height / back.rect.width));
        Skin(tBack, back, Color.white); tBack.GetComponent<Image>().preserveAspect = true;
        foreach (Transform c in tBack) c.gameObject.SetActive(false);
        AddOnce<PressFeedback>(tBack);

        // cards
        float ch = 480f, cw = ch * sCardG.rect.width / sCardG.rect.height, gap = 36f;
        var slots = new Vector2[4];
        for (int s = 0; s < 4; s++) slots[s] = V((s - 1.5f) * (cw + gap), -20);
        var rts = new List<RectTransform>();
        for (int i = 0; i < cardsT.Count; i++)
        {
            Undo.SetTransformParent(cardsT[i], root, "Move");
            cardsT[i].gameObject.SetActive(true); cardsT[i].localScale = Vector3.one;
            Card(cardsT[i], i, cw, ch);
            rts.Add((RectTransform)cardsT[i]);
            ((RectTransform)cardsT[i]).anchoredPosition = slots[i % 4];
        }

        // arrows
        float aw = 118f, ah = aw * aL.rect.height / aL.rect.width;
        var bl = Arrow(root, "ArrowLeft", aL, V(0, 0.5f), V(aw * 0.5f + 26, -20), aw, ah);
        var br = Arrow(root, "ArrowRight", aR, V(1, 0.5f), V(-(aw * 0.5f + 26), -20), aw, ah);

        // page pill
        float pw = 340f, ph = pw * pill.rect.height / pill.rect.width;
        RectTransform pr = NewRt("PagePill", root);
        Place(pr, V(0.5f, 0), V(0.5f, 0), V(0.5f, 0), V(0, 56), V(pw, ph));
        Img(pr, pill, Image.Type.Simple, Color.white, false);
        int pages = Mathf.Max(1, Mathf.CeilToInt(cardsT.Count / 4f));
        var dots = new Image[pages];
        Sprite knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        for (int d = 0; d < pages; d++)
        {
            RectTransform dr = NewRt("Dot" + d, pr);
            Place(dr, V(0.5f, 0.68f), V(0.5f, 0.68f), V(0.5f, 0.5f), V((d - (pages - 1) * 0.5f) * 40f, 0), V(24, 24));
            dots[d] = Img(dr, knob, Image.Type.Simple, Color.white, false);
        }
        RectTransform pt = NewRt("PageText", pr);
        pt.anchorMin = V(0.2f, 0.12f); pt.anchorMax = V(0.8f, 0.5f); pt.offsetMin = pt.offsetMax = Vector2.zero;
        var ptx = AddText(pt, font, "1 / " + pages, 34, TextAnchor.MiddleCenter, Color.white, true);

        var pager = root.gameObject.AddComponent<LevelPager>();
        pager.cards = rts.ToArray(); pager.slots = slots; pager.pageText = ptx; pager.dots = dots;
        pager.prevButton = bl.gameObject; pager.nextButton = br.gameObject;
        UnityEventTools.AddPersistentListener(bl.onClick, pager.Prev);
        UnityEventTools.AddPersistentListener(br.onClick, pager.Next);

        root.SetAsFirstSibling();
        EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);
        Selection.activeGameObject = root.gameObject;
        FinishAll.Info("Level Selection", "Level Selection built from the final art. Save the scene (Ctrl+S).");
    }

    static int Order(string n)
    {
        int a = n.IndexOf('('); if (a < 0) return 0;
        int v; return int.TryParse(n.Substring(a + 1).TrimEnd(')'), out v) ? v : 0;
    }

    static Button Arrow(Transform parent, string name, Sprite s, Vector2 anchor, Vector2 pos, float w, float h)
    {
        RectTransform r = NewRt(name, parent);
        Place(r, anchor, anchor, V(0.5f, 0.5f), pos, V(w, h));
        var img = Img(r, s, Image.Type.Simple, Color.white, true);
        var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = img;
        r.gameObject.AddComponent<PressFeedback>();
        return b;
    }

    static void Card(Transform c, int index, float cw, float ch)
    {
        var r = (RectTransform)c;
        r.anchorMin = r.anchorMax = V(0.5f, 0.5f); r.pivot = V(0.5f, 0.5f); r.sizeDelta = V(cw, ch);
        var img = c.GetComponent<Image>(); if (img == null) img = c.gameObject.AddComponent<Image>();
        img.sprite = null; img.color = new Color(1, 1, 1, 0); img.raycastTarget = true;
        var btn = c.GetComponent<Button>(); if (btn != null) btn.targetGraphic = img;
        AddOnce<PressFeedback>(c);

        Transform lockT = c.Find("Lock"), playedT = c.Find("Played");
        if (lockT == null || playedT == null) { Debug.LogError(c.name + ": Lock / Played children missing."); return; }
        for (int i = c.childCount - 1; i >= 0; i--)
        {
            var ch2 = c.GetChild(i);
            if (ch2 != lockT && ch2 != playedT) Object.DestroyImmediate(ch2.gameObject);
        }
        foreach (var o in new[] { lockT, playedT })
        {
            for (int i = o.childCount - 1; i >= 0; i--) Object.DestroyImmediate(o.GetChild(i).gameObject);
            var rr = (RectTransform)o; Stretch(rr);
            var im = o.GetComponent<Image>(); if (im != null) { im.sprite = null; im.color = new Color(1, 1, 1, 0); im.raycastTarget = false; }
        }

        string num = (index + 1).ToString();
        // ---- base look: unlocked ----
        Window(c, photos[Mathf.Min(index, photos.Length - 1)], false);
        Frame(c, sCardG);
        Badge(c, sNumG, num);
        Strip(c, sStripG, "UNLOCKED", sCheck, null);
        // ---- locked overlay ----
        Window(lockT, null, true);
        Frame(lockT, sCardS);
        Badge(lockT, sNumD, num);
        Strip(lockT, sStripD, "LOCKED", sLock, null);
        // ---- completed overlay ----
        Strip(playedT, sStripG, "COMPLETED", sCheck, null);

        lockT.SetAsLastSibling(); playedT.SetAsLastSibling();
    }

    static void Window(Transform parent, Sprite photo, bool dim)
    {
        RectTransform mask = NewRt("PhotoMask", parent);
        mask.anchorMin = V(0.07f, 0.215f); mask.anchorMax = V(0.93f, 0.935f); mask.offsetMin = mask.offsetMax = Vector2.zero;
        mask.gameObject.AddComponent<RectMask2D>();
        if (dim)
        {
            RectTransform d = NewRt("Dim", mask); Stretch(d);
            Img(d, null, Image.Type.Simple, new Color(0.02f, 0.04f, 0.1f, 0.55f), false);
            return;
        }
        RectTransform ph = NewRt("Photo", mask); Stretch(ph);
        Img(ph, photo, Image.Type.Simple, photo != null ? Color.white : new Color(0.1f, 0.18f, 0.3f, 1f), false);
        if (photo != null)
        {
            var f = ph.gameObject.AddComponent<AspectRatioFitter>();
            f.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; f.aspectRatio = photo.rect.width / photo.rect.height;
        }
    }

    static void Frame(Transform parent, Sprite s)
    {
        RectTransform fr = NewRt("Frame", parent); Stretch(fr);
        Img(fr, s, Image.Type.Simple, Color.white, false);
    }

    static void Badge(Transform parent, Sprite s, string num)
    {
        RectTransform bd = NewRt("Badge", parent);
        float w = 170f;
        Place(bd, V(0.5f, 1), V(0.5f, 1), V(0.5f, 0.5f), V(0, 6), V(w, w * s.rect.height / s.rect.width));
        Img(bd, s, Image.Type.Simple, Color.white, false);
        RectTransform nt = NewRt("Number", bd);
        nt.anchorMin = V(0.2f, 0.12f); nt.anchorMax = V(0.8f, 0.88f); nt.offsetMin = nt.offsetMax = Vector2.zero;
        var t = AddText(nt, font, num, 64, TextAnchor.MiddleCenter, s == sNumG ? new Color(1f, 0.82f, 0.25f) : Color.white, false);
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 20; t.resizeTextMaxSize = 66;
        var o = nt.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); o.effectDistance = V(2, -2);
    }

    static void Strip(Transform parent, Sprite s, string text, Sprite icon, Sprite unused)
    {
        RectTransform st = NewRt("Strip", parent);
        st.anchorMin = V(0.085f, 0.075f); st.anchorMax = V(0.915f, 0.205f); st.offsetMin = st.offsetMax = Vector2.zero;
        Img(st, s, Image.Type.Simple, Color.white, false);
        if (icon != null)
        {
            RectTransform ic = NewRt("Icon", st);
            ic.anchorMin = V(0.07f, 0.1f); ic.anchorMax = V(0.27f, 0.9f); ic.offsetMin = ic.offsetMax = Vector2.zero;
            Img(ic, icon, Image.Type.Simple, Color.white, false).preserveAspect = true;
        }
        RectTransform tx = NewRt("Text", st);
        tx.anchorMin = V(icon != null ? 0.3f : 0.1f, 0.1f); tx.anchorMax = V(0.92f, 0.9f); tx.offsetMin = tx.offsetMax = Vector2.zero;
        var t = AddText(tx, font, text, 30, TextAnchor.MiddleCenter, Color.white, false);
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = 32;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        var o = tx.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); o.effectDistance = V(2, -2);
    }

    static Sprite SetupOptional(string file, int maxSize)
    {
        if (!System.IO.File.Exists(Dir + file)) return null;
        return Setup(file, maxSize);
    }

    // ---------------- helpers ----------------
    static Vector2 V(float x, float y) { return new Vector2(x, y); }
    static void Place(RectTransform r, Vector2 amin, Vector2 amax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        r.anchorMin = amin; r.anchorMax = amax; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size;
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
    static Transform Deep(Transform root, string n)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t != root && t.name == n) return t;
        return null;
    }
    static void Destroy(Transform parent, string childName)
    {
        Transform c = parent.Find(childName);
        if (c != null) Object.DestroyImmediate(c.gameObject);
    }
    static void AddOnce<T>(Transform t) where T : Component { if (t.GetComponent<T>() == null) t.gameObject.AddComponent<T>(); }

    static Sprite Setup(string file, int maxSize)
    {
        string path = Dir + file;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("Missing sprite file: " + path); return null; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.maxTextureSize = maxSize;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.spriteBorder = Vector4.zero;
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
}
