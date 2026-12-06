using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build Settings (final art)
// Re-skins the existing Setting popup (made by "Build New Settings + Exit + Daily Reward"); sound/music toggles
// and the back button keep their wiring. Adds PRIVACY / RATE US / SHARE buttons wired to MainMenu.
public static class BuildSettingsScreen
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);

    [MenuItem("Train Simulator/Build Settings (final art)")]
    public static void Build()
    {
        Transform panel = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "Setting" && t.Find("PopUI") != null && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject)) { panel = t; break; }
        if (panel == null) { FinishAll.Info("Settings", "Setting popup (PopUI) not found. Run 'Build New Settings + Exit + Daily Reward' first (MainMenu scene open)."); return; }
        Transform ui = panel.Find("PopUI");
        Transform box = ui.Find("Box");
        if (box == null) { FinishAll.Info("Settings", "PopUI/Box missing."); return; }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Sprite sPanel = Spr("st_panel.png"), sTitle = Spr("st_title.png"), sGear = Spr("st_gear.png"), sRow = Spr("st_row.png"),
               tOn = Spr("st_toggle_on.png"), tOff = Spr("st_toggle_off.png"), sDiv = Spr("st_divider.png"),
               bBlue = Spr("st_btn_blue.png"), bGold = Spr("st_btn_gold.png"), bPurple = Spr("st_btn_purple.png"),
               iSound = Spr("st_ico_sound.png"), iMusic = Spr("st_ico_music.png"), iPriv = Spr("st_ico_privacy.png"),
               iStar = Spr("st_ico_star.png"), iShare = Spr("st_ico_share.png"), back = Spr("ms_back.png");
        foreach (var s in new[] { sPanel, sTitle, sGear, sRow, tOn, tOff, sDiv, bBlue, bGold, bPurple, iSound, iMusic, iPriv, iStar, iShare, back })
            if (s == null) { FinishAll.Info("Settings", "Missing st_* / ms_back sprites in " + Dir); return; }

        // box covers the whole screen; the panel itself keeps the dim
        var br = (RectTransform)box; Stretch(br); box.localScale = Vector3.one;
        var bimg = box.GetComponent<Image>(); if (bimg != null) bimg.enabled = false;
        Transform oldTitle = box.Find("Title"); if (oldTitle != null) oldTitle.gameObject.SetActive(false);

        Destroy(box, "SetDecor");
        RectTransform decor = NewRt("SetDecor", box); Stretch(decor); decor.SetAsFirstSibling();
        Place(Child(decor, "Panel"), sPanel, 240, 125, 1440, 1440f * sPanel.rect.height / sPanel.rect.width);
        float tw = 770, th = tw * sTitle.rect.height / sTitle.rect.width;
        RectTransform bn = Child(decor, "Title"); Place(bn, sTitle, 575, 45, tw, th);
        Place(Child(bn, "Gear"), sGear, 110, th * 0.5f - 46, 92, 92);
        RectTransform tt = NewRt("Text", bn); Ctr(tt, tw * 0.58f, th * 0.5f, tw * 0.6f, 90);
        Txt(tt, font, "SETTINGS", 68, TextAnchor.MiddleCenter, Color.white); Outl(tt, 3);
        Place(Child(decor, "Divider"), sDiv, 385, 614, 1150, 1150f * sDiv.rect.height / sDiv.rect.width);

        // rows: sound / music
        string[] names = { "Row0", "Row1" };
        bool[] isMusic = new bool[2];
        for (int i = 0; i < 2; i++)
        {
            Transform row = box.Find(names[i]); if (row == null) continue;
            Transform lbl = row.Find("Lbl");
            if (lbl != null) { var lt0 = lbl.GetComponent<Text>(); if (lt0 != null) isMusic[i] = lt0.text.ToUpper().Contains("MUS"); }
            else isMusic[i] = i == 1;
            row.gameObject.SetActive(true); row.localScale = Vector3.one;
            TL((RectTransform)row, 375, 255 + i * 177, 1170, 185);
            var ri = row.GetComponent<Image>(); ri.sprite = sRow; ri.type = Image.Type.Simple; ri.color = Color.white; ri.preserveAspect = false; ri.raycastTarget = false;
            Destroy(row, "Ico"); Destroy(row, "Lbl"); Destroy(row, "RowIco"); Destroy(row, "RowLbl");
            RectTransform ic = NewRt("RowIco", row); Ctr(ic, 150, 92, 100, 100); Img(ic, isMusic[i] ? iMusic : iSound, false).preserveAspect = true;
            RectTransform lb = NewRt("RowLbl", row); Ctr(lb, 450, 92, 440, 80);
            Txt(lb, font, isMusic[i] ? "MUSIC" : "SOUND", 56, TextAnchor.MiddleLeft, Color.white); Outl(lb, 2);
        }
        // toggles (on = *Green object, off = plain object): same rect, drawn above the rows
        for (int i = 0; i < 2; i++)
        {
            string key = isMusic[i] ? "Music" : "Sound";
            float y = 255 + i * 177 + (185 - ToggleH) / 2f;
            Toggle(box.Find(key), tOff, 375 + 870, y);
            Toggle(box.Find(key + "Green"), tOn, 375 + 870, y);
        }

        // action buttons
        var mm = Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
        float bw = 380, bh = bw * bBlue.rect.height / bBlue.rect.width, by = 738;
        Action(box, "PrivacyBtn", bBlue, iPriv, "PRIVACY\nPOLICY", 28, 517 - bw / 2, by, bw, bh, font, mm != null ? (UnityEngine.Events.UnityAction)mm.Privacy : null);
        Action(box, "RateBtn", bGold, iStar, "RATE US", 36, 959 - bw / 2, by, bw, bh, font, mm != null ? (UnityEngine.Events.UnityAction)mm.RateUs : null);
        Action(box, "ShareBtn", bPurple, iShare, "SHARE", 36, 1406 - bw / 2, by, bw, bh, font, mm != null ? (UnityEngine.Events.UnityAction)mm.ShareGame : null);

        // back arrow (the old SAVE button: same wiring, goes back to the main menu)
        Transform save = box.Find("Save");
        if (save != null)
        {
            save.gameObject.SetActive(true); save.localScale = Vector3.one;
            var sr = (RectTransform)save; sr.anchorMin = sr.anchorMax = V(0, 1); sr.pivot = V(0, 1);
            sr.anchoredPosition = V(28, -22); sr.sizeDelta = V(120, 120 * back.rect.height / back.rect.width);
            var si = save.GetComponent<Image>(); si.sprite = back; si.type = Image.Type.Simple; si.preserveAspect = true; si.color = Color.white;
            foreach (Transform c in save) c.gameObject.SetActive(false);
            save.SetAsLastSibling();
        }

        EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);
        FinishAll.Info("Settings", "Settings built with the final art.\nTurn on the Setting panel to preview, then Ctrl+S.");
    }

    const float ToggleW = 180f, ToggleH = 180f * 573f / 1190f;

    static void Toggle(Transform t, Sprite s, float x, float y)
    {
        if (t == null) return;
        t.localScale = Vector3.one;
        // on and off art differ slightly in height: same rect for both + preserveAspect so they don't jump
        TL((RectTransform)t, x, y, ToggleW, ToggleH);
        var im = t.GetComponent<Image>(); im.sprite = s; im.type = Image.Type.Simple; im.preserveAspect = true; im.color = Color.white;
        foreach (Transform c in t) c.gameObject.SetActive(false);
        t.SetAsLastSibling();
    }

    static void Action(Transform box, string name, Sprite art, Sprite ico, string label, int size, float x, float y, float w, float h, Font font, UnityEngine.Events.UnityAction act)
    {
        Transform old = box.Find(name);
        if (old != null) Object.DestroyImmediate(old.gameObject);
        RectTransform r = NewRt(name, box); TL(r, x, y, w, h);
        var im = Img(r, art, true); im.preserveAspect = false;
        var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = im;
        r.gameObject.AddComponent<PressFeedback>();
        if (act != null) UnityEventTools.AddPersistentListener(b.onClick, act);
        float isz = h * 0.5f, icx = w * 0.25f;
        RectTransform ic = NewRt("Ico", r); Ctr(ic, icx, h * 0.5f, isz, isz); Img(ic, ico, false).preserveAspect = true;
        float l = icx + isz * 0.5f + 8f, rr = w * 0.86f;            // text area: right of the icon to before the right point
        RectTransform lb = NewRt("Label", r); Ctr(lb, (l + rr) * 0.5f, h * 0.5f, rr - l, h * 0.7f);
        var lt = Txt(lb, font, label, size, TextAnchor.MiddleCenter, Color.white); lt.lineSpacing = 0.9f; Outl(lb, 2);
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
    static void Destroy(Transform p, string n) { Transform c = p.Find(n); if (c != null) Object.DestroyImmediate(c.gameObject); }
}
