using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Settings + Exit + Daily Reward
// Open the MainMenu scene, run this, then Ctrl+S. Existing buttons (and their wiring) are kept and re-skinned.
// To go back: close the scene WITHOUT saving.
public static class BuildPopups
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);
    static readonly Color Pale = new Color(0.62f, 0.78f, 1f, 1f);

    [MenuItem("Train Simulator/Build New Settings + Exit + Daily Reward")]
    public static void Build()
    {
        Sprite bg = Setup(Dir, "menu_bg2.jpg", 2048);
        Sprite sHeader = Setup(Dir, "header_bar.png", 2048);
        Sprite sPanel = SetupB(Dir, "panel_stats.png", 512, new Vector4(70, 70, 70, 70));
        Sprite sRow = SetupB(Dir, "row_card.png", 256, new Vector4(30, 30, 30, 30));
        Sprite sDay = SetupB(Dir, "day_card.png", 256, new Vector4(34, 34, 34, 34));
        Sprite sToday = SetupB(Dir, "day_today.png", 256, new Vector4(34, 34, 34, 34));
        Sprite wGreen = Setup(Dir, "wbtn_green.png", 2048);
        Sprite wOrange = Setup(Dir, "wbtn_orange.png", 2048);
        Sprite wRed = Setup(Dir, "wbtn_red.png", 2048);
        Sprite tBack = Setup(Dir, "tile_back.png", 512);
        Sprite iLock = Setup(Dir, "ico_lock.png", 256);
        Sprite iCheck = Setup(Dir, "ico_check.png", 256);
        Sprite iAd = Setup(Dir, "ico_ad.png", 256);
        Sprite iMusic = Setup(Dir, "ico_music.png", 256);
        Sprite iSound = Setup(Dir, "ico_sound.png", 256);
        Sprite iStar = Setup(Dir, "ico_star.png", 256);
        Sprite tOn = Setup(Dir, "toggle_on.png", 256);
        Sprite tOff = Setup(Dir, "toggle_off.png", 256);
        Sprite gCoin = Setup(Dir, "g_coin.png", 256);
        Sprite iTrain = Setup(Dir, "ico_train.png", 512);
        Sprite iExit = Setup(Dir, "ico_exit.png", 256);
        foreach (var s in new[] { bg, sHeader, sPanel, sRow, sDay, sToday, wGreen, wOrange, wRed, tBack, iLock, iCheck, iAd, iMusic, iSound, iStar, tOn, tOff, gCoin, iTrain, iExit })
            if (s == null) { EditorUtility.DisplayDialog("Popups", "Some sprites are missing. See Console.", "OK"); return; }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Transform setting = FindOne("Setting", "Canvas"), exit = FindOne("Exit", "Canvas"), daily = FindOne("DailyReward", "Canvas");
        if (setting == null || exit == null || daily == null) { EditorUtility.DisplayDialog("Popups", "Could not find the Setting / Exit / DailyReward panels. Open the MainMenu scene.", "OK"); return; }

        BuildSetting(setting, sPanel, sRow, wGreen, iMusic, iSound, iCheck, tOn, tOff, font);
        BuildExit(exit, sPanel, wGreen, wOrange, wRed, iStar, iTrain, iExit, font);
        BuildDaily(daily, bg, sHeader, sPanel, sRow, sDay, sToday, wOrange, tBack, iLock, iCheck, iAd, gCoin, font);

        EditorSceneManager.MarkSceneDirty(setting.gameObject.scene);
        EditorUtility.DisplayDialog("Popups",
            "Settings, Exit and Daily Reward built.\nTurn the three panels on to preview them, then press Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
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

    // ---------------- SETTINGS ----------------
    static void BuildSetting(Transform panel, Sprite sPanel, Sprite sRow, Sprite wGreen, Sprite iMusic, Sprite iSound, Sprite iCheck,
                             Sprite tOn, Sprite tOff, Font font)
    {
        Transform oldMid = panel.Find("MIdPanal");
        Transform save = Deep(panel, "Save"), music = Deep(panel, "Music"), musicG = Deep(panel, "MusicGreen"),
                  sound = Deep(panel, "Sound"), soundG = Deep(panel, "SoundGreen");
        if (save == null || music == null || musicG == null || sound == null || soundG == null) { Debug.LogError("Setting: buttons not found"); return; }
        var reused = new List<Transform> { save, music, musicG, sound, soundG };
        const float W = 1000, H = 640;
        RectTransform box = Popup(panel, reused, W, H, sPanel, "SETTINGS", font);
        if (oldMid != null) oldMid.gameObject.SetActive(false);

        string[] names = { "MUSIC", "SOUND" };
        Sprite[] icons = { iMusic, iSound };
        for (int i = 0; i < 2; i++)
        {
            float y = 170 + i * 150;
            RectTransform row = NewRt("Row" + i, box);
            TL(row, 60, y, W - 120, 125);
            Img(row, sRow, Image.Type.Sliced, Color.white, false);
            Icon(row, icons[i], 28, 22, 80, 80, Color.white);
            Label(row, font, names[i], 52, TextAnchor.MiddleLeft, Color.white, 140, 0, 400, 125);
        }
        float tx = W - 60 - 40 - 190, ty0 = 170 + 17;
        Btn(music, box, tOff, null, 0, tx, ty0, 190, 95, font);
        Btn(musicG, box, tOn, null, 0, tx, ty0, 190, 95, font);
        Btn(sound, box, tOff, null, 0, tx, ty0 + 150, 190, 95, font);
        Btn(soundG, box, tOn, null, 0, tx, ty0 + 150, 190, 95, font);
        Btn(save, box, wGreen, "SAVE", 64, (W - 440) / 2f, 485, 440, 115, font, iCheck);
    }

    // ---------------- EXIT ----------------
    static void BuildExit(Transform panel, Sprite sPanel, Sprite wGreen, Sprite wOrange, Sprite wRed, Sprite iStar, Sprite iTrain, Sprite iExit, Font font)
    {
        Transform oldMid = panel.Find("Midpanal");
        Transform yes = Deep(panel, "Yes"), no = Deep(panel, "No"), rate = Deep(panel, "Rateus");
        if (yes == null || no == null || rate == null) { Debug.LogError("Exit: buttons not found"); return; }
        var reused = new List<Transform> { yes, no, rate };
        const float W = 960, H = 560;
        RectTransform box = Popup(panel, reused, W, H, sPanel, "QUIT <color=#FFC933>GAME?</color>", font);
        if (oldMid != null) oldMid.gameObject.SetActive(false);
        Label(box, font, "Are you sure you want to exit?", 36, TextAnchor.MiddleCenter, Pale, 0, 130, W, 60);
        Btn(rate, box, wOrange, "RATE US", 56, (W - 520) / 2f, 210, 520, 105, font, iStar);
        Btn(no, box, wGreen, "STAY", 56, 60, 355, 380, 115, font, iTrain);
        Btn(yes, box, wRed, "EXIT", 56, W - 60 - 380, 355, 380, 115, font, iExit);
    }

    // ---------------- DAILY REWARD ----------------
    static void BuildDaily(Transform panel, Sprite bg, Sprite sHeader, Sprite sPanel, Sprite sRow, Sprite sDay, Sprite sToday,
                           Sprite wOrange, Sprite tBack, Sprite iLock, Sprite iCheck, Sprite iAd, Sprite gCoin, Font font)
    {
        Transform back = Deep(panel, "Back (1)"), mid = Deep(panel, "MidPanal");
        if (back == null || mid == null) { Debug.LogError("DailyReward: Back (1) / MidPanal not found"); return; }
        var reused = new List<Transform> { back, mid };
        RectTransform ui = Frame(panel, "RewardUI", bg, sHeader, tBack, "DAILY <color=#FFC933>REWARDS</color>", font, reused, back);

        mid.SetParent(ui, false);
        mid.gameObject.SetActive(true);
        mid.localScale = Vector3.one;
        Stretch((RectTransform)mid);
        var midImg = mid.GetComponent<Image>();
        if (midImg != null) { midImg.sprite = null; midImg.color = new Color(0, 0, 0, 0); midImg.raycastTarget = false; }

        int[] coins = new int[7];
        var sdr = Object.FindFirstObjectByType<SevenDayRewards>(FindObjectsInactive.Include);
        if (sdr != null && sdr.coinRewards != null)
            for (int i = 0; i < 7 && i < sdr.coinRewards.Length; i++) coins[i] = sdr.coinRewards[i];

        string[] dn = { "Day", "Day (1)", "Day (2)", "Day (3)", "Day (4)", "Day (5)", "Day (6)" };
        const float cw = 270, ch = 320, gap = 30, bigW = 560, bigH = 670;
        float x0 = (1920 - (3 * cw + 2 * gap + 60 + bigW)) / 2f, y0 = 170;
        for (int i = 0; i < 7; i++)
        {
            Transform d = mid.Find(dn[i]);
            if (d == null) { Debug.LogError("DailyReward: missing " + dn[i]); continue; }
            bool big = i == 6;
            float w = big ? bigW : cw, h = big ? bigH : ch;
            float x = big ? x0 + 3 * cw + 2 * gap + 60 : x0 + (i % 3) * (cw + gap);
            float y = big ? y0 : y0 + (i / 3) * (ch + 30);
            d.gameObject.SetActive(true);
            d.localScale = Vector3.one;
            TL((RectTransform)d, x, y, w, h);
            Skin(d, sDay, Color.white);
            d.GetComponent<Image>().type = Image.Type.Sliced;
            var db = d.GetComponent<Button>();
            if (db != null) { var cb = db.colors; cb.disabledColor = Color.white; db.colors = cb; }
            AddOnce<PressFeedback>(d);

            Transform locked = d.Find("Locked"), claimed = d.Find("Claimed"), today = d.Find("Image");
            Destroy(d, "NewUI");
            RectTransform content = NewRt("NewUI", d); Stretch(content);
            content.SetAsFirstSibling();
            Label(content, font, "DAY " + (i + 1), big ? 60 : 40, TextAnchor.MiddleCenter, Gold, 0, 14, w, big ? 90 : 60);
            float cs = big ? 300 : 140;
            Icon(content, gCoin, (w - cs) / 2f, big ? 150 : 82, cs, cs, Color.white);
            Label(content, font, "+" + coins[i].ToString("N0"), big ? 66 : 42, TextAnchor.MiddleCenter, Color.white, 0, h - (big ? 130 : 84), w, big ? 100 : 64);
            if (big) Label(content, font, "BONUS", 36, TextAnchor.MiddleCenter, Pale, 0, 100, w, 50);

            if (locked != null)
            {
                Dress(locked, sDay, new Color(0.01f, 0.03f, 0.09f, 0.78f));
                Icon(locked, iLock, (w - (big ? 140 : 90)) / 2f, (h - (big ? 140 : 90)) / 2f, big ? 140 : 90, big ? 140 : 90, Color.white);
            }
            if (claimed != null)
            {
                Dress(claimed, sDay, new Color(0.05f, 0.42f, 0.18f, 0.88f));
                Icon(claimed, iCheck, (w - (big ? 150 : 100)) / 2f, h * 0.20f, big ? 150 : 100, big ? 150 : 100, Color.white);
                Label(claimed, font, "CLAIMED", big ? 46 : 30, TextAnchor.MiddleCenter, Color.white, 0, h * 0.20f + (big ? 170 : 104), w, 60);
            }
            if (today != null) Dress(today, sToday, Color.white);
        }

        // timer card (bottom left)
        Transform timerBox = mid.Find("Image");
        if (timerBox != null)
        {
            timerBox.gameObject.SetActive(true); timerBox.localScale = Vector3.one;
            TL((RectTransform)timerBox, x0, 905, 870, 115);
            Skin(timerBox, sRow, Color.white);
            timerBox.GetComponent<Image>().type = Image.Type.Sliced;
            timerBox.GetComponent<Image>().raycastTarget = false;
            Destroy(timerBox, "Lbl");
            Label(timerBox, font, "DAILY BONUS", 36, TextAnchor.MiddleLeft, Pale, 36, 0, 380, 115);
            Transform tt = timerBox.Find("Timertext");
            if (tt != null)
            {
                tt.SetAsLastSibling();
                TL((RectTransform)tt, 400, 0, 440, 115);
                StyleText(tt.GetComponent<Text>(), font, 46, TextAnchor.MiddleCenter, Color.white);
            }
        }

        // claim button (bottom right)
        Transform claim = mid.Find("Claim");
        if (claim != null)
        {
            Btn(claim, mid, wOrange, "CLAIM", 64, x0 + 3 * cw + 2 * gap + 60, 905, bigW, 115, font, iAd);
        }
        back.SetAsLastSibling();
    }

    // stretch an overlay child over its card, re-skin it and hide its old children
    static void Dress(Transform t, Sprite s, Color c)
    {
        t.gameObject.SetActive(true);
        t.localScale = Vector3.one;
        var r = (RectTransform)t; Stretch(r);
        var img = t.GetComponent<Image>();
        if (img == null) img = t.gameObject.AddComponent<Image>();
        img.sprite = s; img.type = Image.Type.Sliced; img.color = c; img.raycastTarget = false;
        foreach (Transform ch in t) ch.gameObject.SetActive(false);
        Destroy(t, "Ico"); Destroy(t, "Lbl");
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
