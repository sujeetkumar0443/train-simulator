using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build Daily Rewards (final art)
// Re-skins the existing RewardUI (made by "Build New Settings + Exit + Daily Reward"); all wiring is kept.
public static class BuildRewardScreen
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);

    [MenuItem("Train Simulator/Build Daily Rewards (final art)")]
    public static void Build()
    {
        Transform panelRoot = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "DailyReward" && t.Find("RewardUI") != null && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject)) { panelRoot = t; break; }
        if (panelRoot == null) { FinishAll.Info("Daily Rewards", "RewardUI not found. Run 'Build New Settings + Exit + Daily Reward' first (MainMenu scene open)."); return; }
        Transform ui = panelRoot.Find("RewardUI");
        Transform mid = Deep(ui, "MidPanal");
        Transform back = Deep(ui, "Back (1)");
        if (mid == null || back == null) { FinishAll.Info("Daily Rewards", "MidPanal or Back (1) missing."); return; }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite sPanel = Spr("rw_panel.png"), sTitle = Spr("rw_title.png"), sGift = Spr("rw_gift.png"), sClose = Spr("rw_close.png"),
               sSub = Spr("rw_sub.png"), cOr = Spr("rw_card_orange.png"), cBl = Spr("rw_card_blue.png"), cPu = Spr("rw_card_purple.png"),
               sPlate = Spr("rw_plate.png"), sChest = Spr("rw_chest.png"), bGreen = Spr("ga_btn_green.png"),
               iLock = Spr("ms_lock.png"), iTick = Spr("ga_tick.png");
        Sprite[] piles = new Sprite[6];
        for (int i = 0; i < 6; i++) piles[i] = Spr("rw_c" + (i + 1) + ".png");
        foreach (var s in new[] { sPanel, sTitle, sGift, sClose, sSub, cOr, cBl, cPu, sPlate, sChest, bGreen, iLock, iTick, piles[0], piles[5] })
            if (s == null) { FinishAll.Info("Daily Rewards", "Missing rw_* / ga_btn_green / ms_lock / ga_tick sprites in " + Dir); return; }

        // old header bar is replaced by our own banner
        Transform hb = ui.Find("HeaderBar");
        if (hb != null) hb.gameObject.SetActive(false);

        mid.gameObject.SetActive(true);
        Destroy(mid, "RwDecor");
        RectTransform decor = NewRt("RwDecor", mid); Stretch(decor); decor.SetAsFirstSibling();
        Place(Child(decor, "Panel"), sPanel, 180, 215, 1560, 1560f * sPanel.rect.height / sPanel.rect.width);
        Sprite corner = Spr("rw_corner.png");

        // title, gift, subtitle (drawn above the cards: no overlap)
        Destroy(mid, "RwTop");
        RectTransform top = NewRt("RwTop", mid); Stretch(top); top.SetAsLastSibling();
        float tw = 880, th = tw * sTitle.rect.height / sTitle.rect.width;
        RectTransform bn = Child(top, "Title"); Place(bn, sTitle, 520, 40, tw, th);
        RectTransform tt = NewRt("Text", bn); Ctr(tt, tw * 0.52f, th * 0.5f, tw * 0.6f, 90);
        var tx = Txt(tt, font, "DAILY REWARDS", 66, TextAnchor.MiddleCenter, Color.white); Outl(tt, 3);
        float gw = 170, gh = gw * sGift.rect.height / sGift.rect.width;
        Place(Child(top, "Gift"), sGift, 405, 40 + th * 0.5f - gh * 0.5f - 8, gw, gh);
        float sw = 860, sh = sw * sSub.rect.height / sSub.rect.width;
        RectTransform sb = Child(top, "Sub"); Place(sb, sSub, 530, 262, sw, sh);
        RectTransform st = NewRt("Text", sb); Ctr(st, sw / 2, sh / 2, sw * 0.66f, 60);
        Txt(st, font, "Claim your daily reward and get bonus coins!", 26, TextAnchor.MiddleCenter, Color.white); Outl(st, 2);

        // day cards
        int[] coins = new int[7];
        var sdr = Object.FindFirstObjectByType<SevenDayRewards>(FindObjectsInactive.Include);
        if (sdr != null && sdr.coinRewards != null)
            for (int i = 0; i < 7 && i < sdr.coinRewards.Length; i++) coins[i] = sdr.coinRewards[i];
        string[] dn = { "Day", "Day (1)", "Day (2)", "Day (3)", "Day (4)", "Day (5)", "Day (6)" };
        const float cw = 190, ch = 325, gap = 14, bw = 200, bh = 340;
        float x0 = (1920 - (6 * cw + bw + 6 * gap)) / 2f, cy = 582.5f, x = x0;
        for (int i = 0; i < 7; i++)
        {
            Transform d = mid.Find(dn[i]);
            if (d == null) { Debug.LogError("Daily Rewards: missing " + dn[i]); continue; }
            bool big = i == 6; float w = big ? bw : cw, h = big ? bh : ch;
            d.gameObject.SetActive(true); d.localScale = Vector3.one;
            TL((RectTransform)d, x, cy - h / 2, w, h); x += w + gap;
            var di = d.GetComponent<Image>(); if (di == null) di = d.gameObject.AddComponent<Image>();
            di.sprite = big ? cPu : cBl; di.type = Image.Type.Simple; di.color = Color.white; di.preserveAspect = false; di.raycastTarget = true;
            var db = d.GetComponent<Button>(); if (db != null) { var cb = db.colors; cb.disabledColor = Color.white; db.colors = cb; }

            Transform locked = d.Find("Locked"), claimed = d.Find("Claimed"), today = d.Find("Image");
            Destroy(d, "NewUI");
            RectTransform content = NewRt("NewUI", d); Stretch(content); content.SetAsFirstSibling();
            Destroy(d, "Labels");
            RectTransform labels = NewRt("Labels", d); Stretch(labels);
            RectTransform lb = NewRt("Day", labels); Ctr(lb, w / 2, h * 0.135f, w * 0.8f, 40);
            Txt(lb, font, "DAY " + (i + 1), big ? 30 : 28, TextAnchor.MiddleCenter, Color.white); Outl(lb, 2);
            Sprite ps = big ? sChest : piles[i];
            float bwid = w * 0.84f, bhei = h * 0.46f, sc = Mathf.Min(bwid / ps.rect.width, bhei / ps.rect.height);
            RectTransform ic = NewRt("Coins", content); Ctr(ic, w / 2, h * 0.50f, ps.rect.width * sc, ps.rect.height * sc);
            Img(ic, ps, false).preserveAspect = true;
            RectTransform am = NewRt("Amount", labels); Ctr(am, w / 2, h * 0.835f, w * 0.74f, 40);   // centre of the card's bottom plate
            Txt(am, font, coins[i].ToString("N0"), 28, TextAnchor.MiddleCenter, Gold); Outl(am, 2);

            if (today != null)   // current day, shown behind the content: orange glowing card
            {
                today.gameObject.SetActive(true); today.localScale = Vector3.one; Stretch((RectTransform)today);
                var ti = today.GetComponent<Image>(); if (ti == null) ti = today.gameObject.AddComponent<Image>();
                ti.sprite = cOr; ti.type = Image.Type.Simple; ti.color = Color.white; ti.raycastTarget = false;
                foreach (Transform c in today) c.gameObject.SetActive(false);
                today.SetSiblingIndex(0);
            }
            if (locked != null)
            {
                Dress(locked, cBl, new Color(0.01f, 0.03f, 0.09f, 0.72f));
                RectTransform lk = NewRt("Ico", locked); Ctr(lk, w / 2, h * 0.5f, w * 0.34f, w * 0.34f * iLock.rect.height / iLock.rect.width);
                Img(lk, iLock, false).preserveAspect = true;
            }
            if (claimed != null)
            {
                Dress(claimed, cBl, new Color(0.05f, 0.40f, 0.17f, 0.94f));   // solid enough to hide the coins behind
                RectTransform ck = NewRt("Ico", claimed); Ctr(ck, w / 2, h * 0.42f, w * 0.40f, w * 0.40f * iTick.rect.height / iTick.rect.width);
                Img(ck, iTick, false).preserveAspect = true;
                RectTransform cl = NewRt("Lbl", claimed); Ctr(cl, w / 2, h * 0.60f, w * 0.9f, 36);
                Txt(cl, font, "CLAIMED", 26, TextAnchor.MiddleCenter, Color.white); Outl(cl, 2);
            }
            labels.SetAsLastSibling();
        }

        // timer plate (bottom right of the claim button)
        Transform timerBox = mid.Find("Image");
        if (timerBox != null)
        {
            timerBox.gameObject.SetActive(true); timerBox.localScale = Vector3.one;
            float pw = PlateW, ph = pw * sPlate.rect.height / sPlate.rect.width;
            TL((RectTransform)timerBox, GroupX + ClaimW + GroupGap, RowY - ph / 2f, pw, ph);
            var pi = timerBox.GetComponent<Image>(); pi.sprite = sPlate; pi.type = Image.Type.Simple; pi.preserveAspect = false; pi.raycastTarget = false; pi.color = Color.white;
            Destroy(timerBox, "Lbl");
            Transform tm = timerBox.Find("Timertext");
            if (tm != null)
            {
                var r = (RectTransform)tm; r.anchorMin = r.anchorMax = V(0.5f, 0.5f); r.pivot = V(0.5f, 0.5f); r.anchoredPosition = V(0, 0); r.sizeDelta = V(pw - 50, ph * 0.7f);
                var t = tm.GetComponent<Text>();
                if (t != null) { t.font = font; t.fontSize = 30; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; t.resizeTextForBestFit = true; t.resizeTextMinSize = 18; t.resizeTextMaxSize = 30; }
                tm.SetAsLastSibling();
            }
        }

        // claim button
        Transform claim = mid.Find("Claim");
        if (claim != null)
        {
            float cwid = ClaimW, chei = cwid * bGreen.rect.height / bGreen.rect.width;
            TL((RectTransform)claim, GroupX, RowY - chei / 2f, cwid, chei); claim.localScale = Vector3.one;
            var ci = claim.GetComponent<Image>(); ci.sprite = bGreen; ci.type = Image.Type.Simple; ci.preserveAspect = false; ci.color = Color.white;
            foreach (Transform c in claim) c.gameObject.SetActive(false);
            Destroy(claim, "RwLabel");
            RectTransform lb = NewRt("RwLabel", claim); Ctr(lb, cwid / 2, chei * 0.5f, cwid * 0.6f, chei * 0.7f);
            Txt(lb, font, "CLAIM", 60, TextAnchor.MiddleCenter, Color.white); Outl(lb, 3);
            claim.SetAsLastSibling();
        }

        // coin piles outside the panel's bottom corners, on top of the frame
        Transform oldPiles = decor.Find("PileL"); if (oldPiles != null) Object.DestroyImmediate(oldPiles.gameObject);
        oldPiles = decor.Find("PileR"); if (oldPiles != null) Object.DestroyImmediate(oldPiles.gameObject);
        Sprite pileSp = corner != null ? corner : piles[5];
        float pwd = 200, phd = pwd * pileSp.rect.height / pileSp.rect.width;
        RectTransform pl = Child(top, "PileL"); Ctr(pl, 60 + pwd / 2, 1012 - phd / 2, pwd, phd); Img(pl, pileSp, false).preserveAspect = true;
        RectTransform pr = Child(top, "PileR"); Ctr(pr, 1860 - pwd / 2, 1012 - phd / 2, pwd, phd); Img(pr, pileSp, false).preserveAspect = true;
        pr.localScale = new Vector3(-1, 1, 1);   // centre pivot: mirrors in place

        // close button
        back.SetParent(ui, false); back.gameObject.SetActive(true); back.localScale = Vector3.one;
        var br = (RectTransform)back; br.anchorMin = br.anchorMax = V(0, 1); br.pivot = V(0, 1); br.anchoredPosition = V(1640, -195); br.sizeDelta = V(104, 104 * sClose.rect.height / sClose.rect.width);
        var bi = back.GetComponent<Image>(); bi.sprite = sClose; bi.type = Image.Type.Simple; bi.preserveAspect = true; bi.color = Color.white;
        foreach (Transform c in back) c.gameObject.SetActive(false);
        back.SetAsLastSibling();

        EditorSceneManager.MarkSceneDirty(panelRoot.gameObject.scene);
        FinishAll.Info("Daily Rewards", "Daily Rewards built with the final art.\nTurn on DailyReward to preview, then Ctrl+S.");
    }

    // bottom row: CLAIM + timer plate as one centred group
    const float ClaimW = 480, PlateW = 330, GroupGap = 30, RowY = 848;
    const float GroupX = 960 - (ClaimW + GroupGap + PlateW) / 2f;

    static void Dress(Transform t, Sprite s, Color c)
    {
        t.gameObject.SetActive(true); t.localScale = Vector3.one; Stretch((RectTransform)t);
        var img = t.GetComponent<Image>(); if (img == null) img = t.gameObject.AddComponent<Image>();
        img.sprite = s; img.type = Image.Type.Simple; img.color = c; img.raycastTarget = false;
        foreach (Transform ch in t) ch.gameObject.SetActive(false);
        Destroy(t, "Ico"); Destroy(t, "Lbl");
    }
    static RectTransform Child(Transform p, string n) { Destroy(p, n); return NewRt(n, p); }
    static void Place(RectTransform r, Sprite s, float x, float y, float w, float h)
    {
        TL(r, x, y, w, h); var i = r.gameObject.AddComponent<Image>(); i.sprite = s; i.raycastTarget = false; i.preserveAspect = true;
    }
    static Sprite Spr(string f)
    {
        string p = Dir + f;
        if (!System.IO.File.Exists(p)) return null;
        AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(p) as TextureImporter;
        if (ti == null) return null;
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.maxTextureSize = 2048;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }
    static Vector2 V(float x, float y) { return new Vector2(x, y); }
    static RectTransform NewRt(string n, Transform p)
    {
        var go = new GameObject(n, typeof(RectTransform)); go.layer = p.gameObject.layer; go.transform.SetParent(p, false); return (RectTransform)go.transform;
    }
    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = V(0.5f, 0.5f); r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
    }
    static void TL(RectTransform r, float x, float y, float w, float h)
    {
        r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0, 1); r.anchoredPosition = V(x, -y); r.sizeDelta = V(w, h);
    }
    static void Ctr(RectTransform r, float cx, float cy, float w, float h)
    {
        r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0.5f, 0.5f); r.anchoredPosition = V(cx, -cy); r.sizeDelta = V(w, h);
    }
    static Image Img(RectTransform r, Sprite s, bool ray)
    {
        var i = r.gameObject.GetComponent<Image>(); if (i == null) i = r.gameObject.AddComponent<Image>();
        i.sprite = s; i.raycastTarget = ray; return i;
    }
    static Text Txt(RectTransform r, Font f, string s, int size, TextAnchor a, Color c)
    {
        var t = r.gameObject.AddComponent<Text>();
        t.font = f; t.text = s; t.fontSize = size; t.alignment = a; t.color = c;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        return t;
    }
    static void Outl(RectTransform r, float d) { var o = r.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(d, -d); }
    static Transform Deep(Transform root, string n)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) if (t != root && t.name == n) return t;
        return null;
    }
    static void Destroy(Transform p, string n) { Transform c = p.Find(n); if (c != null) Object.DestroyImmediate(c.gameObject); }
}
