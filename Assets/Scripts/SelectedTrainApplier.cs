using UnityEngine;
using UnityEngine.SceneManagement;
using WSMGameStudio.RailroadSystem;

// Applies the Garage-selected train (paint + handling) to the player trains in Gameplay.
// No scene setup needed: runs automatically whenever a scene with DemoUI_v3 loads.
public static class SelectedTrainApplier
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnLoaded;
        SceneManager.sceneLoaded += OnLoaded;
        Apply();
    }

    static void OnLoaded(Scene s, LoadSceneMode m) { Apply(); }

    public static void Apply()
    {
        var ui = DemoUI_v3.instance;
        var cat = TrainCatalog.Get();
        if (ui == null || ui.train == null || cat == null) return;
        var t = cat.Selected;
        if (t == null) return;

        foreach (var go in ui.train)
        {
            if (go == null) continue;
            Paint(go, cat.defaultBody, t.paint);
            var loco = go.GetComponent<SplineBasedLocomotive>();
            if (loco != null)
            {
                loco.AccelerationRate = t.accelRate;
                loco.BrakingDecelerationRate = t.brakeRate;
            }
        }
        // Top speed. Tutorial (level 0) is capped to 30 later by GameManager.Start.
        if (ui.maxSpeedSlider != null) ui.maxSpeedSlider.maxValue = t.topSpeed;
    }

    static void Paint(GameObject root, Material from, Material to)
    {
        if (from == null || to == null || from == to) return;
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
        {
            var mats = r.sharedMaterials;
            bool hit = false;
            for (int i = 0; i < mats.Length; i++)
                if (mats[i] == from) { mats[i] = to; hit = true; }
            if (hit) r.sharedMaterials = mats;
        }
    }
}
