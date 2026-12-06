using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Menu: Train Simulator > Apply Button + Panel Animations (run in MainMenu AND Gameplay scenes, then Ctrl+S)
public static class BuildAnimations
{
    static readonly string[] PopNames = { "ModeUI", "LevelUI", "TrainUI", "RewardUI" };
    static readonly string[] PulseNames = { "Claim", "Accept", "Next", "Select", "Buy", "Resume", "Start" };

    [MenuItem("Train Simulator/Apply Button + Panel Animations")]
    public static void Apply()
    {
        int btns = 0, pops = 0, slides = 0, pulses = 0;
        var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Transform t in all)
        {
            if (!t.gameObject.scene.IsValid() || EditorUtility.IsPersistent(t.gameObject)) continue;
            // 1) every button gets the springy press
            if (t.GetComponent<Button>() != null && t.GetComponent<PressFeedback>() == null)
            { Undo.AddComponent<PressFeedback>(t.gameObject); btns++; }
            // 2) popups: the centred box pops in
            if (t.name == "Box" && t.parent != null && t.parent.name == "PopUI" && t.GetComponent<UiPopIn>() == null)
            { Undo.AddComponent<UiPopIn>(t.gameObject); pops++; }
            // 3) full screens: gentle pop + fade
            if (System.Array.IndexOf(PopNames, t.name) >= 0 && t.GetComponent<UiPopIn>() == null)
            {
                var p = Undo.AddComponent<UiPopIn>(t.gameObject); p.startScale = 0.96f; p.duration = 0.28f; pops++;
            }
            // 4) main-menu button stack slides in
            if (t.name == "ModeButtons" && t.GetComponent<UiSlideIn>() == null)
            { Undo.AddComponent<UiSlideIn>(t.gameObject); slides++; }
            // 5) call-to-action buttons breathe
            if (System.Array.IndexOf(PulseNames, t.name) >= 0 && t.GetComponent<Button>() != null && t.GetComponent<UiPulse>() == null
                && t.GetComponent<RectTransform>().rect.width > 200f)
            { var u = Undo.AddComponent<UiPulse>(t.gameObject); u.amount = 0.03f; u.speed = 2.6f; pulses++; }
        }
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        FinishAll.Info("Animations", "Added: " + btns + " button press effects, " + pops + " panel pop-ins, " + slides + " slide-in stacks, " + pulses + " pulsing buttons.\nPress Play to see them, then Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }
}
