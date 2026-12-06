using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Profile Flow (MainMenu scene)
// Re-skins the first-launch steps: Avatar (Profile) -> Country (Flag) -> Name / Age / Gender (SetProfile).
// All existing objects, scripts and button wiring are kept; only the look and layout change.
// To go back: close the scene WITHOUT saving.
public static class BuildProfileFlow
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";
    static readonly Color Navy = new Color(0.02f, 0.05f, 0.15f, 0.9f);
    static readonly Color Pale = new Color(0.62f, 0.78f, 1f, 1f);
    static Sprite sPanel, sCard, sSel, sRow, wBlue, wGreen, wPurple, iCheck, iMale, iFemale;
    static Font font;

    [MenuItem("Train Simulator/Build New Profile Flow (MainMenu scene)")]
    public static void Build()
    {
        sPanel = SetupB(Dir, "panel_stats.png", 512, new Vector4(70, 70, 70, 70));
        sCard = SetupB(Dir, "day_card.png", 256, new Vector4(34, 34, 34, 34));
        sSel = SetupB(Dir, "day_today.png", 256, new Vector4(34, 34, 34, 34));
        sRow = SetupB(Dir, "row_card.png", 256, new Vector4(30, 30, 30, 30));
        wBlue = Setup(Dir, "wbtn_blue.png", 2048);
        wGreen = Setup(Dir, "wbtn_green.png", 2048);
        wPurple = Setup(Dir, "wbtn_purple.png", 2048);
        iCheck = Setup(Dir, "ico_check.png", 256);
        iMale = Setup(Dir, "ico_male.png", 256);
        iFemale = Setup(Dir, "ico_female.png", 256);
        foreach (var sp in new[] { sPanel, sCard, sSel, sRow, wBlue, wGreen, wPurple, iCheck, iMale, iFemale })
            if (sp == null) { EditorUtility.DisplayDialog("Profile", "Some sprites are missing (ico_male / ico_female?). See Console.", "OK"); return; }
        font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Transform pProfile = FindOne("Profile", "Canvas"), pFlag = FindOne("Flag", "Canvas"), pSet = FindOne("SetProfile", "Canvas");
        if (pProfile == null || pFlag == null || pSet == null)
        { EditorUtility.DisplayDialog("Profile", "Could not find the Profile / Flag / SetProfile panels. Open the MainMenu scene.", "OK"); return; }

        BuildPicker(pProfile, "Profile", "Next (1)", "CHOOSE YOUR <color=#FFC933>AVATAR</color>", 8, 4, 250, 36, 1400, 890);
        BuildPicker(pFlag, "Flags", "Next", "SELECT YOUR <color=#FFC933>COUNTRY</color>", 8, 4, 250, 36, 1400, 890);
        BuildSet(pSet);
        EditorSceneManager.MarkSceneDirty(pProfile.gameObject.scene);
        FinishAll.Info("Profile", "Avatar, Country and Name/Age/Gender screens rebuilt. Turn a panel on to preview, then Ctrl+S.\n(To undo: close the scene without saving.)");
    }

    // ---- avatar / country picker -------------------------------------------------
    static void BuildPicker(Transform panel, string firstName, string nextName, string title, int count, int cols, float cell, float gap, float W, float H)
    {
        var items = new List<Transform>();
        for (int i = 0; i < count; i++)
        {
            string n = firstName == "Flags" ? (i == 0 ? "Flags" : "Flag (" + i + ")") : (i == 0 ? "Profile" : "Profile (" + i + ")");
            Transform t = FindIn(panel, n);
            if (t == null) { Debug.LogError(panel.name + ": item '" + n + "' not found"); return; }
            items.Add(t);
        }
        Transform next = FindIn(panel, nextName);
        if (next == null) { Debug.LogError(panel.name + ": '" + nextName + "' not found"); return; }

        var reused = new List<Transform>(items) { next };
        RectTransform box = MakeBox(panel, reused, W, H, title);

        float gridW = cols * cell + (cols - 1) * gap;
        float x0 = (W - gridW) / 2f, y0 = 150;
        for (int i = 0; i < items.Count; i++)
        {
            int r = i / cols, c = i % cols;
            float x = x0 + c * (cell + gap), y = y0 + r * (cell + gap);
            RectTransform cellRt = NewRt("Cell", box);
            TL(cellRt, x, y, cell, cell);
            Img(cellRt, sCard, Image.Type.Sliced, Color.white, false);
            Transform b = items[i];
            b.SetParent(cellRt, false);
            b.gameObject.SetActive(true);
            b.localScale = Vector3.one;
            TLc((RectTransform)b, cell / 2f, cell / 2f, cell * 0.80f, cell * 0.80f);
            var bi = b.GetComponent<Image>();
            if (bi != null) { bi.preserveAspect = true; bi.raycastTarget = true; bi.color = Color.white; }
            // selector = first child (used by ProfileData): a gold frame around the whole card
            if (b.childCount > 0)
            {
                var sel = (RectTransform)b.GetChild(0);
                float pad = cell * 0.10f;
                sel.anchorMin = Vector2.zero; sel.anchorMax = Vector2.one; sel.pivot = V(0.5f, 0.5f);
                sel.offsetMin = V(-pad, -pad); sel.offsetMax = V(pad, pad);
                var si = sel.GetComponent<Image>(); if (si == null) si = sel.gameObject.AddComponent<Image>();
                si.sprite = sSel; si.type = Image.Type.Sliced; si.color = Color.white; si.raycastTarget = false; si.preserveAspect = false;
            }
            AddOnce<PressFeedback>(b);
        }
        float bw = 460f;
        Btn(next, box, wGreen, "NEXT", 54, (W - bw) / 2f, H - 138, bw, 106, font, iCheck);
        next.gameObject.SetActive(true);
        HideOld(panel, "MidPanal");
    }

    // ---- name / age / gender ----------------------------------------------------
    static void BuildSet(Transform panel)
    {
        Transform echoAvatar = FindIn(panel, "Profile"), echoFlag = FindIn(panel, "Flags");
        Transform name = FindIn(panel, "Name"), age = FindIn(panel, "Age");
        Transform male = FindIn(panel, "Male"), female = FindIn(panel, "FeMale ");
        Transform gMale = FindIn(panel, "GreenMale"), gFemale = FindIn(panel, "GreenFemale");
        Transform nextBox = FindIn(panel, "next");
        if (echoAvatar == null || echoFlag == null || name == null || age == null || male == null || female == null || gMale == null || gFemale == null || nextBox == null)
        { Debug.LogError("SetProfile: some objects were not found (Profile, Flags, Name, Age, Male, FeMale, GreenMale, GreenFemale, next)"); return; }
        Transform nextBtn = nextBox.Find("Next");
        if (nextBtn == null) { Debug.LogError("SetProfile: next/Next not found"); return; }

        var reused = new List<Transform> { echoAvatar, echoFlag, name, age, male, female, gMale, gFemale, nextBox };
        const float W = 1500, H = 900;
        RectTransform box = MakeBox(panel, reused, W, H, "YOUR <color=#FFC933>PROFILE</color>");

        // left: avatar card + flag
        RectTransform ac = NewRt("Cell", box); TL(ac, 110, 170, 330, 330);
        Img(ac, sCard, Image.Type.Sliced, Color.white, false);
        echoAvatar.SetParent(ac, false); echoAvatar.gameObject.SetActive(true); echoAvatar.localScale = Vector3.one;
        TLc((RectTransform)echoAvatar, 165, 165, 270, 270);
        FitChildren(echoAvatar);
        RectTransform fc = NewRt("Cell", box); TL(fc, 150, 530, 250, 170);
        Img(fc, sCard, Image.Type.Sliced, Color.white, false);
        echoFlag.SetParent(fc, false); echoFlag.gameObject.SetActive(true); echoFlag.localScale = Vector3.one;
        TLc((RectTransform)echoFlag, 125, 85, 190, 120);
        FitChildren(echoFlag);

        // right: name, age
        Field(name, box, 540, 170, 840, 100, "ENTER YOUR NAME", 14);
        Field(age, box, 540, 300, 840, 100, "YOUR AGE", 3);

        // gender
        Label(box, font, "GENDER", 34, TextAnchor.MiddleLeft, Pale, 540, 430, 300, 50);
        float gw = 400;
        Btn(male, box, wBlue, "MALE", 50, 540, 495, gw, 0, font, iMale);
        Btn(female, box, wPurple, "FEMALE", 46, 980, 495, gw, 0, font, iFemale);
        Btn(gMale, box, wGreen, "MALE", 50, 540, 495, gw, 0, font, iMale);
        Btn(gFemale, box, wGreen, "FEMALE", 46, 980, 495, gw, 0, font, iFemale);
        gMale.gameObject.SetActive(false); gFemale.gameObject.SetActive(false);
        // the green "selected" copies sit above the blue / purple buttons
        gMale.SetAsLastSibling(); gFemale.SetAsLastSibling();

        // next (keeps the old container so the "appears after choosing" logic still works)
        float nw = 460;
        nextBox.SetParent(box, false);
        nextBox.localScale = Vector3.one;
        TL((RectTransform)nextBox, (W - nw) / 2f, H - 150, nw, nw / 4.15f);
        var nbImg = nextBox.GetComponent<Image>(); if (nbImg != null) nbImg.enabled = false;
        Btn(nextBtn, nextBox, wGreen, "NEXT", 54, 0, 0, nw, 106, font, iCheck);
        nextBox.gameObject.SetActive(true);
        HideOld(panel, "MidPanal");
    }

    static void Field(Transform t, Transform parent, float x, float y, float w, float h, string placeholder, int limit)
    {
        t.SetParent(parent, false); t.gameObject.SetActive(true); t.localScale = Vector3.one;
        TL((RectTransform)t, x, y, w, h);
        var bg = t.GetComponent<Image>(); if (bg == null) bg = t.gameObject.AddComponent<Image>();
        bg.sprite = sRow; bg.type = Image.Type.Sliced; bg.color = Color.white; bg.raycastTarget = true;
        var inp = t.GetComponent<InputField>();
        if (inp != null) inp.characterLimit = limit;
        foreach (Transform c in t)
        {
            var tx = c.GetComponent<Text>(); if (tx == null) continue;
            var cr = (RectTransform)c;
            cr.anchorMin = Vector2.zero; cr.anchorMax = Vector2.one; cr.pivot = V(0.5f, 0.5f);
            cr.offsetMin = V(34, 8); cr.offsetMax = V(-34, -8);
            bool ph = c.name == "Placeholder";
            tx.font = font; tx.fontSize = 44; tx.fontStyle = FontStyle.Normal; tx.alignment = TextAnchor.MiddleLeft;
            tx.color = ph ? new Color(0.62f, 0.78f, 1f, 0.7f) : Color.white;
            tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.verticalOverflow = VerticalWrapMode.Truncate;
            tx.supportRichText = false; tx.raycastTarget = false;
            if (ph) tx.text = placeholder;
        }
    }

    static void FitChildren(Transform parent)
    {
        foreach (Transform c in parent)
        {
            var r = c as RectTransform; if (r == null) continue;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = V(0.5f, 0.5f);
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero; r.localScale = Vector3.one;
            var im = c.GetComponent<Image>(); if (im != null) im.preserveAspect = true;
        }
    }

    // ---- shared pieces ----------------------------------------------------------
    static RectTransform MakeBox(Transform panel, List<Transform> reused, float w, float h, string titleRich)
    {
        var dim = panel.GetComponent<Image>();
        if (dim == null) dim = panel.gameObject.AddComponent<Image>();
        Undo.RecordObject(dim, "dim");
        dim.sprite = null; dim.type = Image.Type.Simple; dim.color = new Color(0.01f, 0.03f, 0.1f, 0.88f); dim.raycastTarget = true;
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
        RectTransform tt = NewRt("Title", box);
        TL(tt, 0, 26, w, 100);
        var txt = AddText(tt, font, titleRich, 62, TextAnchor.MiddleCenter, Color.white);
        txt.supportRichText = true;
        var o = tt.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(3, -3);
        AddOnce<UiPopIn>(box);
        return box;
    }

    static void HideOld(Transform panel, string n) { Transform t = panel.Find(n); if (t != null) t.gameObject.SetActive(false); }

    // find an object of this name that sits directly in the old layout, the new box, or a cell
    static Transform FindIn(Transform panel, string n)
    {
        foreach (Transform t in panel.GetComponentsInChildren<Transform>(true))
        {
            if (t == panel || t.name != n || t.parent == null) continue;
            string p = t.parent.name;
            if (p == "MidPanal" || p == "Box" || p == "Cell" || p == panel.name) return t;
        }
        return null;
    }

    static Transform FindOne(string name, string parentName)
    {
        var found = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject) &&
                t.parent != null && t.parent.name == parentName) found.Add(t);
        return found.Count == 1 ? found[0] : null;
    }

    static void Btn(Transform b, Transform parent, Sprite art, string label, int size, float x, float y, float w, float h, Font f, Sprite ico)
    {
        h = w / 4.15f;
        b.SetParent(parent, false);
        b.gameObject.SetActive(true);
        b.localScale = Vector3.one;
        TL((RectTransform)b, x, y, w, h);
        var img = b.GetComponent<Image>(); if (img == null) img = b.gameObject.AddComponent<Image>();
        img.sprite = art; img.type = Image.Type.Simple; img.color = Color.white; img.preserveAspect = false; img.raycastTarget = true;
        foreach (Transform c in b) c.gameObject.SetActive(false);
        Destroy(b, "NewLabel"); Destroy(b, "Ico");
        RectTransform lr = NewRt("NewLabel", b);
        TLc(lr, 0.645f * w, h * 0.5f, 0.60f * w, h);
        var lt = AddText(lr, f, label, size, TextAnchor.MiddleCenter, Color.white);
        lt.horizontalOverflow = HorizontalWrapMode.Wrap; lt.verticalOverflow = VerticalWrapMode.Truncate;
        lt.resizeTextForBestFit = true; lt.resizeTextMinSize = 16; lt.resizeTextMaxSize = size;
        var o = lr.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(3, -3);
        if (ico != null)
        {
            float isz = h * 0.56f;
            RectTransform ir = NewRt("Ico", b);
            TLc(ir, 0.186f * w, h * 0.5f, isz, isz);
            var ii = ir.gameObject.AddComponent<Image>(); ii.sprite = ico; ii.preserveAspect = true; ii.raycastTarget = false;
        }
        AddOnce<PressFeedback>(b);
        var btn = b.GetComponent<Button>();
        if (btn != null) { var cb = btn.colors; cb.disabledColor = Color.white; btn.colors = cb; }
    }

    static Text Label(Transform parent, Font f, string text, int size, TextAnchor a, Color c, float x, float y, float w, float h)
    {
        RectTransform r = NewRt("Lbl", parent);
        TL(r, x, y, w, h);
        var t = AddText(r, f, text, size, a, c);
        var o = r.gameObject.AddComponent<Outline>(); o.effectColor = Navy; o.effectDistance = V(2, -2);
        return t;
    }

    // ---- helpers ----------------------------------------------------------------
    static Vector2 V(float x, float y) { return new Vector2(x, y); }
    static void TL(RectTransform r, float x, float y, float w, float h)
    { r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0, 1); r.anchoredPosition = V(x, -y); r.sizeDelta = V(w, h); }
    static void TLc(RectTransform r, float cx, float cy, float w, float h)
    { r.anchorMin = r.anchorMax = V(0, 1); r.pivot = V(0.5f, 0.5f); r.anchoredPosition = V(cx, -cy); r.sizeDelta = V(w, h); }
    static void Stretch(RectTransform r)
    { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = V(0.5f, 0.5f); r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero; }
    static RectTransform NewRt(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }
    static void Destroy(Transform parent, string childName) { Transform c = parent.Find(childName); if (c != null) Object.DestroyImmediate(c.gameObject); }
    static void AddOnce<T>(Transform t) where T : Component { if (t.GetComponent<T>() == null) t.gameObject.AddComponent<T>(); }
    static Image Img(RectTransform r, Sprite s, Image.Type type, Color c, bool raycast)
    { var img = r.gameObject.AddComponent<Image>(); img.sprite = s; img.type = type; img.color = c; img.raycastTarget = raycast; return img; }
    static Text AddText(RectTransform r, Font f, string text, int size, TextAnchor anchor, Color c)
    {
        var t = r.gameObject.AddComponent<Text>();
        t.font = f; t.text = text; t.fontSize = size; t.fontStyle = FontStyle.Normal; t.alignment = anchor; t.color = c;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false;
        return t;
    }
    static Sprite Setup(string dir, string file, int maxSize) { return SetupB(dir, file, maxSize, Vector4.zero); }
    static Sprite SetupB(string dir, string file, int maxSize, Vector4 border)
    {
        string path = dir + file;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("Missing sprite file: " + path); return null; }
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.maxTextureSize = maxSize;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.spriteBorder = border;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
