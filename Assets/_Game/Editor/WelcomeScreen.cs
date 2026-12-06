using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class WelcomeScreen : EditorWindow
{
    private static readonly string websiteURL = "https://getunitycode.com";
    private static readonly string supportEmail = "admin@getunitycode.com";
    private static readonly string adsGuideURL = "https://getunitycode.com/integrate-ads"; // Replace with actual link
    private static readonly string bannerPath = "Assets/Editor/CompanyBanner.png";

    private static Texture2D banner;
    private const float ButtonWidth = 250f; // Uniform button width

    static WelcomeScreen()
    {
        EditorApplication.update += ShowOnStartup;
    }

    private static void ShowOnStartup()
    {
        EditorApplication.update -= ShowOnStartup;
        if (EditorPrefs.GetBool("ShowWelcomeScreen", true))
        {
            ShowWindow();
        }
    }

    [MenuItem("GetUnityCode/Welcome Screen")]
    public static void ShowWindow()
    {
        WelcomeScreen window = GetWindow<WelcomeScreen>(true, "Welcome to GetUnityCode!", true);
        window.minSize = new Vector2(500, 400);
    }

    private void OnEnable()
    {
        if (banner == null)
        {
            banner = AssetDatabase.LoadAssetAtPath<Texture2D>(bannerPath);
        }
    }

    private void OnGUI()
    {
        GUILayout.FlexibleSpace();

        DrawBanner();
        DrawWelcomeMessage();
        DrawButtons();
        DrawShowOnStartupToggle();

        GUILayout.FlexibleSpace();
    }

    private void DrawBanner()
    {
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (banner != null)
        {
            GUILayout.Label(banner, GUILayout.Width(300), GUILayout.Height(70));
        }
        else
        {
            GUILayout.Label("Banner Not Found\nPlease add an image at:\n" + bannerPath, EditorStyles.helpBox);
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
        GUILayout.Space(10);
    }

    private void DrawWelcomeMessage()
    {
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        GUILayout.Label("Welcome to GetUnityCode", EditorStyles.boldLabel);
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        GUILayout.Label("Thank you for purchasing from our website.", EditorStyles.wordWrappedLabel);
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();

        GUILayout.Space(10);
    }

    private void DrawButtons()
    {
        DrawCenteredButton("Visit Website", websiteURL);
        DrawCenteredButton("Contact Support", "mailto:" + supportEmail);
        DrawCenteredButton("How to Integrate Ads", adsGuideURL);
        GUILayout.Space(20);
    }

    private void DrawCenteredButton(string label, string url)
    {
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(label, GUILayout.Width(ButtonWidth)))
        {
            Application.OpenURL(url);
        }
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
        GUILayout.Space(5);
    }

    private void DrawShowOnStartupToggle()
    {
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();
        bool showAtStartup = GUILayout.Toggle(EditorPrefs.GetBool("ShowWelcomeScreen", true), "Show this window on startup");
        EditorPrefs.SetBool("ShowWelcomeScreen", showAtStartup);
        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }
}