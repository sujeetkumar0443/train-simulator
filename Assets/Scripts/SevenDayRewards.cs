using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class SevenDayRewards : MonoBehaviour
{
    public MainMenu main;                    // Reference to your Mainmenu script
    public Button[] rewardButtons;           // Array of reward buttons
    public GameObject[] lockImages;          // Array for lock images
    public GameObject[] countDownImages;     // Array for countdown images
    public GameObject[] claimedImages;       // Array for claimed images
    public Text[] timerText;                 // Array of Text to display the 24-hour timer (two texts)
    public int[] coinRewards;                // Array to hold different coinCash rewards for each day
    public Button claimButton;               // Button to claim the reward

    private DateTime lastClaimTime;
    private int currentDay = 0;
    private int selectedDay = -1;
    public float rewardInterval = 86400f;
    private bool isRewardSelected = false; // Flag to track reward selection

    void Start()
    {
        InitializeRewards();
    }

    void Update()
    {
        UpdateTimer();
    }

    // Safe load: never throws on a bad / old-format / other-language date string
    static DateTime LoadClaimTime()
    {
        string raw = PlayerPrefs.GetString("LastClaimTime", "");
        DateTime dt;
        if (!string.IsNullOrEmpty(raw))
        {
            if (DateTime.TryParse(raw, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out dt)) return dt;
            if (DateTime.TryParse(raw, out dt)) return dt;
        }
        return DateTime.MinValue;
    }

    void InitializeRewards()
    {
        // Load last claim time and current day
        lastClaimTime = LoadClaimTime();
        currentDay = PlayerPrefs.GetInt("CurrentDay", 0);

        for (int i = 0; i < rewardButtons.Length; i++)
        {
            if (i < currentDay) // Rewards already claimed
            {
                claimedImages[i].SetActive(true);
                lockImages[i].SetActive(false);
                countDownImages[i].SetActive(false);
                rewardButtons[i].interactable = false;
            }
            else if (i == currentDay) // Current reward
            {
                claimedImages[i].SetActive(false);
                lockImages[i].SetActive(false);
                countDownImages[i].SetActive(true);
                rewardButtons[i].interactable = false;
            }
            else // Future rewards
            {
                claimedImages[i].SetActive(false);
                lockImages[i].SetActive(true);
                countDownImages[i].SetActive(false);
                rewardButtons[i].interactable = false;
            }
        }

        // CLAIM is always available: it collects the reward when ready and otherwise just continues
        claimButton.gameObject.SetActive(true);
        claimButton.interactable = true;
    }
    IEnumerator rewardbtn()
    {
        yield return new WaitForSeconds(3f);
        claimButton.gameObject.SetActive(true);
    }

    void UpdateTimer()
    {
        if (currentDay >= rewardButtons.Length)
            return;

        TimeSpan timeSinceLastClaim = DateTime.Now - lastClaimTime;

        // Ensure that the timeSinceLastClaim doesn't result in negative values
        if (timeSinceLastClaim.TotalSeconds < 0)
        {
            timeSinceLastClaim = TimeSpan.Zero;
        }

        if (isRewardSelected)
        {
            return; // Exit early if reward is selected
        }


        // Check if 24 hours have passed
        if (timeSinceLastClaim.TotalSeconds >= rewardInterval) // 24 hours = 86400 seconds
        {
            countDownImages[currentDay].SetActive(false);
            lockImages[currentDay].SetActive(false);
            rewardButtons[currentDay].interactable = true;
            timerText[0].text = "Collect Reward";
            timerText[1].text = "Collect Reward";

            StartCoroutine(ReactivateHandImage());
        }
        else
        {
            // Calculate the remaining time until 24 hours is up
            TimeSpan timeRemaining = TimeSpan.FromSeconds(rewardInterval) - timeSinceLastClaim;
            timerText[0].text = string.Format("{0:D2}:{1:D2}:{2:D2}", timeRemaining.Hours, timeRemaining.Minutes, timeRemaining.Seconds);
            timerText[1].text = string.Format("{0:D2}:{1:D2}:{2:D2}", timeRemaining.Hours, timeRemaining.Minutes, timeRemaining.Seconds);

        }
    }
    private IEnumerator ReactivateHandImage()
    {
        yield return new WaitForSeconds(1f); // Wait for 3 seconds
       // Hand_image[1].SetActive(false);
    }

    public void SelectDay(int dayIndex)
    {
        selectedDay = dayIndex;
        claimButton.interactable = true; // Show the Claim button

        isRewardSelected = true; // Mark the reward as selected
    }

    public void ClaimSelectedReward()
    {
        if (currentDay >= rewardButtons.Length || rewardButtons[currentDay].interactable == false)
            return;

        CollectReward(currentDay);
        //StartCoroutine(Coinss());
        claimButton.interactable = true;
        isRewardSelected = false; // Reset the selection flag
        Debug.Log("Total Cash: " + PlayerPrefs.GetInt("TotalCash", 0));
        if (AdsManager.instance != null) AdsManager.instance.ShowRewardedVideo();

    }

    //IEnumerator Coinss()
    //{
    //    main.MainCanvas.renderMode = RenderMode.ScreenSpaceCamera;
    //    main.Coins_Cam.SetActive(true);
    //    COin_Effect[selectedDay].SetActive(true);
    //    yield return new WaitForSeconds(2f);
    //    main.MainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
    //    main.Coins_Cam.SetActive(false);
    //    COin_Effect[selectedDay].SetActive(false);
    //    //main.daily_RewardPannel.SetActive(false);
    //    //main.Main_Pannel.SetActive(true);
    //}

    void CollectReward(int dayIndex)
    {

        UpdateTotalScore(coinRewards[dayIndex]);

        // Update last claim time and increment the current day
        lastClaimTime = DateTime.Now;
        PlayerPrefs.SetString("LastClaimTime", lastClaimTime.ToString("o", System.Globalization.CultureInfo.InvariantCulture));

        claimedImages[dayIndex].SetActive(true);
        lockImages[dayIndex].SetActive(false);
        countDownImages[dayIndex].SetActive(false);
        rewardButtons[dayIndex].interactable = false;

        currentDay++;
        if (currentDay < rewardButtons.Length)
        {
            // Update visuals for the new current day
            lockImages[currentDay].SetActive(false);
            countDownImages[currentDay].SetActive(true);
            rewardButtons[currentDay].interactable = false;
        }
        else
        {
            currentDay = 0; // Reset to day 1 after day 7 is claimed

            for (int i = 0; i < claimedImages.Length; i++)
            {
                claimedImages[i].SetActive(false);
                lockImages[i].SetActive(true);
                countDownImages[i].SetActive(false);
                rewardButtons[i].interactable = false;
            }
            lockImages[currentDay].SetActive(false);
            countDownImages[currentDay].SetActive(true);
        }
       // main.UpdateTotalScoreUI();
        PlayerPrefs.SetInt("CurrentDay", currentDay);
        PlayerPrefs.Save();
    }
    void UpdateTotalScore(int bonus)
    {
        int currentCash = PlayerPrefs.GetInt("TotalCash", 0);  // Use unified cash key
        int updatedCash = currentCash + bonus;

        PlayerPrefs.SetInt("TotalCash", updatedCash);
        PlayerPrefs.Save();

        // Update all linked UI elements in the MainMenu
        if (main != null && main.Totalcash.Length > 0)
        {
            for (int i = 0; i < main.Totalcash.Length; i++)
            {
                if (main.Totalcash[i] != null)
                {
                    main.Totalcash[i].text = updatedCash.ToString("N0") + "$"; // e.g., 1,000$
                }
            }
        }
    }
}
