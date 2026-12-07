using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Tools > Garage > Remove 5th Train (EP-20)
// Removes the last Garage train (EP-20, 4500) from the scene, the thumbnail strip, price list and TrainCatalog.
public static class FixGarage
{
    [MenuItem("Tools/Garage/Remove 5th Train (EP-20)")]
    public static void RemoveFifth()
    {
        if (EditorApplication.isPlaying) { EditorUtility.DisplayDialog("Garage", "Stop Play mode first.", "OK"); return; }
        var vsel = Object.FindFirstObjectByType<VehicleSelection>(FindObjectsInactive.Include);
        if (vsel == null) { EditorUtility.DisplayDialog("Garage", "Open the MainMenu scene first (VehicleSelection not found).", "OK"); return; }

        // 1. thumbnail strip: delete the 5th thumbnail, trim arrays to 4
        var thumbs = Object.FindFirstObjectByType<TrainThumbs>(FindObjectsInactive.Include);
        if (thumbs != null && thumbs.buttons != null && thumbs.buttons.Length > 4)
        {
            if (thumbs.buttons[4] != null) Object.DestroyImmediate(thumbs.buttons[4].gameObject);
            var so = new SerializedObject(thumbs);
            foreach (var n in new[] { "buttons", "pics", "selectedFrames", "lockedTags" })
            {
                var p = so.FindProperty(n);
                if (p != null && p.arraySize > 4) p.arraySize = 4;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 2. EP20 object + selection arrays
        if (vsel.GarageVehicles != null)
            foreach (Transform c in vsel.GarageVehicles.transform)
                if (c != null && c.name.StartsWith("EP20")) { Object.DestroyImmediate(c.gameObject); break; }
        var vs = new SerializedObject(vsel);
        var veh = vs.FindProperty("Vehicle"); if (veh.arraySize > 4) veh.arraySize = 4;
        var price = vs.FindProperty("VehiclePrice"); if (price.arraySize > 4) price.arraySize = 4;
        vs.ApplyModifiedPropertiesWithoutUndo();

        // 3. stats panel fallback count
        var stats = Object.FindFirstObjectByType<TrainStatsPanel>(FindObjectsInactive.Include);
        if (stats != null) { stats.trainCount = 4; EditorUtility.SetDirty(stats); }

        // 4. catalog
        var cat = Resources.Load<TrainCatalog>("TrainCatalog");
        if (cat != null && cat.trains != null && cat.trains.Length > 4)
        {
            var cs = new SerializedObject(cat);
            cs.FindProperty("trains").arraySize = 4;
            cs.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(cat);
            AssetDatabase.SaveAssets();
        }
        if (SaveService.SelectedTrain > 3) SaveService.SelectedTrain = 0;

        EditorSceneManager.MarkSceneDirty(vsel.gameObject.scene);
        EditorSceneManager.SaveScene(vsel.gameObject.scene);
        Debug.Log("[Garage] 5th train removed. Garage now has 4 trains.");
    }
}
