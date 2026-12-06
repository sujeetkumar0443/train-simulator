using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject Blackpanal;
    public GameObject[] Levels;
    public GameObject[] Camera;
    public GameObject[] EndCamera;
    public GameObject[] ControlBtns;
    public GameObject Canvas;
    public bool Isright;
    public GameObject Singnals;
    private bool levelCompleted = false;
    public Text[] timerTexts;
    private float elapsedTime;
    public static GameManager instance;
    public AudioSource horn;
    private int lastShownSecond = -1;
    public LevelPassengers passengers;
    public TutorialFlow intro;
    public LevelResult results;
    private void Update()
    {
        if (levelCompleted) return;
        elapsedTime += Time.deltaTime;
        int wholeSeconds = Mathf.FloorToInt(elapsedTime);
        if (wholeSeconds != lastShownSecond)
        {
            lastShownSecond = wholeSeconds;
            UpdateTimerDisplay();
        }
    }
    private void Awake()
    {
        instance = this;
        if (passengers == null) passengers = GetComponent<LevelPassengers>();
        if (intro == null) intro = GetComponent<TutorialFlow>();
        if (results == null) results = GetComponent<LevelResult>();
    }
    private void Start()
    {
        //MainMenu.level = 2;
        AudioListener.volume = 1;
        Levels[MainMenu.level].SetActive(true);
        intro.Begin();
        if (AdsManager.instance != null) AdsManager.instance.showAdmobAdpativeBannerTop();
        if (AdsManager.instance != null) AdsManager.instance.hideAdmobBottomLeftBanner();

    }
    void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        string timeString = $"{minutes:00}:{seconds:00}";

        // Update all text fields in the array
        foreach (Text text in timerTexts)
        {
            if (text != null)
                text.text = timeString;
        }
    }
    public void LevelCompleted()
    {
        levelCompleted = true;
    }

    public void Isleftright()
    {
        Isright = true;
    }
    public void ShowInterstitial()
    {
        if (AdsManager.instance != null) AdsManager.instance.ShowInterstitial();
    }
    public void ShowEndBanner()
    {
        if (AdsManager.instance != null) AdsManager.instance.showAdMobRectangleBannerBottomLeft();
    }
    // Level result flow lives in LevelResult. These stay so existing scene UnityEvents keep working.
    public void LevelComplete() { results.LevelComplete(); }
    public void LevelFailed() { results.LevelFailed(); }
    public void UpdateCashUI() { results.UpdateCashUI(); }
    public void Next() { results.Next(); }
    public void Retry() { results.Retry(); }
    public void Home() { results.Home(); }
    // Door / passenger logic lives in LevelPassengers. These stay so existing scene UnityEvents keep working.
    public void OpenDoor() { passengers.OpenDoor(); }
    public void CloseDoor() { passengers.CloseDoor(); }
    public void RightTriggers() { passengers.RightTriggers(); }
    public void LeftTriggers() { passengers.LeftTriggers(); }
    public void Pause()
    {
        ShowInterstitial();
        Time.timeScale = 0;
        AudioListener.volume = 0;
        Canvas.gameObject.SetActive(false);
        Singnals.SetActive(false);
    }
    public void Resume()
    {
        ShowInterstitial();
        Time.timeScale = 1;
        AudioListener.volume = 1;
        Canvas.gameObject.SetActive(true);
        Singnals.SetActive(true);
    }

    public void Skips()
    {
        ShowInterstitial();
        intro.Skips();
    }
  

}
