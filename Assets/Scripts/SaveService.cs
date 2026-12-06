using UnityEngine;

// Single place for every saved value. Key strings are unchanged from the old code,
// so existing saves keep working.
public static class SaveService
{
    // ---- keys ----
    const string KCoins = "TotalCash";
    const string KSelectedTrain = "Player";
    const string KTrainOwned = "Vehicle";
    const string KLevel = "levels";
    const string KPlayerName = "PlayerName";
    const string KPlayerAge = "PlayerAge";
    const string KAvatar = "Profile";
    const string KCountry = "Country";
    const string KLastClaim = "LastClaimTime";
    const string KRewardDay = "CurrentDay";
    const string KProfileDone = "myPref";
    const string KPanelsShown = "HasShownPanels";

    public const int LevelCompleted = 2;

    // ---- coins ----
    public static int Coins
    {
        get { return PlayerPrefs.GetInt(KCoins, 0); }
        set { PlayerPrefs.SetInt(KCoins, value); }
    }

    // ---- trains ----
    public static int SelectedTrain
    {
        get { return PlayerPrefs.GetInt(KSelectedTrain, 0); }
        set { PlayerPrefs.SetInt(KSelectedTrain, value); }
    }
    public static bool IsTrainOwned(int index) { return index == 0 || PlayerPrefs.GetInt(KTrainOwned + index, 0) == 1; }
    public static void UnlockTrain(int index) { PlayerPrefs.SetInt(KTrainOwned + index, 1); }

    // ---- levels (0 = locked/new, 2 = completed) ----
    public static int GetLevelState(int level) { return PlayerPrefs.GetInt(KLevel + level, 0); }
    public static void SetLevelState(int level, int state) { PlayerPrefs.SetInt(KLevel + level, state); }

    // ---- profile ----
    public static string PlayerName
    {
        get { return PlayerPrefs.GetString(KPlayerName, ""); }
        set { PlayerPrefs.SetString(KPlayerName, value); }
    }
    public static string PlayerAge
    {
        get { return PlayerPrefs.GetString(KPlayerAge, ""); }
        set { PlayerPrefs.SetString(KPlayerAge, value); }
    }
    public static int Avatar
    {
        get { return PlayerPrefs.GetInt(KAvatar, 0); }
        set { PlayerPrefs.SetInt(KAvatar, value); }
    }
    public static int Country
    {
        get { return PlayerPrefs.GetInt(KCountry, 0); }
        set { PlayerPrefs.SetInt(KCountry, value); }
    }
    public static bool ProfileDone
    {
        get { return PlayerPrefs.GetInt(KProfileDone, 0) == 1; }
        set { PlayerPrefs.SetInt(KProfileDone, value ? 1 : 0); }
    }
    public static bool PanelsShown
    {
        get { return PlayerPrefs.GetInt(KPanelsShown, 0) == 1; }
        set { PlayerPrefs.SetInt(KPanelsShown, value ? 1 : 0); }
    }

    // ---- daily rewards ----
    public static string LastClaimTime
    {
        get { return PlayerPrefs.GetString(KLastClaim, ""); }
        set { PlayerPrefs.SetString(KLastClaim, value); }
    }
    public static int RewardDay
    {
        get { return PlayerPrefs.GetInt(KRewardDay, 0); }
        set { PlayerPrefs.SetInt(KRewardDay, value); }
    }

    public static void Save() { PlayerPrefs.Save(); }
}
