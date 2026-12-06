#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tools > Rebuild Garage Controls
// Recreates the Garage's Select / Buy / Free buttons, left-right arrows, thumbnail clicks and coin bar,
// and wires them to VehicleSelection. Open the MainMenu scene, run once, then save (Ctrl+S).
public static class RebuildGarageControls
{
    const string Dir = "Assets/UIAssets/Menu/";
    static readonly Color Navy = new Color(0.04f, 0.1f, 0.25f, 1f);
    static readonly Color Gold = new Color(1f, 0.86f, 0.3f, 1f);

    [MenuItem("Tools/Rebuild Garage Controls")]
    public static void Run()
    {
        GameObject garage = null, modeSel = null;
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (!go.scene.IsValid()) continue;
            if (go.name == "PLayerSelection") garage = go;
            else if (go.name == "ModeSelection") modeSel = go;
        }
        var vsel = Object.FindFirstObjectByType<VehicleSelection>(FindObjectsInactive.Include);
        if (garage == null || modeSel == null || vsel == null)
        { Debug.LogError("[GarageControls] Open the MainMenu scene first (PLayerSelection / ModeSelection / VehicleSelection not found)."); return; }
        Transform ui = garage.transform.Find("TrainUI");
        if (ui == null) { Debug.LogError("[GarageControls] TrainUI not found."); return; }
        Transform strip = ui.Find("ThumbStrip");

        Sprite sGreen = Spr("ga_btn_green.png"), sOrange = Spr("mm_btn_orange.png"), sPurple = Spr("mm_btn_purple.png"),
               aL = Spr("ga_arrow_left.png"), aR = Spr("ga_arrow_right.png"), sStrip = Spr("ga_strip.png"),
               sBar = Spr("mm_bar_currency.png"), sCoin = Spr("mm_coin.png");
        if (sGreen == null || sOrange == null || sPurple == null || aL == null || aR == null || sStrip == null || sBar == null)
        { Debug.LogError("[GarageControls] Missing sprites in " + Dir); return; }

        var anyText = ui.GetComponentInChildren<Text>(true);
        Font font = anyText != null ? anyText.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        AudioSource snd = null;
        foreach (var b in Resources.FindObjectsOfTypeAll<Button>())
        {
            if (!b.gameObject.scene.IsValid() || b.name != "Back") continue;
            for (int i = 0; i < b.onClick.GetPersistentEventCount() && snd == null; i++)
                snd = b.onClick.GetPersistentTarget(i) as AudioSource;
            if (snd != null) break;
        }

        // remove old versions of what we build (idempotent)
        foreach (string n in new[] { "Select", "Buy", "CoinBar" }) Kill(ui, n);
        if (strip != null) { Kill(strip, "LEft"); Kill(strip, "Right"); }

        // ---- action buttons, bottom-right, lined up with the thumbnail strip ----
        float sh = 1380f * sStrip.rect.height / sStrip.rect.width;
        float stripCy = 1080 - 40 - sh / 2f;
        const float bw = 420f, bx = 1450f;
        float bh = bw * sGreen.rect.height / sGreen.rect.width;

        var sel = MakeButton("Select", ui, sGreen, new Vector2(bx, -(stripCy - bh / 2f)), new Vector2(bw, bh));
        MakeLabel(sel.transform, font, "SELECT", 40, Color.white, 0.5f, 0.54f);
        if (snd != null) UnityEventTools.AddVoidPersistentListener(sel.onClick, snd.Play);
        UnityEventTools.AddVoidPersistentListener(sel.onClick, vsel.Select);
        UnityEventTools.AddBoolPersistentListener(sel.onClick, garage.SetActive, false);
        UnityEventTools.AddBoolPersistentListener(sel.onClick, modeSel.SetActive, true);

        float oh = bw * sOrange.rect.height / sOrange.rect.width;
        var buy = MakeButton("Buy", ui, sOrange, new Vector2(bx, -(stripCy - oh / 2f)), new Vector2(bw, oh));
        MakeLabel(buy.transform, font, "BUY", 36, Color.white, 0.5f, 0.68f);
        Text priceText = MakeLabel(buy.transform, font, "0", 34, Gold, 0.5f, 0.30f);
        priceText.name = "Price";
        if (snd != null) UnityEventTools.AddVoidPersistentListener(buy.onClick, snd.Play);
        UnityEventTools.AddVoidPersistentListener(buy.onClick, vsel.Buy);

        // free-unlock (watch ad) button sits above Buy, hides with it
        float ph = bw * sPurple.rect.height / sPurple.rect.width;
        var free = MakeButton("Reward", buy.transform, sPurple, new Vector2(0, ph + 14), new Vector2(bw, ph));
        MakeLabel(free.transform, font, "FREE", 34, Color.white, 0.5f, 0.5f);
        UnityEventTools.AddVoidPersistentListener(free.onClick, vsel.Rewarded);

        // ---- arrows inside the thumbnail strip ----
        GameObject left = null, right = null;
        if (strip != null)
        {
            float icy = sh * 0.456f, ih = sh * 0.64f, ah = ih * 0.62f, aw = ah * aL.rect.width / aL.rect.height;
            const float sw = 1380f, edge = 8f;
            var bl = MakeButton("LEft", strip, aL, new Vector2(edge, -icy), new Vector2(aw, ah), true);
            var br = MakeButton("Right", strip, aR, new Vector2(sw - edge - aw, -icy), new Vector2(aw, ah), true);
            UnityEventTools.AddVoidPersistentListener(bl.onClick, vsel.Left);
            UnityEventTools.AddVoidPersistentListener(br.onClick, vsel.Right);
            left = bl.gameObject; right = br.gameObject;

            // tap a thumbnail to jump to that train
            for (int i = 0; ; i++)
            {
                Transform th = strip.Find("Thumb" + i);
                if (th == null) break;
                var img = th.GetComponent<Image>();
                var tb = th.GetComponent<Button>();
                if (tb == null) tb = th.gameObject.AddComponent<Button>();
                if (img != null) { img.raycastTarget = true; tb.targetGraphic = img; }
                int n = tb.onClick.GetPersistentEventCount();
                for (int k = n - 1; k >= 0; k--) UnityEventTools.RemovePersistentListener(tb.onClick, k);
                UnityEventTools.AddIntPersistentListener(tb.onClick, vsel.GoTo, i);
            }
        }

        // ---- coin bar, top-right ----
        float cw = 420f, ch = cw * sBar.rect.height / sBar.rect.width;
        var barObj = new GameObject("CoinBar", typeof(RectTransform), typeof(Image));
        barObj.transform.SetParent(ui, false);
        var brt = (RectTransform)barObj.transform;
        brt.anchorMin = brt.anchorMax = new Vector2(1, 1); brt.pivot = new Vector2(1, 1);
        brt.anchoredPosition = new Vector2(-30, -20); brt.sizeDelta = new Vector2(cw, ch);
        var bimg = barObj.GetComponent<Image>(); bimg.sprite = sBar; bimg.preserveAspect = true; bimg.raycastTarget = false;
        if (sCoin != null)
        {
            var c = new GameObject("Coin", typeof(RectTransform), typeof(Image));
            c.transform.SetParent(barObj.transform, false);
            var crt = (RectTransform)c.transform;
            crt.anchorMin = crt.anchorMax = new Vector2(0, 0.5f); crt.pivot = new Vector2(0, 0.5f);
            crt.anchoredPosition = new Vector2(14, 0); crt.sizeDelta = new Vector2(ch * 0.8f, ch * 0.8f);
            var ci = c.GetComponent<Image>(); ci.sprite = sCoin; ci.preserveAspect = true; ci.raycastTarget = false;
        }
        Text coins = MakeLabel(barObj.transform, font, "0", 42, Gold, 0.58f, 0.5f);
        coins.name = "CoinText";

        // ---- hook everything into VehicleSelection ----
        vsel.buyButton = buy.gameObject;
        vsel.selectButton = sel.gameObject;
        vsel.BtnLeft = left;
        vsel.BtnRight = right;
        vsel.totalCoins = coins;
        vsel.price = priceText;
        Transform toast = ui.Find("NotEnoughMsg");
        if (toast != null) vsel.notEnoughMsg = toast.gameObject;
        EditorUtility.SetDirty(vsel);

        // buttons above the shades, toast on top
        buy.transform.SetAsLastSibling(); sel.transform.SetAsLastSibling(); barObj.transform.SetAsLastSibling();
        if (toast != null) toast.SetAsLastSibling();
        EditorSceneManager.MarkSceneDirty(garage.scene);
        Debug.Log("[GarageControls] Done. Turn on PLayerSelection to preview, then save the scene (Ctrl+S).");
    }

    static Sprite Spr(string f) { return AssetDatabase.LoadAssetAtPath<Sprite>(Dir + f); }

    static void Kill(Transform parent, string name)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
            if (parent.GetChild(i).name == name) Undo.DestroyObjectImmediate(parent.GetChild(i).gameObject);
    }

    // anchored top-left (pivot top-left, or middle-left for arrows)
    static Button MakeButton(string name, Transform parent, Sprite art, Vector2 pos, Vector2 size, bool midPivot = false)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(go, "Garage control");
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
        rt.pivot = midPivot ? new Vector2(0, 0.5f) : new Vector2(0, 1);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var img = go.GetComponent<Image>();
        img.sprite = art; img.type = Image.Type.Simple; img.preserveAspect = false;
        go.GetComponent<Button>().targetGraphic = img;
        return go.GetComponent<Button>();
    }

    // text centred horizontally at fx of the parent width, vertically at fy (0 bottom .. 1 top)
    static Text MakeLabel(Transform parent, Font font, string s, int size, Color col, float fx, float fy)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(fx, fy);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        var prt = parent as RectTransform;
        rt.sizeDelta = new Vector2(prt != null ? prt.sizeDelta.x * 0.7f : 300, size * 1.6f);
        var t = go.GetComponent<Text>();
        t.font = font; t.fontSize = size; t.text = s; t.color = col;
        t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
        var o = go.GetComponent<Outline>(); o.effectColor = Navy; o.effectDistance = new Vector2(2, -2);
        return t;
    }
}
#endif
