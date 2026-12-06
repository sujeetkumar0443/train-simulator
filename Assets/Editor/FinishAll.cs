using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// One-click finishers. Open the scene, click the menu item, wait. It rebuilds the screens, makes the UI responsive and SAVES the scene.
public static class FinishAll
{
    public static bool Quiet;
    public static void Info(string title, string msg, string ok = "OK") { if (!Quiet) EditorUtility.DisplayDialog(title, msg, ok); }

    const string MainMenuPath = "Assets/NewAssets/Scenes/MainMenu.unity";
    const string GameplayPath = "Assets/NewAssets/Scenes/Gameplay.unity";

    // ONE CLICK: rebuilds every screen in both scenes in the right order, saves them,
    // then reopens MainMenu so pressing Play tests the game from splash to end.
    [MenuItem("Train Simulator/>> BUILD EVERYTHING (splash to end) <<", false, 0)]
    public static void Everything()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { EditorUtility.DisplayDialog("Build Everything", "Stop Play mode first.", "OK"); return; }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(MainMenuPath) == null || AssetDatabase.LoadAssetAtPath<SceneAsset>(GameplayPath) == null)
        { EditorUtility.DisplayDialog("Build Everything", "Scene not found:\n" + MainMenuPath + "\n" + GameplayPath, "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var log = new System.Text.StringBuilder();
        int fails = 0;
        Quiet = true;
        try
        {
            Step(log, ref fails, "App icon", SetAppIcon.Run);
            Step(log, ref fails, "Train catalog", BuildTrainCatalog.Run);

            // ---- MainMenu scene: splash/loading, privacy, profile, menu, mode, levels, garage, rewards, settings ----
            EditorUtility.DisplayProgressBar("Build Everything", "MainMenu scene...", 0.2f);
            var mm = EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
            Step(log, ref fails, "MainMenu: Loading / Splash", BuildLoadingScreens.Build);
            Step(log, ref fails, "MainMenu: Privacy", BuildPrivacy.Build);
            Step(log, ref fails, "MainMenu: Profile flow", BuildProfileFlow.Build);
            Step(log, ref fails, "MainMenu: 3D backdrop", BuildBackdrop.Build);
            Step(log, ref fails, "MainMenu: Main menu", BuildMainMenuFinal.Build);
            Step(log, ref fails, "MainMenu: Mode selection", BuildModeScreen.Build);
            Step(log, ref fails, "MainMenu: Level selection", BuildLevelScreen.Build);
            Step(log, ref fails, "MainMenu: Train garage", BuildGarageScreen.Build);
            Step(log, ref fails, "MainMenu: Daily rewards", BuildRewardScreen.Build);
            Step(log, ref fails, "MainMenu: Settings", BuildSettingsScreen.Build);
            Step(log, ref fails, "MainMenu: Animations", BuildAnimations.Apply);
            Step(log, ref fails, "MainMenu: Responsive", () => BuildResponsive.Run());
            EditorSceneManager.SaveScene(mm);
            log.AppendLine("SAVED MainMenu");

            // ---- Gameplay scene: loading, HUD, pause / complete / failed ----
            EditorUtility.DisplayProgressBar("Build Everything", "Gameplay scene...", 0.6f);
            var gp = EditorSceneManager.OpenScene(GameplayPath, OpenSceneMode.Single);
            Step(log, ref fails, "Gameplay: Loading", BuildLoadingScreens.Build);
            Step(log, ref fails, "Gameplay: HUD", BuildHud.Build);
            Step(log, ref fails, "Gameplay: Pause / Complete / Failed", BuildGamePanels.Build);
            Step(log, ref fails, "Gameplay: Animations", BuildAnimations.Apply);
            Step(log, ref fails, "Gameplay: Responsive", () => BuildResponsive.Run());
            EditorSceneManager.SaveScene(gp);
            log.AppendLine("SAVED Gameplay");

            AssetDatabase.SaveAssets();

            // back to the first scene so Play starts from the splash
            EditorSceneManager.OpenScene(MainMenuPath, OpenSceneMode.Single);
        }
        catch (System.Exception e) { fails++; log.AppendLine("STOPPED: " + e.Message); Debug.LogException(e); }
        finally { Quiet = false; EditorUtility.ClearProgressBar(); }

        Debug.Log("Build Everything\n" + log);
        EditorUtility.DisplayDialog("Build Everything",
            (fails == 0 ? "All done, both scenes saved.\nMainMenu is open: press Play to test splash -> menu -> gameplay -> end.\n\n"
                        : fails + " step(s) failed (see Console). The rest is saved.\n\n") + log, "OK");
    }

    static void Step(System.Text.StringBuilder log, ref int fails, string name, System.Action a)
    {
        try { a(); log.AppendLine("OK    " + name); }
        catch (System.Exception e) { fails++; log.AppendLine("FAIL  " + name + ": " + e.Message); Debug.LogException(e); }
    }

    [MenuItem("Train Simulator/FINISH - MainMenu scene (rebuild + save)")]
    public static void MainMenuScene()
    {
        var sc = SceneManager.GetActiveScene();
        if (sc.name != "MainMenu") { EditorUtility.DisplayDialog("Finish", "Open the MainMenu scene first (Assets/NewAssets/Scenes/MainMenu.unity), then run this again.", "OK"); return; }
        Quiet = true;
        try
        {
            BuildLoadingScreens.Build();
            BuildPrivacy.Build();
            BuildProfileFlow.Build();
            BuildBackdrop.Build();
            BuildMainMenuFinal.Build();
            BuildModeScreen.Build();
            BuildLevelScreen.Build();
            BuildGarageScreen.Build();
            BuildRewardScreen.Build();
            BuildSettingsScreen.Build();
            BuildAnimations.Apply();
            string r = BuildResponsive.Run();
            EditorSceneManager.SaveScene(sc);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Finish", "MainMenu scene rebuilt and SAVED.\n" + r + "\nNext: open the Gameplay scene and run 'FINISH - Gameplay scene'.", "OK");
        }
        finally { Quiet = false; }
    }

    [MenuItem("Train Simulator/FINISH - Gameplay scene (rebuild + save)")]
    public static void GameplayScene()
    {
        var sc = SceneManager.GetActiveScene();
        if (sc.name != "Gameplay") { EditorUtility.DisplayDialog("Finish", "Open the Gameplay scene first (Assets/NewAssets/Scenes/Gameplay.unity), then run this again.", "OK"); return; }
        Quiet = true;
        try
        {
            BuildAnimations.Apply();
            string r = BuildResponsive.Run();
            EditorSceneManager.SaveScene(sc);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Finish", "Gameplay scene updated and SAVED.\n" + r + "\nNow run Train Simulator > Build Test APK.", "OK");
        }
        finally { Quiet = false; }
    }
}
