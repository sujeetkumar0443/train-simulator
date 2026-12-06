using UnityEngine;

// One place for the store / privacy links. Set PrivacyUrl to your own policy page before release.
public static class GameLinks
{
    // TODO: replace with your own privacy-policy URL
    public const string PrivacyUrl = "";

    public static void OpenPrivacy()
    {
        if (string.IsNullOrEmpty(PrivacyUrl)) { Debug.LogWarning("GameLinks.PrivacyUrl is not set yet."); return; }
        Application.OpenURL(PrivacyUrl);
    }

    // Opens this game's own store page (uses the package name from Player Settings)
    public static void OpenStore()
    {
        Application.OpenURL("https://play.google.com/store/apps/details?id=" + Application.identifier);
    }

    // Opens the system share sheet with a link to this game
    public static void Share()
    {
        string text = "Check out " + Application.productName + "! https://play.google.com/store/apps/details?id=" + Application.identifier;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var intent = new AndroidJavaObject("android.content.Intent"))
            using (var intentClass = new AndroidJavaClass("android.content.Intent"))
            using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                intent.Call<AndroidJavaObject>("setAction", "android.intent.action.SEND");
                intent.Call<AndroidJavaObject>("setType", "text/plain");
                intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text);
                using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Share"))
                    activity.Call("startActivity", chooser);
            }
        }
        catch (System.Exception e) { Debug.LogWarning("Share failed: " + e.Message); }
#else
        Debug.Log("Share: " + text);
#endif
    }
}
