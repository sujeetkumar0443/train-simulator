using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Swaps shared environment materials for the current level's theme (Resources/Themes/Theme_L{level}).
public static class ThemeApplier
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        SceneManager.sceneLoaded -= OnLoaded;
        SceneManager.sceneLoaded += OnLoaded;
    }

    static void OnLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Object.FindFirstObjectByType<GameManager>() == null) return;
        var theme = Resources.Load<ThemeData>("Themes/Theme_L" + MainMenu.level);
        if (theme == null) { Debug.LogWarning("[Theme] none for level " + MainMenu.level); return; }

        var map = new Dictionary<Material, Material>();
        foreach (var p in theme.pairs)
            if (p.from != null && p.to != null) map[p.from] = p.to;

        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var mats = r.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < mats.Length; i++)
                if (mats[i] != null && map.TryGetValue(mats[i], out var m)) { mats[i] = m; changed = true; }
            if (changed) r.sharedMaterials = mats;
        }
        Debug.Log("[Theme] applied Theme_L" + MainMenu.level);
    }
}
