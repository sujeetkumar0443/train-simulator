using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Build New Splash Screen
// Rebuilds the "Loading" panel of the OPEN scene with the new game-style layout.
// The old children are only switched off (not deleted), so it can be undone with Ctrl+Z
// or by deleting the "SplashUI" child and re-enabling the old ones.
public static class BuildSplashScreen
{
    const string SplashDir  = "Assets/UIAssets/Splash/";
    const string LogoPath   = "Assets/UIAssets/Group 1f (1).png";
    const string LocoPath   = "Assets/UIAssets/loading/Layer 939.png";
    const string CoachPath  = "Assets/UIAssets/loading/Layer 938.png";

    [MenuItem("Train Simulator/Build New Splash Screen")]
    public static void Build()
    {
        Sprite barFrame = Setup(SplashDir + "bar_frame.png", 32);
        Sprite barFill  = Setup(SplashDir + "bar_fill.png", 32);
        Sprite panel    = Setup(SplashDir + "panel.png", 24);
        Sprite chip     = Setup(SplashDir + "chip.png", 20);
        Sprite shade    = Setup(SplashDir + "shade_bottom.png", 0);
        Sprite logoSp   = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
        Sprite locoSp   = AssetDatabase.LoadAssetAtPath<Sprite>(LocoPath);
        Sprite coachSp  = AssetDatabase.LoadAssetAtPath<Sprite>(CoachPath);

        if (barFrame == null || barFill == null || panel == null || chip == null || shade == null ||
            logoSp == null || locoSp == null || coachSp == null)
        {
            EditorUtility.DisplayDialog("Splash", "Some sprites are missing. Check the Console.", "OK");
            return;
        }

        // find the "Loading" panel in the open scene
        var found = new List<Transform>();
        foreach (Transform tr in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (tr.name == "Loading" && tr.gameObject.scene.IsValid() && !EditorUtility.IsPersistent(tr.gameObject)
                && tr.GetComponent<Image>() != null)
                found.Add(tr);
        }
        if (found.Count != 1)
        {
            foreach (var f in found) Debug.LogWarning("Loading candidate: " + PathOf(f));
            EditorUtility.DisplayDialog("Splash",
                "Expected exactly one 'Loading' panel with an Image, found " + found.Count + ". See Console.", "OK");
            return;
        }

        Transform loading = found[0];
        Undo.IncrementCurrentGroup();
        Undo.SetCurrentGroupName("Build New Splash Screen");
        int undoGroup = Undo.GetCurrentGroup();

        // remove a previous build
        Transform old = loading.Find("SplashUI");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        // switch the old children off
        foreach (Transform child in loading)
        {
            if (child.gameObject.activeSelf)
            {
                Undo.RecordObject(child.gameObject, "Hide old splash child");
                child.gameObject.SetActive(false);
            }
        }

        // the old bar was animated by an Animator, which would fight the new script
        var anim = loading.GetComponent<Animator>();
        if (anim != null)
        {
            Undo.RecordObject(anim, "Disable splash animator");
            anim.enabled = false;
        }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // ---------- root ----------
        RectTransform root = NewRt("SplashUI", loading);
        Undo.RegisterCreatedObjectUndo(root.gameObject, "Create SplashUI");
        Stretch(root, 0, 0, 0, 0);

        // bottom shade
        RectTransform shadeRt = NewRt("BottomShade", root);
        Set(shadeRt, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 420));
        AddImg(shadeRt, shade, Image.Type.Simple, Color.white);

        // logo (right side, over the dark part of the photo)
        RectTransform logoRt = NewRt("Logo", root);
        Set(logoRt, C(), C(), C(), new Vector2(470, 250), new Vector2(560, 208));
        AddImg(logoRt, logoSp, Image.Type.Simple, Color.white);

        // tip card
        RectTransform card = NewRt("TipCard", root);
        Set(card, C(), C(), C(), new Vector2(470, -20), new Vector2(640, 150));
        AddImg(card, panel, Image.Type.Sliced, Color.white);

        RectTransform chipRt = NewRt("TipChip", card);
        Set(chipRt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(28, 0), new Vector2(96, 42));
        AddImg(chipRt, chip, Image.Type.Sliced, Color.white);
        RectTransform chipTxt = NewRt("Text", chipRt);
        Stretch(chipTxt, 0, 0, 0, 0);
        AddText(chipTxt, font, "TIP", 26, TextAnchor.MiddleCenter, new Color(0.16f, 0.09f, 0f, 1f), false);

        RectTransform tipRt = NewRt("TipText", card);
        Stretch(tipRt, 34, 14, 34, 50);
        Text tipText = AddText(tipRt, font, "", 33, TextAnchor.MiddleLeft, Color.white, true);
        tipText.horizontalOverflow = HorizontalWrapMode.Wrap;
        tipText.verticalOverflow = VerticalWrapMode.Truncate;

        // bar frame
        RectTransform frame = NewRt("BarFrame", root);
        Set(frame, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, Vector2.zero);
        frame.offsetMin = new Vector2(120, 100);
        frame.offsetMax = new Vector2(-120, 156);
        AddImg(frame, barFrame, Image.Type.Sliced, Color.white);

        RectTransform barArea = NewRt("BarArea", frame);
        Stretch(barArea, 8, 8, 8, 8);

        RectTransform fill = NewRt("Fill", barArea);
        Set(fill, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
        fill.offsetMin = Vector2.zero;
        fill.offsetMax = Vector2.zero;
        AddImg(fill, barFill, Image.Type.Sliced, Color.white);

        // train: locomotive (+1 coach in the sprite) with two more coaches behind it
        RectTransform train = NewRt("Train", barArea);
        Set(train, new Vector2(0, 1), new Vector2(0, 1), new Vector2(1, 0), new Vector2(0, 6), new Vector2(577, 64));
        AddImg(train, locoSp, Image.Type.Simple, Color.white);

        RectTransform coaches = NewRt("Coaches", train);
        Set(coaches, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(1, 0.5f), Vector2.zero, new Vector2(582, 65));
        AddImg(coaches, coachSp, Image.Type.Simple, Color.white);

        // texts
        RectTransform loadRt = NewRt("LoadingText", root);
        Set(loadRt, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(120, 250), new Vector2(600, 80));
        Text loadingText = AddText(loadRt, font, "LOADING", 44, TextAnchor.LowerLeft, Color.white, true);

        RectTransform pctRt = NewRt("PercentText", root);
        Set(pctRt, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-120, 250), new Vector2(400, 100));
        Text percentText = AddText(pctRt, font, "0%", 72, TextAnchor.LowerRight, Color.white, true);

        RectTransform verRt = NewRt("VersionText", root);
        Set(verRt, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0), new Vector2(120, 36), new Vector2(600, 40));
        Text versionText = AddText(verRt, font, "v1.0", 26, TextAnchor.MiddleLeft, new Color(0.69f, 0.76f, 0.86f, 0.9f), true);

        // controller
        var ctrl = root.gameObject.AddComponent<SplashController>();
        ctrl.barArea = barArea;
        ctrl.fill = fill;
        ctrl.train = train;
        ctrl.logo = logoRt;
        ctrl.percentText = percentText;
        ctrl.loadingText = loadingText;
        ctrl.tipText = tipText;
        ctrl.versionText = versionText;

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(loading.gameObject.scene);
        Selection.activeGameObject = root.gameObject;
        Debug.Log("New splash screen built under '" + PathOf(loading) + "'. Save the scene (Ctrl+S).");
        EditorUtility.DisplayDialog("Splash", "New splash screen built.\nPress Ctrl+S to save the scene.", "OK");
    }

    // ---------- helpers ----------
    static Vector2 C() { return new Vector2(0.5f, 0.5f); }

    static Sprite Setup(string path, int border)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("Missing sprite file: " + path); return null; }
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.spriteBorder = new Vector4(border, border, border, border);
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static RectTransform NewRt(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Set(RectTransform r, Vector2 amin, Vector2 amax, Vector2 pivot, Vector2 pos, Vector2 size)
    {
        r.anchorMin = amin;
        r.anchorMax = amax;
        r.pivot = pivot;
        r.anchoredPosition = pos;
        r.sizeDelta = size;
    }

    static void Stretch(RectTransform r, float l, float b, float rgt, float t)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.pivot = new Vector2(0.5f, 0.5f);
        r.offsetMin = new Vector2(l, b);
        r.offsetMax = new Vector2(-rgt, -t);
    }

    static Image AddImg(RectTransform r, Sprite s, Image.Type type, Color c)
    {
        var img = r.gameObject.AddComponent<Image>();
        img.sprite = s;
        img.type = type;
        img.color = c;
        img.raycastTarget = false;
        return img;
    }

    static Text AddText(RectTransform r, Font font, string text, int size, TextAnchor anchor, Color c, bool outline)
    {
        var t = r.gameObject.AddComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.fontStyle = FontStyle.Bold;
        t.alignment = anchor;
        t.color = c;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        if (outline)
        {
            var o = r.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0, 0, 0, 0.8f);
            o.effectDistance = new Vector2(2, -2);
        }
        return t;
    }

    static string PathOf(Transform t)
    {
        string p = t.name;
        while (t.parent != null) { t = t.parent; p = t.name + "/" + p; }
        return p;
    }
}
