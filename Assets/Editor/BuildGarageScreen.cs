using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build Train Garage (final art)
// Runs "Build New Train Selection" (keeps all button wiring), then re-skins everything with the final art.
public static class BuildGarageScreen
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);

    [MenuItem("Train Simulator/Build Train Garage (final art)")]
    public static void Build()
    {
        BuildTrainSelect.Build();

        Transform root = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "PLayerSelection" && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject)) { root = t; break; }
        Transform ui = root != null ? root.Find("TrainUI") : null;
        if (ui == null) { FinishAll.Info("Train Garage", "TrainUI not found."); return; }
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Sprite sPanel = Spr("ga_panel.png"), sTrack = Spr("ga_bar_track.png"), sFill = Spr("ga_bar_fill.png"),
               sStrip = Spr("ga_strip.png"), sThumb = Spr("ga_thumb.png"), sThumbSel = Spr("ga_thumb_sel.png"),
               aL = Spr("ga_arrow_left.png"), aR = Spr("ga_arrow_right.png"), bGreen = Spr("ga_btn_green.png"),
               tick = Spr("ga_tick.png"), icoGarage = Spr("ga_ico_garage.png"),
               bOrange = Spr("mm_btn_orange.png"), bPurple = Spr("mm_btn_purple.png"),
               title = Spr("ms_title.png"), back = Spr("ms_back.png");
        Sprite[] ico = { Spr("ga_ico_speed.png"), Spr("ga_ico_power.png"), Spr("ga_ico_control.png"), Spr("ga_ico_brake.png") };
        foreach (var s in new[] { sPanel, sTrack, sFill, sStrip, sThumb, sThumbSel, aL, aR, bGreen, tick, icoGarage, bOrange, title, back })
            if (s == null) { FinishAll.Info("Train Garage", "Missing ga_* / mm_* / ms_* sprites in " + Dir); return; }

        // ---- header: replace the old bar with the title banner ----
        Transform hb = ui.Find("HeaderBar");
        if (hb != null)
        {
            var hi = hb.GetComponent<Image>(); if (hi != null) hi.enabled = false;
            Transform oldTitle = hb.Find("Title"); if (oldTitle != null) oldTitle.gameObject.SetActive(false);
            Destroy(hb, "GarageTitle");
            float tw = 760, th = tw * title.rect.height / title.rect.width;
            RectTransform bn = NewRt("GarageTitle", hb);
            bn.anchorMin = bn.anchorMax = V(0.5f, 1); bn.pivot = V(0.5f, 1); bn.anchoredPosition = V(0, -8); bn.sizeDelta = V(tw, th);
            Img(bn, title, false);
            float isz = th * 0.52f, icx = th * 0.62f;               // clear of the pointed left end
            RectTransform ic = NewRt("Icon", bn); Ctr(ic, icx, th * 0.46f, isz, isz); Img(ic, icoGarage, false).preserveAspect = true;
            float txc = (icx + isz * 0.5f + 12 + tw - th * 0.45f) * 0.5f;
            RectTransform t1 = NewRt("T1", bn); Ctr(t1, txc, th * 0.40f, tw * 0.62f, 60);
            var tx = Txt(t1, font, "TRAIN <color=#FFC21A>GARAGE</color>", 52, TextAnchor.MiddleCenter, Color.white); tx.supportRichText = true;
            Outl(t1, 3);
            RectTransform t2 = NewRt("T2", bn); Ctr(t2, txc, th * 0.70f, tw * 0.62f, 34);
            Txt(t2, font, "TRAIN SELECTION", 24, TextAnchor.MiddleCenter, new Color(0.75f, 0.85f, 1f)); Outl(t2, 2);
        }
        // back button
        Transform backBtn = Deep(ui, "Back (1)");
        if (backBtn != null)
        {
            var r = (RectTransform)backBtn; r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0, 1);
            r.anchoredPosition = V(28, -18); r.sizeDelta = V(112, 112 * back.rect.height / back.rect.width);
            var im = backBtn.GetComponent<Image>(); im.sprite = back; im.preserveAspect = true; im.type = Image.Type.Simple;
        }

        // ---- stats panel ----
        Transform panel = ui.Find("StatsPanel");
        if (panel != null)
        {
            var pr = (RectTransform)panel; pr.anchorMin = pr.anchorMax = V(0, 1); pr.pivot = V(0, 1);
            const float pw = 560; float ph = pw * sPanel.rect.height / sPanel.rect.width;
            pr.anchoredPosition = V(40, -190); pr.sizeDelta = V(pw, ph);
            var pi = panel.GetComponent<Image>(); pi.sprite = sPanel; pi.type = Image.Type.Simple; pi.preserveAspect = false;
            Transform head = panel.Find("Header"); if (head != null) { var hr = (RectTransform)head; hr.anchoredPosition = V(pw / 2, -ph * 0.10f); }
            string[] lab = { "SPEED", "POWER", "CONTROL", "BRAKE" };
            float y0 = ph * 0.20f, pitch = ph * 0.185f;
            for (int i = 0; i < 4; i++)
            {
                Transform row = panel.Find("Row" + i); if (row == null) continue;
                var rr = (RectTransform)row; rr.anchorMin = rr.anchorMax = V(0, 1); rr.pivot = V(0, 1);
                rr.anchoredPosition = V(36, -(y0 + i * pitch)); rr.sizeDelta = V(pw - 72, pitch - 8);
                var ri = row.GetComponent<Image>(); if (ri != null) ri.enabled = false;
                float rw = pw - 72, rh = pitch - 8;
                Transform ic = row.Find("Icon");
                if (ic == null) { var n = NewRt("Icon", row); ic = n; Img(n, null, false).preserveAspect = true; }
                var ir = (RectTransform)ic; Ctr(ir, 40, rh * 0.5f, 72, 72);
                var ii = ic.GetComponent<Image>(); ii.sprite = ico[i]; ii.preserveAspect = true;
                Transform lb = row.Find("Label"); if (lb != null) { Ctr((RectTransform)lb, 80 + 100, rh * 0.28f, 200, 32); var lt = lb.GetComponent<Text>(); lt.text = lab[i]; lt.alignment = TextAnchor.MiddleLeft; lt.font = font; lt.rectTransform.pivot = V(0.5f, 0.5f); lb.GetComponent<RectTransform>().anchoredPosition = V(80 + 100, -rh * 0.28f); }
                Transform vl = row.Find("Value"); if (vl != null) Ctr((RectTransform)vl, rw - 110, rh * 0.28f, 200, 32);
                Transform tr = row.Find("Track");
                if (tr != null)
                {
                    float bx = 84, bw = rw - bx - 8, bh = bw * sTrack.rect.height / sTrack.rect.width;
                    var trr = (RectTransform)tr; trr.anchorMin = trr.anchorMax = V(0, 1); trr.pivot = V(0, 0.5f);
                    trr.anchoredPosition = V(bx, -rh * 0.72f); trr.sizeDelta = V(bw, bh);
                    tr.GetComponent<Image>().sprite = sTrack;
                    Transform fl = tr.Find("Fill"); if (fl != null) fl.GetComponent<Image>().sprite = sFill;
                }
            }
        }
        Transform nm = ui.Find("TrainName"); if (nm != null) nm.gameObject.SetActive(false);

        // coin bar: keep it fully inside the screen with a margin
        Transform coin = Deep(ui, "Coinbar (1)");
        if (coin != null) { var cr = (RectTransform)coin; cr.anchorMin = cr.anchorMax = V(1, 1); cr.pivot = V(1, 1); cr.anchoredPosition = V(-40, -28); cr.localScale = Vector3.one * 0.95f; }

        // ---- thumbnail strip ----
        Transform strip = ui.Find("ThumbStrip");
        if (strip != null)
        {
            const float sw = 1380; float sh = sw * sStrip.rect.height / sStrip.rect.width;
            var sr = (RectTransform)strip; sr.anchorMin = sr.anchorMax = V(0, 1); sr.pivot = V(0, 1);
            sr.anchoredPosition = V(40, -(1080 - 40 - sh)); sr.sizeDelta = V(sw, sh);
            var si = strip.GetComponent<Image>(); si.sprite = sStrip; si.type = Image.Type.Simple; si.color = Color.white; si.preserveAspect = false;
            // the strip art's dark inner area is not centred: it sits a bit above the middle (thicker lip at the bottom)
            float icy = sh * 0.456f, ih = sh * 0.64f;
            float ah = ih * 0.62f, aw = ah * aL.rect.width / aL.rect.height;
            const float edge = 8;                       // arrows sit right at the strip frame
            Arrow(Deep(strip, "LEft"), aL, edge, icy, aw, ah);
            Arrow(Deep(strip, "Right"), aR, sw - edge - aw, icy, aw, ah);
            int n = 0; while (strip.Find("Thumb" + n) != null) n++;
            float ch = ih * 0.86f, cw = ch * sThumb.rect.width / sThumb.rect.height, gap = 14;
            float reg0 = edge + aw + 14, avail = sw - 2 * reg0;
            cw = Mathf.Min(cw, (avail - gap * (n - 1)) / Mathf.Max(1, n));   // all cards must fit inside the frame
            float total = n * cw + (n - 1) * gap, x0 = reg0 + (avail - total) / 2f;
            for (int i = 0; i < n; i++)
            {
                Transform cd = strip.Find("Thumb" + i);
                var cr = (RectTransform)cd; cr.anchorMin = cr.anchorMax = V(0, 1); cr.pivot = V(0, 0.5f);
                cr.anchoredPosition = V(x0 + i * (cw + gap), -icy); cr.sizeDelta = V(cw, ch);
                var ci = cd.GetComponent<Image>(); ci.sprite = sThumb; ci.type = Image.Type.Simple;
                Transform pic = cd.Find("Pic"); if (pic != null) { Ctr((RectTransform)pic, cw / 2, ch / 2, cw * 0.9f, ch * 0.8f); pic.SetSiblingIndex(0); var pim = pic.GetComponent<Image>(); if (pim != null) pim.preserveAspect = true; }
                Transform num = cd.Find("Num"); if (num != null) num.gameObject.SetActive(false);
                Transform sel = cd.Find("Selected");
                if (sel != null)
                {
                    var sI = sel.GetComponent<Image>(); sI.sprite = sThumbSel; sI.type = Image.Type.Simple; sI.preserveAspect = false;
                    Destroy(sel, "Tick");
                    RectTransform tk = NewRt("Tick", sel);
                    tk.anchorMin = tk.anchorMax = V(1, 1); tk.pivot = V(0.5f, 0.5f); tk.anchoredPosition = V(-14, -6); tk.sizeDelta = V(44, 44 * tick.rect.height / tick.rect.width);
                    Img(tk, tick, false).preserveAspect = true;
                }
                Transform lk = cd.Find("Locked");
                if (lk != null) { var lr = (RectTransform)lk; lr.anchorMin = lr.anchorMax = V(0, 0); lr.pivot = V(1, 0); lr.anchoredPosition = V(cw - 20, 6); lk.SetAsLastSibling(); var lt = lk.GetComponentInChildren<Text>(true); if (lt != null) lt.fontSize = 22; }
            }
            // above the background shades (they darkened the strip), below the buttons
            strip.SetAsLastSibling();                 // take it out of the way, then put it right after the last shade
            int idx = -1;
            foreach (string nmS in new[] { "ShadeBottom", "ShadeLeft", "HeaderBar" }) { Transform sh2 = ui.Find(nmS); if (sh2 != null) idx = Mathf.Max(idx, sh2.GetSiblingIndex()); }
            strip.SetSiblingIndex(idx + 1);
        }

        // ---- action buttons ----
        float bw2 = 420;
        float stripCy = 1080 - 40 - (1380f * sStrip.rect.height / sStrip.rect.width) / 2f;   // buttons line up with the strip
        Transform sel2 = Deep(ui, "Select"), buy = Deep(ui, "Buy");
        Action(sel2, bGreen, bw2, 1450, stripCy, null, font);
        Action(buy, bOrange, bw2, 1450, stripCy, "BUY", font);
        if (buy != null)
        {
            Transform rew = buy.Find("Reward");
            if (rew != null && bPurple != null)
            {
                var rr = (RectTransform)rew; rr.anchorMin = rr.anchorMax = V(0, 1); rr.pivot = V(0, 1);
                float rh = bw2 * bPurple.rect.height / bPurple.rect.width;
                rr.anchoredPosition = V(0, rh + 14); rr.sizeDelta = V(bw2, rh); rr.localScale = Vector3.one;
                var ri = rew.GetComponent<Image>(); ri.sprite = bPurple; ri.type = Image.Type.Simple;
                foreach (Transform c in rew) c.gameObject.SetActive(false);
                Destroy(rew, "NewLabel"); Destroy(rew, "NewIcon");
                RectTransform lb = NewRt("NewLabel", rew); Ctr(lb, bw2 * 0.5f, rh * 0.5f, bw2 * 0.7f, rh * 0.8f);
                Txt(lb, font, "FREE", 34, TextAnchor.MiddleCenter, Color.white); Outl(lb, 2);
            }
        }
        // toast above the buttons
        Transform toast = ui.Find("NotEnoughMsg"); if (toast != null) Ctr((RectTransform)toast, 1450 + bw2 / 2, 760, 520, 60);

        EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
        FinishAll.Info("Train Garage", "Train Garage built with the final art.\nTurn on PLayerSelection to preview, then Ctrl+S.");
    }

    // moves an existing button to the bottom-right, re-skinned
    static void Action(Transform b, Sprite art, float w, float x, float cy, string label, Font font)
    {
        if (b == null) return;
        float h = w * art.rect.height / art.rect.width;
        var r = (RectTransform)b; r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0, 1);
        r.anchoredPosition = V(x, -(cy - h / 2f)); r.sizeDelta = V(w, h); r.localScale = Vector3.one;
        var im = b.GetComponent<Image>(); im.sprite = art; im.type = Image.Type.Simple; im.preserveAspect = false;
        foreach (Transform c in b) { if (c.name == "Reward" || c.name == "CoinText (1)") continue; c.gameObject.SetActive(false); }
        Destroy(b, "NewIcon"); Destroy(b, "NewLabel");
        if (label == null)
        {
            RectTransform lb = NewRt("NewLabel", b); Ctr(lb, w * 0.5f, h * 0.5f, w * 0.7f, h * 0.8f);
            Txt(lb, font, "SELECT", 40, TextAnchor.MiddleCenter, Color.white); Outl(lb, 2);
        }
        else
        {
            RectTransform lb = NewRt("NewLabel", b); Ctr(lb, w * 0.5f, h * 0.30f, w * 0.7f, h * 0.4f);
            Txt(lb, font, label, 26, TextAnchor.MiddleCenter, Color.white); Outl(lb, 2);
            Transform pt = b.Find("CoinText (1)");
            if (pt != null)
            {
                var pr = (RectTransform)pt; pr.anchorMin = pr.anchorMax = V(0, 1); pr.pivot = V(0.5f, 0.5f);
                pr.anchoredPosition = V(w * 0.5f, -h * 0.66f); pr.sizeDelta = V(w * 0.7f, h * 0.45f);
                pt.gameObject.SetActive(true);
                var t = pt.GetComponent<Text>(); if (t != null) { t.font = font; t.fontSize = 38; t.alignment = TextAnchor.MiddleCenter; t.color = Gold; }
            }
        }
        b.gameObject.SetActive(true);
    }
    static void Arrow(Transform b, Sprite s, float x, float cy, float w, float h)
    {
        if (b == null) return;
        var r = (RectTransform)b; r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0, 0.5f);
        r.anchoredPosition = V(x, -cy); r.sizeDelta = V(w, h); r.localScale = Vector3.one;
        var im = b.GetComponent<Image>(); im.sprite = s; im.type = Image.Type.Simple; im.preserveAspect = true; im.color = Color.white;
        foreach (Transform c in b) c.gameObject.SetActive(false);   // old baked arrow art
        var btn = b.GetComponent<Button>();
        if (btn != null) { var cb = btn.colors; cb.normalColor = Color.white; cb.highlightedColor = Color.white; cb.disabledColor = new Color(1f, 1f, 1f, 0.45f); btn.colors = cb; }
        b.SetAsLastSibling();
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
    // centre-pivot, top-left anchored; (cx,cy) measured down from the top-left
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
