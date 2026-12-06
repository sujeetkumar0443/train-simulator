#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tools > Add Garage Back Button: puts a Back button on the Train Garage screen
// (top-left, same art as the other screens) that returns to the main menu.
// Open the MainMenu scene first, run it once, then save the scene (Ctrl+S).
public static class AddGarageBackButton
{
    [MenuItem("Tools/Add Garage Back Button")]
    public static void Run()
    {
        GameObject garage = null;
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
            if (go.scene.IsValid() && go.name == "PLayerSelection") { garage = go; break; }
        var main = Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include);
        if (garage == null || main == null || main.Mainmenu == null)
        { Debug.LogError("[GarageBack] Open the MainMenu scene first (PLayerSelection or MainMenu object not found)."); return; }

        Transform ui = garage.transform.Find("TrainUI");
        if (ui == null) ui = garage.transform;
        if (ui.Find("GarageBack") != null) { Debug.Log("[GarageBack] Already there."); return; }

        // reuse the click sound of the Mode screen's Back button
        AudioSource snd = null;
        foreach (var b in Resources.FindObjectsOfTypeAll<Button>())
        {
            if (!b.gameObject.scene.IsValid() || b.name != "Back") continue;
            for (int i = 0; i < b.onClick.GetPersistentEventCount(); i++)
            {
                snd = b.onClick.GetPersistentTarget(i) as AudioSource;
                if (snd != null) break;
            }
            if (snd != null) break;
        }

        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UIAssets/Menu/ms_back.png");
        var obj = new GameObject("GarageBack", typeof(RectTransform), typeof(Image), typeof(Button));
        Undo.RegisterCreatedObjectUndo(obj, "Add Garage Back Button");
        obj.transform.SetParent(ui, false);
        var rt = (RectTransform)obj.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(28, -18);
        float ratio = sprite != null ? sprite.rect.height / sprite.rect.width : 0.85f;
        rt.sizeDelta = new Vector2(112, 112 * ratio);
        var img = obj.GetComponent<Image>();
        img.sprite = sprite; img.preserveAspect = true;
        var btn = obj.GetComponent<Button>();
        btn.targetGraphic = img;

        if (snd != null) UnityEventTools.AddVoidPersistentListener(btn.onClick, snd.Play);
        UnityEventTools.AddBoolPersistentListener(btn.onClick, garage.SetActive, false);
        UnityEventTools.AddBoolPersistentListener(btn.onClick, main.Mainmenu.SetActive, true);

        obj.transform.SetAsLastSibling();
        EditorSceneManager.MarkSceneDirty(garage.scene);
        Debug.Log("[GarageBack] Added. Save the scene (Ctrl+S).");
    }
}
#endif
