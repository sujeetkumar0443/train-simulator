using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Gameplay HUD (skin only)
// Open the Gameplay scene, run, Ctrl+S. Only re-skins the existing HUD objects (positions and wiring are kept).
// To undo: close the scene WITHOUT saving.
public static class BuildHud
{
    const string Dir = "Assets/UIAssets/Menu/";
    const string FontPath = "Assets/UIAssets/Fonts/RussoOne_400Regular.ttf";

    [MenuItem("Train Simulator/Build New Gameplay HUD (skin only)")]
    public static void Build()
    {
        Sprite sPause = Setup(Dir, "tile_pause.png", 512, Vector4.zero);
        Sprite sCam = Setup(Dir, "tile_camera.png", 512, Vector4.zero);
        Sprite sHorn = Setup(Dir, "tile_horn.png", 512, Vector4.zero);
        Sprite sOff = Setup(Dir, "hud_engine_start.png", 512, Vector4.zero);
        Sprite sOn = Setup(Dir, "hud_engine_on.png", 512, Vector4.zero);
        Sprite sBox = Setup(Dir, "speed_box.png", 512, new Vector4(36, 36, 36, 36));
        Sprite sTrack = Setup(Dir, "slider_track.png", 256, new Vector4(44, 44, 44, 44));
        Sprite sFillSpeed = Setup(Dir, "slider_fill_white.png", 256, new Vector4(26, 26, 26, 26));
        Sprite sFillBrake = sFillSpeed;
        Sprite sHandle = Setup(Dir, "slider_handle.png", 256, new Vector4(30, 24, 30, 24));
        foreach (var s in new[] { sPause, sCam, sHorn, sOff, sOn, sBox, sTrack, sFillSpeed, sFillBrake, sHandle })
            if (s == null) { EditorUtility.DisplayDialog("HUD", "Some sprites are missing. See Console.", "OK"); return; }
        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Transform controls = One("controls", "Canvas");
        if (controls == null) { EditorUtility.DisplayDialog("HUD", "Could not find Canvas/controls. Open the Gameplay scene.", "OK"); return; }
        Tile(Child(controls, "Pause"), sPause, 130);
        Tile(Child(controls, "Caneras"), sCam, 130);
        Tile(Child(controls, "btnHorn"), sHorn, 130);
        foreach (string n in new[] { "Pause", "Caneras", "btnHorn" })
        {
            Transform tt = Child(controls, n);
            if (tt == null) continue;
            var r = (RectTransform)tt; r.pivot = new Vector2(0.5f, 0.5f);
            if (n == "btnHorn") { r.anchorMin = r.anchorMax = new Vector2(1f, 1f); r.anchoredPosition = new Vector2(-130, -110); }
            if (n == "Pause") r.anchoredPosition = new Vector2(130, -110);
            if (n == "Caneras") r.anchoredPosition = new Vector2(280, -110);
        }
        Transform engOn = Child(controls, "btnEngine ON");
        Round(engOn, sOn, 200);
        Transform canvas = controls.parent;
        Transform engOff = Child(canvas, "btnEngine");
        Round(engOff, sOff, 200);
        if (engOff != null && engOn != null)
        {
            // start button sits where the ON button is (right side, mid height) and pulses until pressed
            var r = (RectTransform)engOff;
            r.anchorMin = r.anchorMax = new Vector2(1f, 0.5f); 
            r.pivot = new Vector2(0.5f, 0.5f);
            ((RectTransform)engOn).pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2(-150, 90);
            ((RectTransform)engOn).anchorMin = ((RectTransform)engOn).anchorMax = new Vector2(1f, 0.5f);
            ((RectTransform)engOn).anchoredPosition = new Vector2(-150, 90);
            r.localScale = Vector3.one; ((RectTransform)engOn).localScale = Vector3.one;
            if (engOff.GetComponent<UiPulse>() == null) engOff.gameObject.AddComponent<UiPulse>();
        }

        Transform box = Child(controls, "SpeedBox");
        if (box != null)
        {
            var img = box.GetComponent<Image>();
            if (img != null)
            {
                Undo.RecordObject(img, "speedbox");
                img.sprite = sBox; img.type = Image.Type.Sliced; img.color = Color.white;
                ((RectTransform)box).sizeDelta = new Vector2(320, 105);
            }
            var tx = box.GetComponentInChildren<Text>(true);
            if (tx != null)
            {
                Undo.RecordObject(tx, "speedtext");
                tx.font = font; tx.fontSize = 52; tx.alignment = TextAnchor.MiddleCenter; tx.color = Color.white;
                tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.verticalOverflow = VerticalWrapMode.Overflow;
                var rt = (RectTransform)tx.transform;
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
                var o = tx.GetComponent<Outline>(); if (o == null) o = tx.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); o.effectDistance = new Vector2(2, -2);
            }
        }
        Sprite tl = Setup(Dir, "tile_left.png", 512, Vector4.zero), tr = Setup(Dir, "tile_right.png", 512, Vector4.zero);
        if (tl != null && tr != null)
        {
            Tile(Child(controls, "LefttBtn"), tl, 130);
            Tile(Child(controls, "RightBtn"), tr, 130);
        }
        // SKIP button (tutorial) under UiCanvas
        Sprite wBlue = Setup(Dir, "wbtn_blue.png", 2048, Vector4.zero);
        Transform skip = null;
        foreach (Transform c in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (c.name == "Skip" && c.parent != null && c.parent.name == "UiCanvas" && c.gameObject.scene.IsValid()) skip = c;
        if (skip != null && wBlue != null)
        {
            var si = skip.GetComponent<Image>();
            if (si != null)
            {
                Undo.RecordObject(si, "skip"); si.sprite = wBlue; si.type = Image.Type.Simple; si.color = Color.white;
                var sr = (RectTransform)skip; sr.sizeDelta = new Vector2(300, 300f * wBlue.rect.height / wBlue.rect.width);
                foreach (Transform c in skip) c.gameObject.SetActive(false);
                Transform old2 = Child(skip, "SkipLabel"); if (old2 != null) Object.DestroyImmediate(old2.gameObject);
                var lg = new GameObject("SkipLabel", typeof(RectTransform)); lg.layer = skip.gameObject.layer; lg.transform.SetParent(skip, false);
                var lr = (RectTransform)lg.transform; lr.anchorMin = new Vector2(0.31f, 0); lr.anchorMax = new Vector2(0.97f, 1); lr.offsetMin = lr.offsetMax = Vector2.zero;
                var lt = lg.AddComponent<Text>(); lt.font = font; lt.text = "SKIP"; lt.fontSize = 46; lt.alignment = TextAnchor.MiddleCenter; lt.color = Color.white; lt.raycastTarget = false;
                lt.horizontalOverflow = HorizontalWrapMode.Overflow;
                var lo = lg.AddComponent<Outline>(); lo.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.9f); lo.effectDistance = new Vector2(3, -3);
            }
        }
        StyleSlider(Child(controls, "AccelerationSlider"), "BRAKE", sTrack, sFillBrake, sHandle, font, false);
        StyleSlider(Child(controls, "MaxSpeedSlider"), "SPEED", sTrack, sFillSpeed, sHandle, font, true);
        EditorSceneManager.MarkSceneDirty(controls.gameObject.scene);
        FinishAll.Info("HUD", "HUD buttons re-skinned. Press Play to check, then Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }

    static void Tile(Transform t, Sprite s, float w)
    {
        if (t == null) return;
        Round(t, s, 0);
        ((RectTransform)t).sizeDelta = new Vector2(w, w * s.rect.height / s.rect.width);
    }

    static void StyleSlider(Transform t, string label, Sprite track, Sprite fill, Sprite handle, Font font, bool gradient)
    {
        if (t == null) return;
        var sl = t.GetComponent<Slider>();
        if (sl == null) return;
        Undo.RecordObject(sl.transform, "slider");
        var rt = (RectTransform)t;
        rt.localScale = Vector3.one;
        rt.sizeDelta = new Vector2(100, 280);
        // hide the old baked label / decoration art (anything that is not the slider parts)
        foreach (Transform c in t)
            if (c.name != "Background" && c.name != "Fill Area" && c.name != "Handle Slide Area" && c.name != "HudLabel") c.gameObject.SetActive(false);
        Transform bg = Child(t, "Background");
        if (bg != null) foreach (Transform c in bg) c.gameObject.SetActive(false);
        if (bg != null)
        {
            var bi = bg.GetComponent<Image>();
            if (bi != null) { Undo.RecordObject(bi, "bg"); bi.sprite = track; bi.type = Image.Type.Sliced; bi.color = Color.white; bi.preserveAspect = false; }
        }
        Transform fa = Child(t, "Fill Area");
        if (fa != null) { var far = (RectTransform)fa; far.anchorMin = Vector2.zero; far.anchorMax = Vector2.one; far.offsetMin = new Vector2(14, 14); far.offsetMax = new Vector2(-14, -14); }
        if (sl.fillRect != null)
        {
            var fi = sl.fillRect.GetComponent<Image>();
            if (fi != null)
            {
                Undo.RecordObject(fi, "fill"); fi.sprite = fill; fi.type = Image.Type.Sliced; fi.color = Color.white;
                var fc = t.GetComponent<SliderFillColor>();
                if (fc == null) fc = t.gameObject.AddComponent<SliderFillColor>();
                fc.slider = sl; fc.fill = fi; fc.useGradient = gradient;
                EditorUtility.SetDirty(fc);
            }
        }
        Transform ha = Child(t, "Handle Slide Area");
        if (ha != null) { var har = (RectTransform)ha; har.anchorMin = Vector2.zero; har.anchorMax = Vector2.one; har.offsetMin = new Vector2(0, 28); har.offsetMax = new Vector2(0, -28); }
        if (sl.handleRect != null)
        {
            var hi = sl.handleRect.GetComponent<Image>();
            if (hi != null) { Undo.RecordObject(hi, "handle"); hi.sprite = handle; hi.type = Image.Type.Sliced; hi.color = Color.white; hi.preserveAspect = false; }
            sl.handleRect.localScale = Vector3.one;
            sl.handleRect.sizeDelta = new Vector2(50, 56);
            foreach (Transform c in sl.handleRect) c.gameObject.SetActive(false);
        }
        Transform old = Child(t, "HudLabel");
        if (old != null) Object.DestroyImmediate(old.gameObject);
        var go = new GameObject("HudLabel", typeof(RectTransform));
        go.layer = t.gameObject.layer;
        go.transform.SetParent(t, false);
        var lr = (RectTransform)go.transform;
        lr.anchorMin = lr.anchorMax = new Vector2(0.5f, 1f); lr.pivot = new Vector2(0.5f, 0f);
        lr.anchoredPosition = new Vector2(0, 8); lr.sizeDelta = new Vector2(200, 50);
        var tx = go.AddComponent<Text>();
        tx.font = font; tx.text = label; tx.fontSize = 38; tx.alignment = TextAnchor.MiddleCenter; tx.color = new Color(1f, 0.86f, 0.3f, 1f);
        tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.verticalOverflow = VerticalWrapMode.Overflow; tx.raycastTarget = false;
        var o = go.AddComponent<Outline>(); o.effectColor = new Color(0.02f, 0.05f, 0.15f, 0.95f); o.effectDistance = new Vector2(2, -2);
    }

    static void Round(Transform t, Sprite s, float size)
    {
        if (t == null) return;
        var img = t.GetComponent<Image>();
        if (img == null) return;
        Undo.RecordObject(img, "hud");
        img.sprite = s; img.type = Image.Type.Simple; img.color = Color.white; img.preserveAspect = true;
        if (size > 0) ((RectTransform)t).sizeDelta = new Vector2(size, size);
        // keep the Text children (some scripts write to them) but make sure they don't cover the icon
        foreach (var tx in t.GetComponentsInChildren<Text>(true)) tx.color = new Color(1, 1, 1, 0);
    }

    static Transform Child(Transform p, string n)
    {
        foreach (Transform c in p) if (c.name == n) return c;
        return null;
    }

    static Transform One(string name, string parent)
    {
        var found = new List<Transform>();
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name && t.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(t.gameObject) && t.parent != null && t.parent.name == parent) found.Add(t);
        return found.Count == 1 ? found[0] : null;
    }

    static Sprite Setup(string dir, string file, int max, Vector4 border)
    {
        string path = dir + file;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("Missing sprite file: " + path); return null; }
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.maxTextureSize = max;
        ti.textureCompression = TextureImporterCompression.Uncompressed; ti.spriteBorder = border;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
