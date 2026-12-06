using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Main Menu
// Open the MainMenu scene, run this, then save. Existing buttons (and their onClick wiring)
// are kept; they are re-skinned with the new art and moved into the new layout.
// To go back: close the scene WITHOUT saving.
public static class BuildMainMenu
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string KitDir = "Assets/UIAssets/Kit/";
    const string LogoPath = "Assets/UIAssets/Group 1f (1).png";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";

    // layout in 1920x1080 reference pixels (origin top-left)
    const float BtnW = 540f, BtnX = 1340f, BtnY0 = 140f, BtnPitch = 150f; // mode buttons
    const float PlayW = 600f, PlayX = 1290f, PlayY = 790f;
    const float TileSize = 112f;

    [MenuItem("Train Simulator/Build New Main Menu")]
    public static void Build()
    {
        Sprite bg = Setup(Dir, "menu_bg2.jpg", 2048);
        Sprite sCoinBar = Setup(Dir, "currency_bar.png", 2048);
        Sprite wBlue = Setup(Dir, "wbtn_blue.png", 2048);
        Sprite wOrange = Setup(Dir, "wbtn_orange.png", 2048);
        Sprite wPurple = Setup(Dir, "wbtn_purple.png", 2048);
        Sprite wRed = Setup(Dir, "wbtn_red.png", 2048);
        Sprite sPlay = Setup(Dir, "btn_play_yellow.png", 2048);
        Sprite sGift = Setup(Dir, "rewards_gift.png", 2048);
        Sprite iCtrl = Setup(Dir, "ico_controller.png", 512);
        Sprite iCal = Setup(Dir, "ico_calendar.png", 512);
        Sprite iTrain = Setup(Dir, "ico_train.png", 512);
        Sprite iGarage = Setup(Dir, "ico_garage.png", 512);
        Sprite gPlay = Setup(Dir, "icon_play_white.png", 256);
        Sprite gCoin = Setup(Dir, "g_coin.png", 256);
        Sprite tSettings = SetupOptional(Dir, "tile_settings.png", 512);
        if (tSettings == null) tSettings = Setup(Dir, "icon_settings.png", 256);
        Sprite tInfo = SetupOptional(Dir, "tile_privacy.png", 512);
        if (tInfo == null) tInfo = Setup(KitDir, "tile_info.png", 512);
        Sprite tStar = SetupOptional(Dir, "tile_star.png", 512);
        Sprite tPower = SetupOptional(Dir, "tile_power.png", 512);
        Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);

        foreach (var s in new[] { bg, sCoinBar, wBlue, wOrange, wPurple, wRed, sPlay, sGift, iCtrl, iCal, iTrain, iGarage, gPlay, gCoin, tSettings, tInfo, logo })
            if (s == null) { EditorUtility.DisplayDialog("Main Menu", "Some sprites are missing. See Console.", "OK"); return; }

        // ---- find the MainMenu panel ----
        var found = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "MainMenu" && t.parent != null && t.parent.name == "Canvas" && t.GetComponent<Image>() != null &&
                t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject))
                found.Add(t);
        if (found.Count != 1)
        {
            EditorUtility.DisplayDialog("Main Menu", "Expected exactly one Canvas/MainMenu panel, found " + found.Count + ". Open the MainMenu scene.", "OK");
            return;
        }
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
        if (missing != "") { EditorUtility.DisplayDialog("Main Menu", "Could not find: " + missing, "OK"); return; }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var bgImg = menu.GetComponent<Image>();
        Undo.RecordObject(bgImg, "Main menu bg");
        bgImg.sprite = bg; bgImg.type = Image.Type.Simple; bgImg.color = Color.white; bgImg.preserveAspect = false;

        // ---- hub root (rebuilt every run) ----
        var all = new[] { tProfile, tStart, tSetting, tRate, tPrivacy, tExit, tCoin, tDaily };
        Transform oldHub = menu.Find("HubUI");
        if (oldHub != null)
        {
            foreach (var b in all) if (b.IsChildOf(oldHub)) b.SetParent(menu, false);
            Undo.DestroyObjectImmediate(oldHub.gameObject);
        }
        RectTransform hub = NewRt("HubUI", menu);
        Undo.RegisterCreatedObjectUndo(hub.gameObject, "HubUI");
        Stretch(hub);

        RectTransform lg = NewRt("Logo", hub);
        TL(lg, 40, 150, 560, 208);
        Img(lg, logo, Image.Type.Simple, Color.white, false).preserveAspect = true;

        foreach (var b in all)
        {
            Undo.SetTransformParent(b, hub, "Move button");
            b.gameObject.SetActive(true);
            b.localScale = Vector3.one;
        }

        // profile bar is not part of this layout (object kept, just hidden)
        tProfile.gameObject.SetActive(false);

        // ================= COINS (top-right) =================
        float cs = 0.22f;
        var cr = (RectTransform)tCoin;
        cr.anchorMin = V(1, 1); cr.anchorMax = V(1, 1); cr.pivot = V(1, 1);
        cr.anchoredPosition = V(-30, -26); cr.sizeDelta = V(W(sCoinBar, cs), Hh(sCoinBar, cs));
        cr.localScale = Vector3.one;
        Skin(tCoin, sCoinBar, Color.white);
        HideChildrenExcept(tCoin, "CoinText");
        Transform coinText = tCoin.Find("CoinText");
        if (coinText != null)
        {
            var r = (RectTransform)coinText;
            r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0.5f, 0.5f);
            r.anchoredPosition = V(855 * cs, -205 * cs); r.sizeDelta = V(900 * cs, 150 * cs);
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
        else Debug.LogWarning("MainMenu component not found: the coin '+' button is not wired to the rewarded ad.");

        // ================= CORNER TILES (top-left) =================
        float tx = 40;
        Tile(tSetting, tSettings, tx, 22, font); tx += TileSize + 10;
        if (tStar != null) { Tile(tRate, tStar, tx, 22, font); tx += TileSize + 10; } else tRate.gameObject.SetActive(false);
        Tile(tPrivacy, tInfo, tx, 22, font); tx += TileSize + 10;
        if (tPower != null) { Tile(tExit, tPower, tx, 22, font); tx += TileSize + 10; } else tExit.gameObject.SetActive(false);

        // ================= PLAY (big yellow) =================
        float pl = PlayW / sPlay.rect.width;
        TL((RectTransform)tStart, PlayX, PlayY, W(sPlay, pl), Hh(sPlay, pl));
        Skin(tStart, sPlay, Color.white);
        HideChildren(tStart);
        Destroy(tStart, "NewIcon"); Destroy(tStart, "NewLabel");
        RectTransform pIc = NewRt("NewIcon", tStart);
        TLc(pIc, W(sPlay, pl) * 0.27f, Hh(sPlay, pl) * 0.5f, 84, 84);
        var pIm = Img(pIc, gPlay, Image.Type.Simple, new Color(0.04f, 0.1f, 0.3f, 1f), false); pIm.preserveAspect = true;
        RectTransform pLb = NewRt("NewLabel", tStart);
        TLc(pLb, W(sPlay, pl) * 0.58f, Hh(sPlay, pl) * 0.5f, 360, 120);
        AddText(pLb, font, "PLAY", 96, TextAnchor.MiddleCenter, new Color(0.04f, 0.1f, 0.3f, 1f), false);
        AddOnce<UiPulse>(tStart);

        // ================= MODE BUTTONS (right stack) =================
        Button startBtn = tStart.GetComponent<Button>();
        Button dailyBtn = tDaily.GetComponent<Button>();
        Destroy(hub, "ModeButtons");
        RectTransform stack = NewRt("ModeButtons", hub); Stretch(stack);
        float y = BtnY0;
        ModeButton(stack, "Career", "CAREER", wBlue, iCtrl, y, startBtn, font); y += BtnPitch;
        ModeButton(stack, "DailyReward2", "DAILY REWARD", wOrange, iCal, y, dailyBtn, font); y += BtnPitch;
        ModeButton(stack, "TrainSelection", "TRAIN SELECTION", wPurple, iTrain, y, startBtn, font); y += BtnPitch;
        ModeButton(stack, "Garage", "GARAGE", wRed, iGarage, y, startBtn, font);

        // ================= REWARDS (bottom-left gift) =================
        float gs = 0.20f;
        float gw = W(sGift, gs), gh = Hh(sGift, gs);
        TL((RectTransform)tDaily, 40, 1080 - 30 - gh, gw, gh);
        Skin(tDaily, sGift, Color.white);
        tDaily.GetComponent<Image>().preserveAspect = true;
        HideChildren(tDaily);
        Destroy(tDaily, "NewIcon"); Destroy(tDaily, "NewLabel"); Destroy(tDaily, "NewBadge");
        RectTransform rl = NewRt("NewLabel", tDaily);
        TLc(rl, gw * 0.5f, gh * 0.80f, gw * 0.8f, 34);
        AddText(rl, font, "REWARDS", 28, TextAnchor.MiddleCenter, Color.white, true);
        RectTransform bd = NewRt("NewBadge", tDaily);
        TLc(bd, gw * 0.79f, gh * 0.24f, 40, 40);
        AddText(bd, font, "!", 34, TextAnchor.MiddleCenter, Color.white, true);
        AddOnce<PressFeedback>(tDaily);

        // ================= VERSION =================
        RectTransform ver = NewRt("VersionText", hub);
        SetRect(ver, V(0, 0), V(0, 0), V(0, 0), V(300, 14), V(300, 36));
        AddText(ver, font, "v" + Application.version, 22, TextAnchor.LowerLeft, new Color(1f, 1f, 1f, 0.7f), true);

        // ================= hide the rest =================
        HideByName(menu, "AD");
        HideByName(menu, "MoreByUS");
        HideByName(menu, "TopBAr");
        HideByName(menu, "BottomBar");

        lg.SetAsFirstSibling();

        EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
        Selection.activeGameObject = hub.gameObject;
        EditorUtility.DisplayDialog("Main Menu",
            "New main menu built.\nTurn on the MainMenu panel to preview it, then press Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }

    // right-stack button: art + icon in the socket + label. Click is relayed to an existing button.
    static void ModeButton(Transform parent, string name, string label, Sprite art, Sprite icon, float y, Button target, Font font)
    {
        float sc = BtnW / art.rect.width;
        float w = W(art, sc), h = Hh(art, sc);
        RectTransform r = NewRt(name, parent);
        TL(r, BtnX, y, w, h);
        var img = Img(r, art, Image.Type.Simple, Color.white, true);
        var btn = r.gameObject.AddComponent<Button>(); btn.targetGraphic = img;
        var relay = r.gameObject.AddComponent<ClickRelay>(); relay.source = target;
        r.gameObject.AddComponent<PressFeedback>();
        RectTransform ic = NewRt("NewIcon", r);
        TLc(ic, 192 * sc, h * 0.5f, 78, 78);
        Img(ic, icon, Image.Type.Simple, Color.white, false).preserveAspect = true;
        RectTransform lb = NewRt("NewLabel", r);
        TLc(lb, 690 * sc, h * 0.5f, 560 * sc, h * 0.8f);
        var t = AddText(lb, font, label, 36, TextAnchor.MiddleCenter, Color.white, false);
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 18; t.resizeTextMaxSize = 38;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        var o = lb.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); o.effectDistance = V(2, -2);
    }

    // small silver corner tile (existing button re-skinned)
    static void Tile(Transform b, Sprite s, float x, float y, Font font)
    {
        b.gameObject.SetActive(true);
        b.localScale = Vector3.one;
        TL((RectTransform)b, x, y, TileSize, TileSize);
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
    static Sprite Setup(string dir, string file, int maxSize)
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
    // bottom-bar slot: transparent hit area + icon + caption
    static void Slot(Transform b, Transform tabs, float cx, float cy, Sprite icon, string label, Font font)
    {
        b.SetParent(tabs, false);
        b.gameObject.SetActive(true);
        b.localScale = Vector3.one;
        var r = (RectTransform)b;
        TLc(r, cx, cy, 150, 112);
        var img = b.GetComponent<Image>();
        if (img == null) img = b.gameObject.AddComponent<Image>();
        img.sprite = null; img.color = new Color(1, 1, 1, 0); img.raycastTarget = true;
        HideChildren(b);
        Destroy(b, "NewIcon"); Destroy(b, "NewLabel");
        RectTransform ic = NewRt("NewIcon", b);
        ic.anchorMin = ic.anchorMax = V(0.5f, 0.5f); ic.pivot = V(0.5f, 0.5f);
        ic.anchoredPosition = V(0, 14); ic.sizeDelta = V(58, 58);
        Img(ic, icon, Image.Type.Simple, Color.white, false).preserveAspect = true;
        RectTransform lb = NewRt("NewLabel", b);
        lb.anchorMin = lb.anchorMax = V(0.5f, 0.5f); lb.pivot = V(0.5f, 0.5f);
        lb.anchoredPosition = V(0, -36); lb.sizeDelta = V(150, 26);
        AddText(lb, font, label, 19, TextAnchor.MiddleCenter, Color.white, true);
        AddOnce<PressFeedback>(b);
    }
}
