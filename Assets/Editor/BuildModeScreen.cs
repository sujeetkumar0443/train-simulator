using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build Mode Selection (final art)
// Open the MainMenu scene and run this (FINISH - MainMenu includes it).
// PickNdrop, Cargo and Back keep their onClick wiring; they are re-skinned and moved into the new layout.
public static class BuildModeScreen
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";

    [MenuItem("Train Simulator/Build Mode Selection (final art)")]
    public static void Build()
    {
        Sprite bg = Setup("mm_bg_menu.jpg", 2048);
        Sprite title = Setup("ms_title.png", 2048);
        Sprite back = Setup("ms_back.png", 512);
        Sprite cardB = Setup("ms_card_blue.png", 2048);
        Sprite cardO = Setup("ms_card_orange.png", 2048);
        Sprite bPeople = Setup("ms_badge_people.png", 512);
        Sprite bCargo = Setup("ms_badge_cargo.png", 512);
        Sprite lockS = Setup("ms_lock.png", 512);
        Sprite soon = Setup("ms_soon.png", 1024);
        Sprite iTrain = Setup("mm_ico_train.png", 512);
        Sprite phPass = SetupOptional("ph_passenger.jpg", 2048);
        Sprite phCargo = SetupOptional("ph_cargo.jpg", 2048);
        foreach (var s in new[] { bg, title, back, cardB, cardO, bPeople, bCargo, lockS, soon, iTrain })
            if (s == null) { FinishAll.Info("Mode Selection", "Some sprites are missing from Assets/UIAssets/Menu. See Console."); return; }

        Transform ms = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "ModeSelection" && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject)) { ms = t; break; }
        if (ms == null) { FinishAll.Info("Mode Selection", "ModeSelection panel not found. Open the MainMenu scene."); return; }
        Transform tPick = Deep(ms, "PickNdrop"), tCargo = Deep(ms, "Cargo"), tBack = Deep(ms, "Back");
        if (tPick == null || tCargo == null || tBack == null) { FinishAll.Info("Mode Selection", "PickNdrop / Cargo / Back not found."); return; }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var keep = new[] { tPick, tCargo, tBack };
        foreach (string hn in new[] { "ModeNew", "ModeUI" })
        {
            Transform old = ms.Find(hn);
            if (old == null) continue;
            foreach (var b in keep) if (b.IsChildOf(old)) b.SetParent(ms, false);
            Undo.DestroyObjectImmediate(old.gameObject);
        }
        RectTransform root = NewRt("ModeNew", ms);
        Undo.RegisterCreatedObjectUndo(root.gameObject, "ModeNew");
        Stretch(root);
        root.gameObject.AddComponent<UiPopIn>();

        // background (envelope; crops from the left so the right side stays)
        RectTransform bgr = NewRt("Bg", root);
        Stretch(bgr); bgr.pivot = V(0.8f, 0.5f);
        Img(bgr, bg, Image.Type.Simple, new Color(0.85f, 0.85f, 0.9f, 1f), false);
        var arf = bgr.gameObject.AddComponent<AspectRatioFitter>();
        arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; arf.aspectRatio = bg.rect.width / bg.rect.height;

        foreach (var b in keep) { Undo.SetTransformParent(b, root, "Move"); b.gameObject.SetActive(true); b.localScale = Vector3.one; }

        // ---- title (top centre) ----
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
        var tx = AddText(tl, font, "MODE <color=#FFC21A>SELECTION</color>", 70, TextAnchor.MiddleCenter, Color.white, false);
        tx.supportRichText = true; tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 24; tx.resizeTextMaxSize = 64;
        tx.horizontalOverflow = HorizontalWrapMode.Wrap;
        var to = tl.gameObject.AddComponent<Outline>(); to.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); to.effectDistance = V(3, -3);

        // ---- back (top-left) ----
        var br = (RectTransform)tBack;
        Place(br, V(0, 1), V(0, 1), V(0, 1), V(34, -26), V(124, 124 * back.rect.height / back.rect.width));
        Skin(tBack, back, Color.white); tBack.GetComponent<Image>().preserveAspect = true;
        foreach (Transform c in tBack) c.gameObject.SetActive(false);
        AddOnce<PressFeedback>(tBack);

        // ---- cards ----
        float ch = 610f, cw = ch * cardB.rect.width / cardB.rect.height;
        Card(tPick, cardB, phPass, bPeople, "PICK AND DROP", new Color(0.04f, 0.1f, 0.25f), -cw * 0.5f - 34f, ch, cw, font, false, lockS, soon);
        Card(tCargo, cardO, phCargo, bCargo, "CARGO", new Color(0.12f, 0.1f, 0.1f), cw * 0.5f + 34f, ch, cw, font, true, lockS, soon);

        root.SetAsFirstSibling();
        // keep the ad-gate Panel (if any) above the new layout
        EditorSceneManager.MarkSceneDirty(ms.gameObject.scene);
        Selection.activeGameObject = root.gameObject;
        FinishAll.Info("Mode Selection", "Mode Selection built from the final art. Save the scene (Ctrl+S).");
    }

    static void Card(Transform b, Sprite frame, Sprite photo, Sprite badge, string label, Color fallback, float cx, float ch, float cw,
                     Font font, bool locked, Sprite lockS, Sprite soon)
    {
        var r = (RectTransform)b;
        Place(r, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(cx, -42), V(cw, ch));
        // invisible hit area keeps the existing Button working
        var img = b.GetComponent<Image>(); if (img == null) img = b.gameObject.AddComponent<Image>();
        img.sprite = null; img.color = new Color(1, 1, 1, 0); img.raycastTarget = true;
        for (int i = b.childCount - 1; i >= 0; i--) Object.DestroyImmediate(b.GetChild(i).gameObject);
        if (b.GetComponent<Button>() != null) b.GetComponent<Button>().targetGraphic = img;
        AddOnce<PressFeedback>(b);

        // photo inside the window
        RectTransform mask = NewRt("PhotoMask", b);
        mask.anchorMin = V(0.052f, 0.195f); mask.anchorMax = V(0.948f, 0.925f); mask.offsetMin = mask.offsetMax = Vector2.zero;
        mask.gameObject.AddComponent<RectMask2D>();
        RectTransform ph = NewRt("Photo", mask);
        Stretch(ph);
        var pi = Img(ph, photo, Image.Type.Simple, photo != null ? (locked ? new Color(0.55f, 0.55f, 0.6f, 1f) : Color.white) : fallback, false);
        if (photo != null)
        {
            var f = ph.gameObject.AddComponent<AspectRatioFitter>();
            f.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; f.aspectRatio = photo.rect.width / photo.rect.height;
        }
        // frame on top of the photo
        RectTransform fr = NewRt("Frame", b);
        Stretch(fr);
        Img(fr, frame, Image.Type.Simple, Color.white, false);

        // top tab badge
        float bwid = cw * 0.36f, bhei = bwid * badge.rect.height / badge.rect.width;
        RectTransform bd = NewRt("Badge", b);
        Place(bd, V(0.5f, 1), V(0.5f, 1), V(0.5f, 0.5f), V(0, 4), V(bwid, bhei));
        Img(bd, badge, Image.Type.Simple, Color.white, false);

        // name on the plate
        RectTransform lb = NewRt("Label", b);
        lb.anchorMin = V(0.16f, 0.05f); lb.anchorMax = V(0.84f, 0.185f); lb.offsetMin = lb.offsetMax = Vector2.zero;
        var t = AddText(lb, font, label, 56, TextAnchor.MiddleCenter, Color.white, false);
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 20; t.resizeTextMaxSize = 60;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        var o = lb.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); o.effectDistance = V(3, -3);

        if (locked)
        {
            RectTransform lk = NewRt("Lock", b);
            Place(lk, V(0.5f, 0.6f), V(0.5f, 0.6f), V(0.5f, 0.5f), V(0, 0), V(cw * 0.2f, cw * 0.2f * lockS.rect.height / lockS.rect.width));
            Img(lk, lockS, Image.Type.Simple, Color.white, false).preserveAspect = true;
            float sw = cw * 0.52f, sh = sw * soon.rect.height / soon.rect.width;
            RectTransform sn = NewRt("ComingSoon", b);
            Place(sn, V(0.5f, 0.3f), V(0.5f, 0.3f), V(0.5f, 0.5f), V(0, 0), V(sw, sh));
            Img(sn, soon, Image.Type.Simple, Color.white, false);
            // dark plate on the stripes, white one-line text: readable
            RectTransform plate = NewRt("Plate", sn);
            plate.anchorMin = V(0.15f, 0.24f); plate.anchorMax = V(0.85f, 0.76f); plate.offsetMin = plate.offsetMax = Vector2.zero;
            Img(plate, null, Image.Type.Simple, new Color(0.04f, 0.05f, 0.08f, 0.88f), false);
            RectTransform st = NewRt("Text", sn);
            st.anchorMin = V(0.17f, 0.26f); st.anchorMax = V(0.83f, 0.74f); st.offsetMin = st.offsetMax = Vector2.zero;
            var s2 = AddText(st, font, "COMING SOON", Mathf.RoundToInt(sw * 0.085f), TextAnchor.MiddleCenter, Color.white, false);
            s2.resizeTextForBestFit = false;
            s2.horizontalOverflow = HorizontalWrapMode.Overflow; s2.verticalOverflow = VerticalWrapMode.Overflow;
            var so = st.gameObject.AddComponent<Outline>(); so.effectColor = new Color(0f, 0f, 0f, 0.9f); so.effectDistance = V(2, -2);
        }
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
