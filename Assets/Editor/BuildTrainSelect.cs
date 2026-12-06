using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Train Selection
// Open the MainMenu scene, run this, then save. Existing Buy / Select / arrows / Back buttons (and their
// onClick wiring) are kept and re-skinned. To go back: close the scene WITHOUT saving.
public static class BuildTrainSelect
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string KitDir = "Assets/UIAssets/Kit/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    const float TileW = 120f;
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);

    [MenuItem("Train Simulator/Build New Train Selection")]
    public static void Build()
    {
        Sprite sCoinBar = Setup(Dir, "currency_bar.png", 2048);
        Sprite wGreen = Setup(Dir, "wbtn_green.png", 2048);
        Sprite wOrange = Setup(Dir, "wbtn_orange.png", 2048);
        Sprite wPurple = Setup(Dir, "wbtn_purple.png", 2048);
        Sprite iCheck = Setup(Dir, "ico_check.png", 256);
        Sprite iAd = Setup(Dir, "ico_ad.png", 256);
        Sprite gCoin = Setup(Dir, "g_coin.png", 256);
        Sprite sPanel = SetupB(Dir, "panel_stats.png", 512, new Vector4(70, 70, 70, 70));
        Sprite sTrack = Setup(Dir, "bar_track.png", 1024);
        Sprite sFill = Setup(Dir, "bar_fill.png", 1024);
        Sprite tBack = SetupOptional(Dir, "tile_back.png", 512); if (tBack == null) tBack = Setup(KitDir, "tile_back.png", 512);
        Sprite tLeft = SetupOptional(Dir, "tile_left.png", 512); if (tLeft == null) tLeft = Setup(KitDir, "tile_left.png", 512);
        Sprite tRight = SetupOptional(Dir, "tile_right.png", 512); if (tRight == null) tRight = Setup(KitDir, "tile_right.png", 512);

        foreach (var s in new[] { sCoinBar, wGreen, wOrange, wPurple, iCheck, iAd, gCoin, sPanel, sTrack, sFill, tBack, tLeft, tRight })
            if (s == null) { EditorUtility.DisplayDialog("Train Selection", "Some sprites are missing. See Console.", "OK"); return; }

        // ---- find the PLayerSelection panel ----
        var found = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "PLayerSelection" && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject)) found.Add(t);
        if (found.Count != 1)
        {
            EditorUtility.DisplayDialog("Train Selection", "Expected exactly one PLayerSelection panel, found " + found.Count + ". Open the MainMenu scene.", "OK");
            return;
        }
        Transform root = found[0];
        Transform tBuy = Deep(root, "Buy"), tSelect = Deep(root, "Select"), tL = Deep(root, "LEft"), tR = Deep(root, "Right"),
                  tBackBtn = Deep(root, "Back (1)"), tCoin = Deep(root, "Coinbar (1)"), tLock = Deep(root, "LockIMage"),
                  tPricebox = Deep(root, "pricebox"), tSide = Deep(root, "SideBars");
        string missing = "";
        if (tBuy == null) missing += "Buy "; if (tSelect == null) missing += "Select "; if (tL == null) missing += "LEft ";
        if (tR == null) missing += "Right "; if (tBackBtn == null) missing += "Back (1) "; if (tCoin == null) missing += "Coinbar (1) ";
        if (missing != "") { EditorUtility.DisplayDialog("Train Selection", "Could not find: " + missing, "OK"); return; }
        Transform reward = Deep(tBuy, "Reward");
        Transform priceT = Deep(root, "CoinText (1)");

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Stretch((RectTransform)root);
        Undo.RegisterCompleteObjectUndo(root.gameObject, "Train selection");

        // rebuild our own container (rescue the reused buttons first)
        Transform old = root.Find("TrainUI");
        var reused = new List<Transform> { tBackBtn, tCoin, tBuy, tSelect, tL, tR };
        if (old != null)
        {
            foreach (var t in reused) if (t != null && t.IsChildOf(old)) t.SetParent(root, false);
            if (priceT != null && priceT.IsChildOf(old)) priceT.SetParent(tBuy, false);
            Undo.DestroyObjectImmediate(old.gameObject);
        }
        RectTransform ui = NewRt("TrainUI", root);
        Undo.RegisterCreatedObjectUndo(ui.gameObject, "TrainUI");
        Stretch(ui);
        foreach (var t in reused) if (t != null) t.SetParent(ui, false);

        // old picture-based stats and old price box are not used any more
        if (tSide != null) tSide.gameObject.SetActive(false);
        if (priceT != null) priceT.SetParent(tBuy, false);
        if (tPricebox != null) tPricebox.gameObject.SetActive(false);

        var vsel = Object.FindFirstObjectByType<VehicleSelection>(FindObjectsInactive.Include);

        // thumbnails of the trains (rendered once without the environment)
        CaptureTrainThumbs.Capture(true);
        int nTrains = 4;
        if (vsel != null && vsel.Vehicle != null && vsel.Vehicle.Length > 0) nTrains = vsel.Vehicle.Length;

        Sprite sHeader = Setup(Dir, "header_bar.png", 2048);
        Sprite gradV = Setup(Dir, "grad_v.png", 256);
        Sprite gradH = Setup(Dir, "grad_h.png", 256);
        Sprite sRow = SetupB(Dir, "row_card.png", 256, new Vector4(30, 30, 30, 30));
        Sprite sThumbCard = SetupB(Dir, "thumb_card.png", 256, new Vector4(34, 34, 34, 34));
        Sprite sThumbSel = SetupB(Dir, "thumb_sel.png", 256, new Vector4(34, 34, 34, 34));
        Sprite[] icons = {
            SetupOptional(Dir, "spec_speed.png", 256), SetupOptional(Dir, "spec_power.png", 256),
            SetupOptional(Dir, "spec_accel.png", 256), SetupOptional(Dir, "spec_brake.png", 256) };

        // ---- background shading (draws first = behind everything else) ----
        RectTransform shB = NewRt("ShadeBottom", ui);
        shB.anchorMin = V(0, 0); shB.anchorMax = V(1, 0); shB.pivot = V(0.5f, 0); shB.offsetMin = V(0, 0); shB.offsetMax = V(0, 420);
        Img(shB, gradV, Image.Type.Simple, Color.white, false);
        RectTransform shL = NewRt("ShadeLeft", ui);
        shL.anchorMin = V(0, 0); shL.anchorMax = V(0.42f, 1); shL.pivot = V(0, 0.5f); shL.offsetMin = V(0, 0); shL.offsetMax = V(0, 0);
        Img(shL, gradH, Image.Type.Simple, Color.white, false);

        // ================= HEADER BAR =================
        RectTransform header = NewRt("HeaderBar", ui);
        header.anchorMin = V(0, 1); header.anchorMax = V(1, 1); header.pivot = V(0.5f, 1);
        header.offsetMin = V(0, -120); header.offsetMax = V(0, 0);
        Img(header, sHeader, Image.Type.Simple, Color.white, false);
        RectTransform title = NewRt("Title", header);
        TLc(title, 960, 56, 900, 90);
        title.anchorMin = title.anchorMax = V(0.5f, 0.5f); title.anchoredPosition = V(0, 2);
        var tt = AddText(title, font, "TRAIN <color=#FFC933>SELECTION</color>", 56, TextAnchor.MiddleCenter, Color.white, false);
        tt.supportRichText = true;
        var tto = title.gameObject.AddComponent<Outline>(); tto.effectColor = Navy; tto.effectDistance = V(3, -3);
        header.SetAsFirstSibling(); shL.SetAsFirstSibling(); shB.SetAsFirstSibling();

        // ================= BACK / COINS (inside the header) =================
        Tile(tBackBtn, tBack, 24, 6, 100f);

        float cs = 0.22f;
        var cr = (RectTransform)tCoin;
        cr.anchorMin = V(1, 1); cr.anchorMax = V(1, 1); cr.pivot = V(1, 1);
        cr.anchoredPosition = V(-30, -18); cr.sizeDelta = V(W(sCoinBar, cs), Hh(sCoinBar, cs)); cr.localScale = Vector3.one;
        Skin(tCoin, sCoinBar, Color.white);
        HideChildrenExcept(tCoin, "CoinText");
        Transform coinText = tCoin.Find("CoinText");
        if (coinText != null)
        {
            var r = (RectTransform)coinText;
            r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0.5f, 0.5f);
            r.anchoredPosition = V(855 * cs, -205 * cs); r.sizeDelta = V(900 * cs, 150 * cs); r.localScale = Vector3.one;
            StyleText(coinText.GetComponent<Text>(), font, 32, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.4f));
            coinText.gameObject.SetActive(true);
        }
        Destroy(tCoin, "NewIcon"); Destroy(tCoin, "PlusHit");
        RectTransform coinIcon = NewRt("NewIcon", tCoin);
        TLc(coinIcon, 225 * cs, 205 * cs, 270 * cs, 270 * cs);
        Img(coinIcon, gCoin, Image.Type.Simple, Color.white, false).preserveAspect = true;
        RectTransform plus = NewRt("PlusHit", tCoin);
        TLc(plus, 1455 * cs, 220 * cs, 270 * cs, 270 * cs);
        var plusImg = Img(plus, null, Image.Type.Simple, new Color(1, 1, 1, 0), true);
        var plusBtn = plus.gameObject.AddComponent<Button>(); plusBtn.targetGraphic = plusImg;
        plus.gameObject.AddComponent<PressFeedback>();
        var mm = Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
        if (mm != null) UnityEventTools.AddPersistentListener(plusBtn.onClick, mm.rewarded);

        // ================= TRAIN NAME =================
        RectTransform nameRt = NewRt("TrainName", ui);
        TLc(nameRt, 960, 172, 900, 70);
        Text nameText = AddText(nameRt, font, "TRAIN 1", 48, TextAnchor.MiddleCenter, new Color(1f, 0.86f, 0.3f), false);
        var no = nameRt.gameObject.AddComponent<Outline>(); no.effectColor = Navy; no.effectDistance = V(3, -3);

        // ================= STATS PANEL (left) =================
        const float px = 40, py = 170, pw = 540, ph = 500;
        RectTransform panel = NewRt("StatsPanel", ui);
        TL(panel, px, py, pw, ph);
        Img(panel, sPanel, Image.Type.Sliced, Color.white, false);
        RectTransform head = NewRt("Header", panel);
        TLc(head, pw / 2, 52, pw - 80, 56);
        AddText(head, font, "TRAIN <color=#FFC933>SPECS</color>", 34, TextAnchor.MiddleCenter, Color.white, false).supportRichText = true;
        var hOut = head.gameObject.AddComponent<Outline>(); hOut.effectColor = Navy; hOut.effectDistance = V(2, -2);
        string[] labels = { "SPEED", "POWER", "ACCELERATION", "BRAKING" };
        var values = new Text[4]; var fills = new Image[4];
        for (int i = 0; i < 4; i++)
        {
            float ry = 96 + i * 96;               // card top
            RectTransform card = NewRt("Row" + i, panel);
            TL(card, 28, ry, pw - 56, 86);
            Img(card, sRow, Image.Type.Sliced, Color.white, false);
            float tx = 24;
            if (icons[i] != null)
            {
                RectTransform ic = NewRt("Icon", card);
                TLc(ic, 52, 43, 66, 66);
                Img(ic, icons[i], Image.Type.Simple, Color.white, false).preserveAspect = true;
                tx = 100;
            }
            RectTransform lb = NewRt("Label", card);
            TL(lb, tx, 8, 260, 32);
            AddText(lb, font, labels[i], 24, TextAnchor.MiddleLeft, Color.white, true);
            RectTransform vl = NewRt("Value", card);
            TL(vl, pw - 56 - 24 - 200, 8, 200, 32);
            values[i] = AddText(vl, font, "-", 24, TextAnchor.MiddleRight, Gold, true);
            RectTransform tr = NewRt("Track", card);
            TL(tr, tx, 50, pw - 56 - tx - 24, 24);
            Img(tr, sTrack, Image.Type.Simple, Color.white, false);
            RectTransform fl = NewRt("Fill", tr);
            Stretch(fl);
            var fi = Img(fl, sFill, Image.Type.Filled, Color.white, false);
            fi.fillMethod = Image.FillMethod.Horizontal; fi.fillOrigin = 0; fi.fillAmount = 0;
            fills[i] = fi;
        }
        var stats = panel.gameObject.AddComponent<TrainStatsPanel>();
        stats.nameText = nameText; stats.counterText = null; stats.valueTexts = values; stats.fills = fills;
        stats.trainCount = nTrains;

        // ================= THUMBNAIL STRIP (bottom) =================
        const float sx = 40, sy = 910, sw = 1250, sh = 150;
        RectTransform strip = NewRt("ThumbStrip", ui);
        TL(strip, sx, sy, sw, sh);
        Img(strip, sPanel, Image.Type.Sliced, new Color(1, 1, 1, 0.95f), false);
        Tile(tL, tLeft, 14, 28, 90f); tL.SetParent(strip, false); TL((RectTransform)tL, 14, 30, 90, 90);
        Tile(tR, tRight, sw - 14 - 90, 28, 90f); tR.SetParent(strip, false); TL((RectTransform)tR, sw - 14 - 90, 30, 90, 90);
        float cardW = 230, cardH = 130, gap = 18;
        float total = nTrains * cardW + (nTrains - 1) * gap;
        float cx0 = 118 + ((sw - 236) - total) / 2f;
        var tBtns = new Button[nTrains]; var tPics = new Image[nTrains];
        var tSel = new GameObject[nTrains]; var tLockTags = new GameObject[nTrains];
        for (int i = 0; i < nTrains; i++)
        {
            RectTransform cd = NewRt("Thumb" + i, strip);
            TL(cd, cx0 + i * (cardW + gap), 10, cardW, cardH);
            var cdImg = Img(cd, sThumbCard, Image.Type.Sliced, Color.white, true);
            tBtns[i] = cd.gameObject.AddComponent<Button>(); tBtns[i].targetGraphic = cdImg;
            cd.gameObject.AddComponent<PressFeedback>();
            Sprite tsp = AssetDatabase.LoadAssetAtPath<Sprite>(CaptureTrainThumbs.OutDir + "thumb_" + i + ".png");
            RectTransform pic = NewRt("Pic", cd);
            TLc(pic, cardW / 2, cardH / 2 + 2, cardW - 14, cardH - 18);
            var pi = Img(pic, tsp, Image.Type.Simple, tsp != null ? Color.white : new Color(1, 1, 1, 0), false); pi.preserveAspect = true;
            tPics[i] = pi;
            RectTransform num = NewRt("Num", cd);
            TL(num, 14, 6, 60, 30);
            AddText(num, font, (i + 1).ToString(), 24, TextAnchor.MiddleLeft, Color.white, true);
            RectTransform frame = NewRt("Selected", cd); Stretch(frame);
            Img(frame, sThumbSel, Image.Type.Sliced, Color.white, false);
            tSel[i] = frame.gameObject;
            RectTransform lk = NewRt("Locked", cd);
            TL(lk, cardW - 130, cardH - 40, 120, 32);
            string pr = (vsel != null && vsel.VehiclePrice != null && i < vsel.VehiclePrice.Length) ? vsel.VehiclePrice[i].ToString() : "";
            AddText(lk, font, pr, 24, TextAnchor.MiddleRight, Gold, true);
            tLockTags[i] = lk.gameObject;
        }
        var thumbs = strip.gameObject.AddComponent<TrainThumbs>();
        thumbs.sel = vsel; thumbs.buttons = tBtns; thumbs.pics = tPics; thumbs.selectedFrames = tSel; thumbs.lockedTags = tLockTags;

        // ================= ACTION BUTTONS (bottom-right) =================
        const float bx = 1340, by = 890, bw = 540;
        WideButton(tSelect, wGreen, bx, by, bw, font, "SELECT", 38, iCheck, null);
        WideButton(tBuy, wOrange, bx, by, bw, font, null, 38, gCoin, priceT);
        if (reward != null)
        {
            var rr = (RectTransform)reward;
            reward.SetParent(tBuy, false);
            float sc = bw / wPurple.rect.width;
            rr.anchorMin = rr.anchorMax = V(0, 1); rr.pivot = V(0, 1);
            rr.anchoredPosition = V(0, 150); rr.sizeDelta = V(W(wPurple, sc), Hh(wPurple, sc)); rr.localScale = Vector3.one;
            Skin(reward, wPurple, Color.white);
            HideChildren(reward);
            AddSocketIcon(reward, iAd, 192 * sc, Hh(wPurple, sc) * 0.5f);
            AddLabel(reward, font, "FREE", 38, 690 * sc, Hh(wPurple, sc), 560 * sc, true);
            AddOnce<PressFeedback>(reward);
            reward.gameObject.SetActive(true);
        }
        if (priceT != null) priceT.SetAsLastSibling();
        tBuy.SetAsLastSibling(); tSelect.SetAsLastSibling(); tCoin.SetAsLastSibling(); tBackBtn.SetAsLastSibling();

        // ================= NOT ENOUGH COINS toast =================
        RectTransform toast = NewRt("NotEnoughMsg", ui);
        TLc(toast, 1610, 850, 540, 60);
        AddText(toast, font, "NOT ENOUGH COINS", 36, TextAnchor.MiddleCenter, new Color(1f, 0.4f, 0.35f), false);
        var to = toast.gameObject.AddComponent<Outline>(); to.effectColor = Navy; to.effectDistance = V(2, -2);
        toast.gameObject.SetActive(false);
        if (vsel != null) { Undo.RecordObject(vsel, "notEnoughMsg"); vsel.notEnoughMsg = toast.gameObject; EditorUtility.SetDirty(vsel); }

        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
        Selection.activeGameObject = ui.gameObject;
        EditorUtility.DisplayDialog("Train Selection",
            "New train selection built.\nTurn on the PLayerSelection panel to preview it, then press Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }

    // an existing button re-skinned as a wide slanted button (art + icon in socket + label)
    static void WideButton(Transform b, Sprite art, float x, float y, float w, Font font, string label, int size, Sprite icon, Transform priceText)
    {
        float sc = w / art.rect.width, h = Hh(art, sc);
        b.gameObject.SetActive(true);
        TL((RectTransform)b, x, y, w, h);
        b.localScale = Vector3.one;
        Skin(b, art, Color.white);
        foreach (Transform c in b) if (c != priceText && c.name != "Reward") c.gameObject.SetActive(false);
        Destroy(b, "NewIcon"); Destroy(b, "NewLabel");
        AddSocketIcon(b, icon, 192 * sc, h * 0.5f);
        if (priceText == null) AddLabel(b, font, label, size, 690 * sc, h, 560 * sc, true);
        else
        {
            // two lines: small BUY above, price number below (the game script writes the number)
            RectTransform bl = NewRt("NewLabel", b);
            TLc(bl, 690 * sc, h * 0.30f, 560 * sc, h * 0.4f);
            AddText(bl, font, "BUY", 26, TextAnchor.MiddleCenter, Color.white, false);
            var o = bl.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(2, -2);
            var r = (RectTransform)priceText;
            r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0.5f, 0.5f);
            r.anchoredPosition = V(690 * sc, -h * 0.66f); r.sizeDelta = V(560 * sc, h * 0.5f); r.localScale = Vector3.one;
            StyleText(priceText.GetComponent<Text>(), font, 40, TextAnchor.MiddleCenter, Gold);
            priceText.gameObject.SetActive(true);
        }
        AddOnce<PressFeedback>(b);
    }
    static void AddSocketIcon(Transform parent, Sprite icon, float cx, float cy)
    {
        RectTransform ic = NewRt("NewIcon", parent);
        TLc(ic, cx, cy, 78, 78);
        Img(ic, icon, Image.Type.Simple, Color.white, false).preserveAspect = true;
    }
    static void AddLabel(Transform parent, Font font, string text, int size, float cx, float h, float w, bool outline)
    {
        RectTransform lb = NewRt("NewLabel", parent);
        TLc(lb, cx, h * 0.5f, w, h * 0.8f);
        AddText(lb, font, text, size, TextAnchor.MiddleCenter, Color.white, false);
        var o = lb.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(2, -2);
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
