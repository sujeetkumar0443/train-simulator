using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WSMGameStudio.RailroadSystem;

public class GameManager : MonoBehaviour
{
    public GameObject Blackpanal;
    public GameObject[] Levels;
    public GameObject[] Camera;
    public GameObject[] EndCamera;
    public GameObject[] ControlBtns;
    public GameObject controls;
    public GameObject Canvas;
    public AudioSource doorsound;
    public GameObject UiCanvas;
    public GameObject[] Trains;
    public GameObject[] Tutorial;
    public GameObject[] Lvl1Passengers;
    public GameObject[] Lvl2Passengers;
    public GameObject[] Lvl3Passengers;
    public GameObject[] Lvl4Passengers;
    public GameObject[] Right;
    public GameObject[] Left;
    public PlayableDirector[] StartTimelines;
    public bool Isright;
    public GameObject LevelCompletePanal;
    public GameObject Loading;
    public GameObject LevelFailedPanal;
    public GameObject Singnals;
    public Text[] Totalcash;
    const int LevelReward = 800;   // coins for finishing a level
    private bool levelCompleted = false;
    public Text[] timerTexts;
    private float elapsedTime;
    public static GameManager instance;
    Trigger trigger;
    public AudioSource horn;
    public Button skip;
    private int lastShownSecond = -1;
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
    }
    private void Start()
    {
        //MainMenu.level = 2;
        AudioListener.volume = 1;
        Levels[MainMenu.level].SetActive(true);
        if (MainMenu.level == 0)
        {
            foreach(GameObject aud in DemoUI_v3.instance.train)
            {
                aud.GetComponent<SplineBasedLocomotive>().BrakesSFX.volume = 0;
            }
            DemoUI_v3.instance.maxSpeedSlider.maxValue = 30;
            DemoUI_v3.instance.brakeSlider.gameObject.SetActive(false);
            DemoUI_v3.instance.maxSpeedSlider.gameObject.SetActive(false);
            DemoUI_v3.instance.hornbtn.gameObject.SetActive(false);
            StartCoroutine(Toturial(StartTimelines[0]));
            foreach (GameObject game in ControlBtns)
            {
                game.SetActive(false);
            }
        }
        else if (MainMenu.level >= 1 && MainMenu.level <= 4)
        {
            StartCoroutine(Lvls(StartTimelines[MainMenu.level], Trains[MainMenu.level]));
        }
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

    IEnumerator Toturial(PlayableDirector timeline)
    {
        timeline.gameObject.SetActive(true);
        skip.gameObject.SetActive(true);
        yield return new WaitUntil(() => timeline.state != PlayState.Playing);
        skip.gameObject.SetActive(false);
        Blackpanal.SetActive(true);
        yield return new WaitForSeconds(3f);
        Trains[0].SetActive(true);
        timeline.gameObject.SetActive(false);
        Blackpanal.SetActive(false);
        Canvas.SetActive(true);
        yield return new WaitUntil(() => DemoUI_v3.instance.Isengineon == true);
        Tutorial[0].SetActive(true);
        yield return new WaitUntil(() => DemoUI_v3.instance.Isacceleration == true);
        Tutorial[0].SetActive(false);
        yield return new WaitForSeconds(1.5f);
        DemoUI_v3.instance.maxSpeedSlider.gameObject.SetActive(true);
        Tutorial[1].SetActive(true);
        yield return new WaitUntil(() => DemoUI_v3.instance.Speedtutorial == true);
        Tutorial[1].SetActive(false);
        yield return new WaitForSeconds(2.5f);
        Time.timeScale = 0.5f;
        DemoUI_v3.instance.hornbtn.gameObject.SetActive(true);
        Tutorial[4].SetActive(true);
        yield return new WaitUntil(() => DemoUI_v3.instance.ishonk == true);
        Tutorial[4].SetActive(false);
        Time.timeScale = 1f;
        yield return new WaitForSeconds(4f);
        ControlBtns[0].SetActive(true);
        Tutorial[3].SetActive(true);
        Time.timeScale = 0.5f;
        yield return new WaitUntil(() => Isright == true);
        Tutorial[3].SetActive(false);
        Time.timeScale = 1f;
        yield return new WaitUntil(() => Trigger.instance != null && Trigger.instance.StartReversing);        
        Tutorial[2].SetActive(true);
        Time.timeScale = 0f;
        yield return new WaitUntil(() => DemoUI_v3.instance.Isreverse == true);
        Time.timeScale = 1f;
        Tutorial[2].SetActive(false);
        yield return new WaitForSeconds(2f);
        Tutorial[5].SetActive(true);
        ControlBtns[2].SetActive(true);
        Time.timeScale = 0.5f;
        yield return new WaitUntil(() => CameraSwitcherSimple.instance.IscameraClick == true);
        Time.timeScale = 1;
        Tutorial[5].SetActive(false);

    }
    IEnumerator Lvls(PlayableDirector Timeline, GameObject Train)
    {
        DemoUI_v3.instance.accelerationSlider.minValue = 0;
        Timeline.gameObject.SetActive(true);
        skip.gameObject.SetActive(true);
        yield return new WaitUntil(() => Timeline.state != PlayState.Playing);
        skip.gameObject.SetActive(false);
        Blackpanal.SetActive(true);
        yield return new WaitForSeconds(3f);
        Train.SetActive(true);
        Timeline.gameObject.SetActive(false);
        Blackpanal.SetActive(false);
        Canvas.SetActive(true);

    }

    public void Isleftright()
    {
        Isright = true;
    }
    void ShowInterstitial()
    {
        if (AdsManager.instance != null) AdsManager.instance.ShowInterstitial();
    }
    void ShowEndBanner()
    {
        if (AdsManager.instance != null) AdsManager.instance.showAdMobRectangleBannerBottomLeft();
    }
    public void LevelComplete()
    {
        StartCoroutine(End(LevelCompletePanal));
        SaveService.SetLevelState(MainMenu.level, SaveService.LevelCompleted);
        SaveService.Coins = SaveService.Coins + LevelReward;
        UpdateCashUI();
        ShowEndBanner();
        ShowInterstitial();
    }
    public void UpdateCashUI()
    {
        int totalCash = SaveService.Coins;

        for (int i = 0; i < Totalcash.Length; i++)
        {
            if (Totalcash[i] != null)
            {
                Totalcash[i].text = totalCash.ToString();
            }
        }
    }
    public void LevelFailed()
    {
        Singnals.SetActive(false);
        StartCoroutine(End(LevelFailedPanal));
        ShowEndBanner();
        ShowInterstitial();

    }
    IEnumerator End(GameObject Panal)
    {
        LevelCompleted();
        //UiCanvas.SetActive(false);
        //Time.timeScale = 0;
        Canvas.SetActive(false);
        Blackpanal.SetActive(true);
        yield return new WaitForSeconds(3f);
        Panal.SetActive(true);
        Blackpanal.SetActive(false);
        //AudioListener.volume = 0;
    }
    public void Next() {
       
        MainMenu.level++;
        if (MainMenu.level == 5)
        {
            StartCoroutine(Reload(0));
        }
        else
        {
        StartCoroutine(Reload(1));
        }
    }
    public void Retry() { StartCoroutine(Reload(1)); }
    public void Home() { StartCoroutine(Reloads(0)); }
    IEnumerator Reload(int scene)
    {
        ShowInterstitial();
        Time.timeScale = 1;
        Loading.SetActive(true);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(scene);
    }
    IEnumerator Reloads(int scenee)
    {
        ShowInterstitial();
        Time.timeScale = 1; 
        yield return new WaitForSeconds(0.01f);
        SceneManager.LoadScene(scenee);
    }
    public void OpenDoor()
    {
        StartCoroutine(open());

    }
    public void CloseDoor()
    {
        StartCoroutine(Close());
    }
    IEnumerator open()
    {
        doorsound.Play();
        foreach (GameObject game in Trains)
        {
            game.GetComponent<Animator>().SetBool("Open", true);
        }
        yield return new WaitForSeconds(3f);
        foreach (GameObject game in Lvl1Passengers)
        {
            game.GetComponent<WaypointMover>().enabled = true;
            game.GetComponent<Animator>().SetBool("Walk", true);
        }
        foreach (GameObject game in Lvl2Passengers)
        {
            game.SetActive(true);
            game.GetComponent<Animator>().SetBool("Walk", true);

        }
        foreach (GameObject game in Lvl3Passengers)
        {
            game.GetComponent<WaypointMover>().enabled = true;
            game.GetComponent<Animator>().SetBool("Walk", true);

        }
        foreach (GameObject game in Lvl4Passengers)
        {
            game.SetActive(true);
            game.GetComponent<Animator>().SetBool("Walk", true);

        }
        yield return new WaitForSeconds(8f);
        ControlBtns[4].SetActive(true);
    }
    IEnumerator Close()
    {
        foreach (GameObject game in Trains)
        {
            game.GetComponent<Animator>().SetBool("Close", true);
        }
        yield return new WaitForSeconds(3f);
        foreach (GameObject game in Lvl1Passengers)
        {
            game.GetComponent<WaypointMover>().enabled = false;
            game.GetComponent<Animator>().enabled = false;
        }
        yield return new WaitForSeconds(2f);
        LevelComplete();
    }
    IEnumerator Turn(GameObject[] r)
    {
        foreach (GameObject game in r)
        {
            game.SetActive(false);
        }
        yield return new WaitForSeconds(3f);
        foreach (GameObject game in r)
        {
            game.SetActive(false);
        }
    }
    public void RightTriggers()
    {
        StartCoroutine(Turn(Right));
    }
    public void LeftTriggers()
    {
        if (MainMenu.level == 0)
        {
            Isright = true;
        }
        StartCoroutine(Turn(Left));
    }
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
        if (MainMenu.level == 0)
        {

        StartCoroutine(skip0());
        }
        if(MainMenu.level > 0)
        {
            StartCoroutine(skip1());
        }

    }
    IEnumerator skip1()
    {
        skip.gameObject.SetActive(false);
        Trains[MainMenu.level].SetActive(true);
        DemoUI_v3.instance.accelerationSlider.minValue = 0;
        StartTimelines[MainMenu.level].gameObject.SetActive(false);
        Blackpanal.SetActive(false);
        yield return new WaitForSeconds(3f);
        Canvas.SetActive(true);
    }
    IEnumerator skip0()
    {
        skip.gameObject.SetActive(false);
        Trains[MainMenu.level].SetActive(true);
        StartTimelines[MainMenu.level].gameObject.SetActive(false);
        Blackpanal.SetActive(false);
        yield return new WaitForSeconds(3f);
        Canvas.SetActive(true);
    }
  

}
