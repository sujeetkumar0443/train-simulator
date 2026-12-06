using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Mode + Level Screens
// Open the MainMenu scene, run this, then save. Existing Back / mode / level buttons (and their wiring)
// are kept and re-skinned. To go back: close the scene WITHOUT saving.
public static class BuildLevelSelect
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);

    [MenuItem("Train Simulator/Build New Mode + Level Screens")]
    public static void Build()
    {
        Sprite bg = Setup(Dir, "menu_bg2.jpg", 2048);
        Sprite sHeader = Setup(Dir, "header_bar.png", 2048);
        Sprite sPanel = SetupB(Dir, "panel_stats.png", 512, new Vector4(70, 70, 70, 70));
        Sprite sCard = SetupB(Dir, "thumb_card.png", 256, new Vector4(34, 34, 34, 34));
        Sprite sSel = SetupB(Dir, "thumb_sel.png", 256, new Vector4(34, 34, 34, 34));
        Sprite wGreen = Setup(Dir, "wbtn_green.png", 2048);
        Sprite wOrange = Setup(Dir, "wbtn_orange.png", 2048);
        Sprite tBack = Setup(Dir, "tile_back.png", 512);
        Sprite iLock = Setup(Dir, "ico_lock.png", 256);
        Sprite iCheck = Setup(Dir, "ico_check.png", 256);
        Sprite iTrain = Setup(Dir, "ico_train.png", 512);
        Sprite circle = Setup(Dir, "circle.png", 256);
        Sprite iGarage = Setup(Dir, "ico_garage.png", 512);
        Sprite picPick = SetupOptional(Dir, "mode_pick.png", 1024);
        Sprite picCargo = SetupOptional(Dir, "mode_cargo.png", 1024);
        foreach (var s in new[] { bg, sHeader, sPanel, sCard, sSel, wGreen, wOrange, tBack, iLock, iCheck, iTrain, iGarage, circle })
            if (s == null) { EditorUtility.DisplayDialog("Mode + Level", "Some sprites are missing. See Console.", "OK"); return; }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Transform mode = FindOne("ModeSelection"), level = FindOne("Level", "Canvas");
        if (mode == null || level == null) { EditorUtility.DisplayDialog("Mode + Level", "Could not find the ModeSelection / Level panels. Open the MainMenu scene.", "OK"); return; }

        BuildMode(mode, level, bg, sHeader, sPanel, wGreen, wOrange, tBack, iLock, iTrain, iGarage, picPick, picCargo, font);
        BuildLevels(level, mode, bg, sHeader, sCard, sSel, tBack, iLock, iCheck, circle, font);

        EditorSceneManager.MarkSceneDirty(mode.gameObject.scene);
        EditorUtility.DisplayDialog("Mode + Level",
            "Mode and Level screens built.\nTurn on ModeSelection / Level panels to preview them, then press Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }

    static Transform FindOne(string name, string parentName = null)
    {
        var found = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject) &&
                (parentName == null || (t.parent != null && t.parent.name == parentName))) found.Add(t);
        return found.Count == 1 ? found[0] : null;
    }

    // common: background, shade, header with title, back button
    static RectTransform Frame(Transform panel, string uiName, Sprite bg, Sprite sHeader, Sprite tBack, string titleRich, Font font, List<Transform> reused, Transform back)
    {
        var bgImg = panel.GetComponent<Image>();
        Undo.RecordObject(bgImg, "bg");
        bgImg.sprite = bg; bgImg.type = Image.Type.Simple; bgImg.color = Color.white; bgImg.preserveAspect = false;
        Transform old = panel.Find(uiName);
        if (old != null)
        {
            foreach (var t in reused) if (t != null && t.IsChildOf(old)) t.SetParent(panel, false);
            Undo.DestroyObjectImmediate(old.gameObject);
        }
        RectTransform ui = NewRt(uiName, panel);
        Undo.RegisterCreatedObjectUndo(ui.gameObject, uiName);
        Stretch(ui);
        RectTransform shade = NewRt("Shade", ui); Stretch(shade);
        Img(shade, null, Image.Type.Simple, new Color(0.01f, 0.03f, 0.1f, 0.62f), false);
        RectTransform header = NewRt("HeaderBar", ui);
        header.anchorMin = V(0, 1); header.anchorMax = V(1, 1); header.pivot = V(0.5f, 1);
        header.offsetMin = V(0, -120); header.offsetMax = V(0, 0);
        Img(header, sHeader, Image.Type.Simple, Color.white, false);
        RectTransform title = NewRt("Title", header);
        title.anchorMin = title.anchorMax = V(0.5f, 0.5f); title.pivot = V(0.5f, 0.5f);
        title.anchoredPosition = V(0, 2); title.sizeDelta = V(900, 90);
        var tt = AddText(title, font, titleRich, 56, TextAnchor.MiddleCenter, Color.white, false);
        tt.supportRichText = true;
        var o = title.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(3, -3);
        back.SetParent(ui, false);
        Tile(back, tBack, 24, 6, 100f);
        return ui;
    }

    static void BuildMode(Transform mode, Transform level, Sprite bg, Sprite sHeader, Sprite sPanel, Sprite wGreen, Sprite wOrange,
                          Sprite tBack, Sprite iLock, Sprite iTrain, Sprite iGarage, Sprite picPick, Sprite picCargo, Font font)
    {
        Transform back = Deep(mode, "Back");
        Transform pick = Deep(mode, "PickNdrop"), cargo = Deep(mode, "Cargo"), panelOld = Deep(mode, "Panel");
        if (back == null || pick == null || cargo == null) { Debug.LogError("ModeSelection: Back / PickNdrop / Cargo not found"); return; }
        var reused = new List<Transform> { back, pick, cargo };
        RectTransform ui = Frame(mode, "ModeUI", bg, sHeader, tBack, "SELECT <color=#FFC933>MODE</color>", font, reused, back);
        pick.SetParent(ui, false); cargo.SetParent(ui, false);
        if (panelOld != null) panelOld.gameObject.SetActive(false);

        const float cw = 520, ch = 700, gap = 70, y = 215;
        float x0 = (1920 - (2 * cw + gap)) / 2f;
        Card(pick, true, x0, y, cw, ch, sPanel, picPick, iTrain, "PICK & DROP", "Pick up passengers at the station and drop them at their destination.", wGreen, "PLAY", iLock, font);
        Card(cargo, false, x0 + cw + gap, y, cw, ch, sPanel, picCargo, iGarage, "CARGO", "Freight missions with heavy loads are on the way.", wOrange, "COMING SOON", iLock, font);

        // tapping PICK & DROP goes straight to the level screen
        var btn = pick.GetComponent<Button>();
        if (btn != null)
        {
            UnityEventTools.AddBoolPersistentListener(btn.onClick, mode.gameObject.SetActive, false);
            UnityEventTools.AddBoolPersistentListener(btn.onClick, level.gameObject.SetActive, true);
        }
        back.SetAsLastSibling();
    }

    static void Card(Transform root, bool active, float x, float y, float w, float h, Sprite frame, Sprite pic, Sprite fallbackIcon,
                     string title, string desc, Sprite btnArt, string btnLabel, Sprite iLock, Font font)
    {
        root.gameObject.SetActive(true);
        root.localScale = Vector3.one;
        TL((RectTransform)root, x, y, w, h);
        Skin(root, frame, Color.white);
        root.GetComponent<Image>().type = Image.Type.Sliced;
        foreach (Transform c in root) c.gameObject.SetActive(false);
        Destroy(root, "NewUI");
        RectTransform ui = NewRt("NewUI", root); Stretch(ui);
        // picture
        RectTransform pr = NewRt("Pic", ui);
        TL(pr, 26, 26, w - 52, 360);
        if (pic != null) Img(pr, pic, Image.Type.Simple, active ? Color.white : new Color(0.55f, 0.55f, 0.6f, 1f), false);
        else
        {
            Img(pr, null, Image.Type.Simple, new Color(0.08f, 0.16f, 0.34f, 1f), false);
            RectTransform ic = NewRt("Icon", pr);
            ic.anchorMin = ic.anchorMax = V(0.5f, 0.5f); ic.pivot = V(0.5f, 0.5f); ic.sizeDelta = V(220, 220);
            Img(ic, fallbackIcon, Image.Type.Simple, active ? Color.white : new Color(1, 1, 1, 0.5f), false).preserveAspect = true;
        }
        if (!active)
        {
            RectTransform lk = NewRt("Lock", pr);
            lk.anchorMin = lk.anchorMax = V(0.5f, 0.5f); lk.pivot = V(0.5f, 0.5f); lk.sizeDelta = V(150, 150);
            Img(lk, iLock, Image.Type.Simple, Color.white, false).preserveAspect = true;
        }
        RectTransform tt = NewRt("Title", ui);
        TLc(tt, w / 2, 436, w - 60, 60);
        AddText(tt, font, title, 46, TextAnchor.MiddleCenter, active ? Gold : new Color(0.75f, 0.78f, 0.85f), false);
        var o = tt.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(3, -3);
        RectTransform dd = NewRt("Desc", ui);
        TLc(dd, w / 2, 512, w - 80, 80);
        var dt = AddText(dd, font, desc, 22, TextAnchor.UpperCenter, new Color(0.88f, 0.92f, 1f), false);
        dt.horizontalOverflow = HorizontalWrapMode.Wrap;
        // pseudo button
        float bw = w - 90, sc = bw / btnArt.rect.width, bh = btnArt.rect.height * sc;
        RectTransform bt = NewRt("PlayArt", ui);
        TL(bt, 45, h - bh - 34, bw, bh);
        Img(bt, btnArt, Image.Type.Simple, active ? Color.white : new Color(1, 1, 1, 0.55f), false);
        RectTransform bl = NewRt("Label", bt);
        TLc(bl, 690 * sc, bh * 0.5f, 560 * sc, bh * 0.8f);
        var lt = AddText(bl, font, btnLabel, active ? 40 : 30, TextAnchor.MiddleCenter, Color.white, false);
        var lo = bl.gameObject.AddComponent<Outline>(); lo.effectColor = Navy; lo.effectDistance = V(2, -2);
        if (active) AddOnce<PressFeedback>(root);
    }

    static void BuildLevels(Transform level, Transform mode, Sprite bg, Sprite sHeader, Sprite sCard, Sprite sSel, Sprite tBack,
                            Sprite iLock, Sprite iCheck, Sprite circle, Font font)
    {
        Transform back = null;
        foreach (Transform c in level) if (c.name == "Back") back = c;
        if (back == null) back = Deep(level, "Back");
        Transform mid = Deep(level, "MidPanal");
        var cards = new List<Transform>();
        foreach (Transform t in level.GetComponentsInChildren<Transform>(true))
            if (t != level && t.name.StartsWith("Level") && t.GetComponent<Button>() != null) cards.Add(t);
        cards.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        if (back == null || cards.Count == 0) { Debug.LogError("Level: Back / level buttons not found"); return; }
        var reused = new List<Transform> { back }; reused.AddRange(cards);
        RectTransform ui = Frame(level, "LevelUI", bg, sHeader, tBack, "SELECT <color=#FFC933>LEVEL</color>", font, reused, back);
        if (mid != null) mid.gameObject.SetActive(false);

        int n = cards.Count;
        const float cw = 300, ch = 440, gap = 36;
        float total = n * cw + (n - 1) * gap;
        float x0 = (1920 - total) / 2f;
        for (int i = 0; i < n; i++)
        {
            Transform c = cards[i];
            c.SetParent(ui, false);
            c.gameObject.SetActive(true); c.localScale = Vector3.one;
            TL((RectTransform)c, x0 + i * (cw + gap), 300, cw, ch);
            Skin(c, sCard, Color.white);
            c.GetComponent<Image>().type = Image.Type.Sliced;
            var b = c.GetComponent<Button>();
            var cb = b.colors; cb.disabledColor = Color.white; cb.normalColor = Color.white; b.colors = cb;
            Transform lockT = null, playedT = null;
            foreach (Transform k in c) { if (k.name == "Lock") lockT = k; else if (k.name == "Played") playedT = k; }
            var junk = new List<Transform>();
            foreach (Transform k in c) if (k != lockT && k != playedT) junk.Add(k);
            foreach (var k in junk) Object.DestroyImmediate(k.gameObject);
            Destroy(c, "NewNumber"); Destroy(c, "NewLabel");
            RectTransform lab = NewRt("NewLabel", c);
            TLc(lab, cw / 2, 70, cw - 40, 50);
            AddText(lab, font, "LEVEL", 34, TextAnchor.MiddleCenter, new Color(0.75f, 0.86f, 1f), true);
            RectTransform num = NewRt("NewNumber", c);
            TLc(num, cw / 2, 215, cw - 40, 200);
            AddText(num, font, (i + 1).ToString(), 190, TextAnchor.MiddleCenter, Gold, false);
            var no = num.gameObject.AddComponent<Outline>(); no.effectColor = Navy; no.effectDistance = V(5, -5);
            // child 0 = Lock overlay, child 1 = Played badge (the MainMenu script toggles them by index)
            if (lockT == null) lockT = NewRt("Lock", c);
            if (playedT == null) playedT = NewRt("Played", c);
            ClearChildren(lockT); ClearChildren(playedT);
            lockT.SetParent(c, false); playedT.SetParent(c, false);
            var lr = (RectTransform)lockT; Stretch(lr);
            ResetGraphic(lockT, null, new Color(0.02f, 0.04f, 0.1f, 0.72f));
            RectTransform li = NewRt("Icon", lockT);
            li.anchorMin = li.anchorMax = V(0.5f, 0.5f); li.pivot = V(0.5f, 0.5f); li.sizeDelta = V(130, 130);
            Img(li, iLock, Image.Type.Simple, Color.white, false).preserveAspect = true;
            var pr = (RectTransform)playedT;
            pr.anchorMin = pr.anchorMax = V(1, 1); pr.pivot = V(0.5f, 0.5f); pr.anchoredPosition = V(-34, -34); pr.sizeDelta = V(84, 84);
            ResetGraphic(playedT, circle, new Color(0.25f, 0.8f, 0.3f, 1f));
            RectTransform pi = NewRt("Icon", playedT);
            Stretch(pi); pi.offsetMin = V(14, 14); pi.offsetMax = V(-14, -14);
            Img(pi, iCheck, Image.Type.Simple, Color.white, false).preserveAspect = true;
            lockT.SetSiblingIndex(0); playedT.SetSiblingIndex(1);
            AddOnce<PressFeedback>(c);
        }
        // the old MidPanal background is not used any more
        back.SetAsLastSibling();
    }

    static void ClearChildren(Transform t)
    {
        var l = new List<Transform>();
        foreach (Transform k in t) l.Add(k);
        foreach (var k in l) Object.DestroyImmediate(k.gameObject);
    }

    static void ResetGraphic(Transform t, Sprite s, Color c)
    {
        foreach (var comp in t.GetComponents<Behaviour>()) if (comp is Button) Object.DestroyImmediate(comp);
        var img = t.GetComponent<Image>(); if (img == null) img = t.gameObject.AddComponent<Image>();
        img.sprite = s; img.type = Image.Type.Simple; img.color = c; img.raycastTarget = false;
        // circle-ish look for the badge is handled by the sprite-less square; keep it simple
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
