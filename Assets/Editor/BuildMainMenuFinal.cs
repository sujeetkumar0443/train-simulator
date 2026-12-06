using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build Main Menu (final art)
// Open the MainMenu scene and run this (or run FINISH - MainMenu, which includes it).
// Existing buttons keep their onClick wiring; they are re-skinned and moved into the new layout.
// Every element is anchored to a screen edge, so it fits any phone width.
public static class BuildMainMenuFinal
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    const float PanelW = 760f;

    [MenuItem("Train Simulator/Build Main Menu (final art)")]
    public static void Build()
    {
        Sprite bg = Setup("mm_bg_menu.jpg", 2048);
        Sprite panel = Setup("mm_panel.png", 2048);
        Sprite logo = Setup("mm_logo.png", 2048);
        Sprite bOrange = Setup("mm_btn_orange.png", 2048);
        Sprite bBlue = Setup("mm_btn_blue.png", 2048);
        Sprite bPurple = Setup("mm_btn_purple.png", 2048);
        Sprite bTeal = Setup("mm_btn_teal.png", 2048);
        Sprite iPlay = Setup("mm_ico_play.png", 512);
        Sprite iTrain = Setup("mm_ico_train.png", 512);
        Sprite iRoute = Setup("mm_ico_route.png", 512);
        Sprite iGear = Setup("mm_ico_gear.png", 512);
        Sprite iGift = Setup("mm_ico_gift.png", 512);
        Sprite iTrophy = Setup("mm_ico_trophy.png", 512);
        Sprite iChart = Setup("mm_ico_chart.png", 512);
        Sprite iInfo = Setup("mm_ico_info.png", 512);
        Sprite dot = Setup("mm_dot_alert.png", 256);
        Sprite bar = Setup("mm_bar_currency.png", 2048);
        Sprite coin = Setup("mm_coin.png", 512);
        Sprite plus = Setup("mm_plus.png", 256);
        foreach (var s in new[] { bg, panel, logo, bOrange, bBlue, bPurple, bTeal, iPlay, iTrain, iRoute, iGear, iGift, iTrophy, iChart, iInfo, dot, bar, coin, plus })
            if (s == null) { FinishAll.Info("Main Menu", "Some mm_*.png sprites are missing from Assets/UIAssets/Menu. See Console."); return; }

        // ---- find panel + existing buttons ----
        var found = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "MainMenu" && t.parent != null && t.parent.name == "Canvas" && t.GetComponent<Image>() != null &&
                t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject))
                found.Add(t);
        if (found.Count != 1) { FinishAll.Info("Main Menu", "Expected exactly one Canvas/MainMenu panel, found " + found.Count + ". Open the MainMenu scene."); return; }
        Transform menu = found[0];

        Transform tProfile = menu.Find("Profile");
        Transform tStart = Deep(menu, "Start");
        Transform tSetting = Deep(menu, "Setting");
        Transform tRate = Deep(menu, "Rateus");
        Transform tPrivacy = Deep(menu, "PrivacyPOlicy");
        Transform tExit = Deep(menu, "Exit");
        Transform tCoin = Deep(menu, "Coinbar");
        Transform tDaily = menu.Find("DailyReward");
        if (tDaily == null) tDaily = Deep(menu, "DailyReward");
        string missing = "";
        if (tProfile == null) missing += "Profile ";
        if (tStart == null) missing += "Start ";
        if (tSetting == null) missing += "Setting ";
        if (tRate == null) missing += "Rateus ";
        if (tPrivacy == null) missing += "PrivacyPOlicy ";
        if (tExit == null) missing += "Exit ";
        if (tCoin == null) missing += "Coinbar ";
        if (tDaily == null) missing += "DailyReward ";
        if (missing != "") { FinishAll.Info("Main Menu", "Could not find: " + missing); return; }

        GameObject trainSel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "PLayerSelection" && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject)) { trainSel = t.gameObject; break; }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // panel background becomes a flat dark colour (the picture lives in HubNew/Bg)
        var bgImg = menu.GetComponent<Image>();
        Undo.RecordObject(bgImg, "Main menu bg");
        bgImg.sprite = null; bgImg.type = Image.Type.Simple; bgImg.color = new Color(0.03f, 0.06f, 0.12f, 1f);

        // ---- rebuild hub ----
        var all = new[] { tProfile, tStart, tSetting, tRate, tPrivacy, tExit, tCoin, tDaily };
        foreach (string hn in new[] { "HubUI", "HubNew" })
        {
            Transform old = menu.Find(hn);
            if (old == null) continue;
            foreach (var b in all) if (b.IsChildOf(old)) b.SetParent(menu, false);
            Undo.DestroyObjectImmediate(old.gameObject);
        }
        RectTransform hub = NewRt("HubNew", menu);
        Undo.RegisterCreatedObjectUndo(hub.gameObject, "HubNew");
        Stretch(hub);

        // background picture: fills the screen, crops mostly from the LEFT so the train stays visible
        RectTransform bgr = NewRt("Bg", hub);
        Stretch(bgr);
        bgr.pivot = V(0.8f, 0.5f);
        Img(bgr, bg, Image.Type.Simple, Color.white, false);
        var arf = bgr.gameObject.AddComponent<AspectRatioFitter>();
        arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        arf.aspectRatio = bg.rect.width / bg.rect.height;

        // left glass panel
        RectTransform pn = NewRt("LeftPanel", hub);
        Place(pn, V(0, 0), V(0, 1), V(0, 0.5f), V(-6, 0), V(PanelW, 0));
        pn.anchorMin = V(0, 0); pn.anchorMax = V(0, 1); pn.sizeDelta = V(PanelW, 0); pn.anchoredPosition = V(-6, 0);
        Img(pn, panel, Image.Type.Simple, Color.white, false);

        // logo (top-centre of the panel)
        RectTransform lg = NewRt("Logo", hub);
        Place(lg, V(0, 1), V(0, 1), V(0.5f, 1), V(PanelW * 0.46f, -34), V(600, 600 * logo.rect.height / logo.rect.width));
        Img(lg, logo, Image.Type.Simple, Color.white, false).preserveAspect = true;

        foreach (var b in all)
        {
            Undo.SetTransformParent(b, hub, "Move button");
            b.gameObject.SetActive(true);
            b.localScale = Vector3.one;
        }
        tProfile.gameObject.SetActive(false);

        // ---------- the four big buttons ----------
        float bw = 480f; float x = 56f; float y = 392f;
        float hOrange = 112f, hOther = 98f, gap = 24f;
        Button startBtn = tStart.GetComponent<Button>();

        BigButton(tStart, bOrange, iPlay, "PLAY", x, y, bw, hOrange, font, true); y += hOrange + gap;
        RectTransform ts = BigButton(NewBtn("TrainSelection", hub), bBlue, iTrain, "TRAIN SELECTION", x, y, bw, hOther, font, false); y += hOther + gap;
        if (trainSel != null)
        {
            var tb = ts.GetComponent<Button>();
            UnityEventTools.AddBoolPersistentListener(tb.onClick, trainSel.SetActive, true);
            UnityEventTools.AddBoolPersistentListener(tb.onClick, menu.gameObject.SetActive, false);
        }
        else { var r = ts.gameObject.AddComponent<ClickRelay>(); r.source = startBtn; Debug.LogWarning("PLayerSelection not found: TRAIN SELECTION button falls back to PLAY."); }
        RectTransform rt = BigButton(NewBtn("Routes", hub), bPurple, iRoute, "ROUTES", x, y, bw, hOther, font, false); y += hOther + gap;
        { var r = rt.gameObject.AddComponent<ClickRelay>(); r.source = startBtn; }
        BigButton(tSetting, bTeal, iGear, "SETTINGS", x, y, bw, hOther, font, false);

        // ---------- currency bar (top-right) ----------
        float bwid = 340f, bhei = bwid * bar.rect.height / bar.rect.width;
        var cr = (RectTransform)tCoin;
        Place(cr, V(1, 1), V(1, 1), V(1, 1), V(-36, -26), V(bwid, bhei));
        Skin(tCoin, bar, Color.white);
        foreach (Transform c in tCoin) c.gameObject.SetActive(c.name == "CoinText");
        Transform coinText = tCoin.Find("CoinText");
        if (coinText != null)
        {
            var r = (RectTransform)coinText;
            Place(r, V(0.5f, 0.5f), V(0.5f, 0.5f), V(0.5f, 0.5f), V(4, 0), V(bwid * 0.5f, bhei * 0.8f));
            StyleText(coinText.GetComponent<Text>(), font, 34, TextAnchor.MiddleCenter, new Color(1f, 0.92f, 0.45f));
            coinText.gameObject.SetActive(true);
        }
        Destroy(tCoin, "NewIcon"); Destroy(tCoin, "PlusHit");
        RectTransform ci = NewRt("NewIcon", tCoin);
        Place(ci, V(0, 0.5f), V(0, 0.5f), V(0.5f, 0.5f), V(bhei * 0.45f, 0), V(bhei * 1.05f, bhei * 1.05f));
        Img(ci, coin, Image.Type.Simple, Color.white, false).preserveAspect = true;
        RectTransform pl = NewRt("PlusHit", tCoin);
        Place(pl, V(1, 0.5f), V(1, 0.5f), V(0.5f, 0.5f), V(-bhei * 0.48f, 0), V(bhei * 0.78f, bhei * 0.78f));
        var plImg = Img(pl, plus, Image.Type.Simple, Color.white, true); plImg.preserveAspect = true;
        var plBtn = pl.gameObject.AddComponent<Button>(); plBtn.targetGraphic = plImg;
        pl.gameObject.AddComponent<PressFeedback>();
        var mm = Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
        if (mm != null) UnityEventTools.AddPersistentListener(plBtn.onClick, mm.rewarded);

        // ---------- bottom-right tiles ----------
        float ts2 = 128f, tgap = 18f, rx = -34f, by = 30f;
        Tile(tPrivacy, iInfo, rx, by, ts2); rx -= ts2 + tgap;
        Tile(tExit, iChart, rx, by, ts2); rx -= ts2 + tgap;
        Tile(tRate, iTrophy, rx, by, ts2); rx -= ts2 + tgap;
        Tile(tDaily, iGift, rx, by, ts2);
        Destroy(tDaily, "NewBadge");
        RectTransform bd = NewRt("NewBadge", tDaily);
        Place(bd, V(1, 1), V(1, 1), V(0.5f, 0.5f), V(-8, -8), V(46, 46));
        Img(bd, dot, Image.Type.Simple, Color.white, false).preserveAspect = true;
        AddOnce<UiPulse>(tDaily);

        // version
        RectTransform ver = NewRt("VersionText", hub);
        Place(ver, V(0, 0), V(0, 0), V(0, 0), V(70, 18), V(300, 34));
        AddText(ver, font, "v" + Application.version, 22, TextAnchor.LowerLeft, new Color(1f, 1f, 1f, 0.65f), true);

        foreach (string n in new[] { "AD", "MoreByUS", "TopBAr", "BottomBar" }) { Transform t = Deep(menu, n); if (t != null) t.gameObject.SetActive(false); }

        // draw order: Bg, panel, logo first; buttons on top
        bgr.SetAsFirstSibling(); pn.SetSiblingIndex(1); lg.SetSiblingIndex(2);

        EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
        Selection.activeGameObject = hub.gameObject;
        FinishAll.Info("Main Menu", "Main menu built from the final art.\nTurn on the MainMenu panel to preview, then Ctrl+S.");
    }

    // ---- big hexagon button (existing button is re-skinned, or a new one is passed in) ----
    static RectTransform BigButton(Transform b, Sprite art, Sprite icon, string label, float x, float y, float w, float h, Font font, bool pulse)
    {
        var r = (RectTransform)b;
        Place(r, V(0, 1), V(0, 1), V(0, 1), V(x, -y), V(w, h));
        b.localScale = Vector3.one;
        Skin(b, art, Color.white);
        foreach (Transform c in b) c.gameObject.SetActive(false);
        Destroy(b, "NewIcon"); Destroy(b, "NewLabel");
        if (b.GetComponent<Button>() == null) { var bt = b.gameObject.AddComponent<Button>(); bt.targetGraphic = b.GetComponent<Image>(); }
        float ih = h * 0.92f;
        RectTransform ic = NewRt("NewIcon", b);
        Place(ic, V(0, 0.5f), V(0, 0.5f), V(0.5f, 0.5f), V(h * 0.78f, 0), V(ih, ih));
        Img(ic, icon, Image.Type.Simple, Color.white, false).preserveAspect = true;
        RectTransform lb = NewRt("NewLabel", b);
        Place(lb, V(0, 0.5f), V(1, 0.5f), V(0.5f, 0.5f), V(h * 0.78f, 0), V(-h * 1.7f, h * 0.8f));
        lb.offsetMin = V(h * 1.35f, -h * 0.4f); lb.offsetMax = V(-h * 0.45f, h * 0.4f);
        var t = AddText(lb, font, label, 36, TextAnchor.MiddleCenter, Color.white, false);
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 16; t.resizeTextMaxSize = 40;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        var o = lb.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); o.effectDistance = V(2, -2);
        AddOnce<PressFeedback>(b);
        if (pulse) AddOnce<UiPulse>(b);
        return r;
    }

    static Transform NewBtn(string name, Transform parent)
    {
        RectTransform r = NewRt(name, parent);
        Undo.RegisterCreatedObjectUndo(r.gameObject, name);
        return r;
    }

    // octagon icon tile anchored bottom-right; x is measured leftwards from the right edge (negative)
    static void Tile(Transform b, Sprite s, float rx, float by, float size)
    {
        b.gameObject.SetActive(true);
        b.localScale = Vector3.one;
        Place((RectTransform)b, V(1, 0), V(1, 0), V(1, 0), V(rx, by), V(size, size));
        Skin(b, s, Color.white);
        b.GetComponent<Image>().preserveAspect = true;
        foreach (Transform c in b) c.gameObject.SetActive(false);
        AddOnce<PressFeedback>(b);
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
