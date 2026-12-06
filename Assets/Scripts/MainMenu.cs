using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public static int level;
    public GameObject[] LevelButton;
    public Text[] Totalcash;
    public GameObject Mainmenu, loading, RewardPanal, finalprofile;
    public static int currentMode;
    public bool ismainmenu;
    public Button back;
    public static MainMenu Instance;
    public GameObject Prefpanels;
    private const string HasShownPanelsKey = "HasShownPanels";
    private void Update()
    {
        UpdateCashUI();
        if (ismainmenu == true)
        {
            back.gameObject.SetActive(true);
        }
    }
    private void Start()
    {
        if (AdsManager.instance != null)
            AdsManager.instance.hideAdmobTopBanner(); // no banner on the menu: it covers the UI
        PlayerPrefs.SetInt("myPref", 0);

        Instance = this;
        Time.timeScale = 1f;
        AudioListener.volume = 1f;
        for (int i = 0; i < LevelButton.Length; i++)
        {
            int levelState = PlayerPrefs.GetInt("levels" + i, 0);
            if (i == 0)
            {
                LevelButton[i].GetComponent<Button>().interactable = true;

                if (levelState == 2)
                {
                    LevelButton[i].transform.Find("Lock").gameObject.SetActive(false);
                    LevelButton[i].transform.Find("Played").gameObject.SetActive(true);
                }
                else
                {
                    LevelButton[i].transform.Find("Lock").gameObject.SetActive(false);
                    LevelButton[i].transform.Find("Played").gameObject.SetActive(false);
                }
            }
            else
            {
                int prevLevelState = PlayerPrefs.GetInt("levels" + (i - 1), 0);

                if (prevLevelState == 2)
                {
                    LevelButton[i].GetComponent<Button>().interactable = true;
                    LevelButton[i].transform.Find("Lock").gameObject.SetActive(false);
                    LevelButton[i].transform.Find("Played").gameObject.SetActive(false);

                    if (levelState == 2)
                    {
                        LevelButton[i].transform.Find("Lock").gameObject.SetActive(false);
                        LevelButton[i].transform.Find("Played").gameObject.SetActive(true);
                    }
                }
                else
                {
                    LevelButton[i].GetComponent<Button>().interactable = false;
                    LevelButton[i].transform.Find("Lock").gameObject.SetActive(true);
                    LevelButton[i].transform.Find("Played").gameObject.SetActive(false);
                }
            }
        }

        StartCoroutine(Loading());
        AdsManager.instance.hideAdmobBottomLeftBanner();
    }
    public void MarkPanelsAsShown()
    {
        PlayerPrefs.SetInt(HasShownPanelsKey, 1);

    }
    public void UpdateCashUI()
    {
        int totalCash = PlayerPrefs.GetInt("TotalCash", 0);

        for (int i = 0; i < Totalcash.Length; i++)
        {
            if (Totalcash[i] != null)
            {
                Totalcash[i].text = totalCash.ToString();
            }
        }
    }
    public void LoadLevel_Mode1(int levelindex)
    {
        //AdsManager.instance.ShowInterstitial();
        level = levelindex;
        StartCoroutine(LoadLevel());

    }

    public void Quite()
    {
        Application.Quit();
    }
    public void Privacy()
    {
        GameLinks.OpenPrivacy();
    }
    public void MOreGame()
    {
        // removed: old publisher link (no cross-promotion yet)
    }
    public void RateUs()
    {
        GameLinks.OpenStore();
    }
    public void ShareGame()
    {
        GameLinks.Share();
    }
    public void Ad()
    {
        // removed: old publisher promo link
    }
    public IEnumerator LoadLevel()
    {
        if (AdsManager.instance != null)
            AdsManager.instance.ShowInterstitial();
        loading.SetActive(true);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(1);

    }

    public IEnumerator Loading()
    {
        loading.SetActive(true);
        yield return new WaitForSeconds(3);
        loading.SetActive(false);
        if (PlayerPrefs.GetInt(HasShownPanelsKey, 0) == 0)
        {
            Prefpanels.SetActive(true);
            PlayerPrefs.SetInt(HasShownPanelsKey, 1);
            PlayerPrefs.Save();
            back.gameObject.SetActive(false);
        }
        else
        {
            //StartCoroutine(Loading());
            Mainmenu.SetActive(true);
            back.gameObject.SetActive(true);
        }
    }
    public void dailyback()
    {
        if (ismainmenu == true)
        {
            back.gameObject.SetActive(true);
        }

    }
    public void claimbutton()
    {
        //if (AdsManager.instance != null)
        //    AdsManager.instance.ShowRewardedVideo();
        if (PlayerPrefs.GetInt(HasShownPanelsKey, 0) == 0)
        {
            Prefpanels.SetActive(true);

        }
        else
        {
            Mainmenu.SetActive(true);

        }
    }
    public void booltrue()
    {
        ismainmenu = true;
    }
    public void showintesial()
    {
        if (AdsManager.instance != null)
            AdsManager.instance.ShowInterstitial();
    }

    //public void showbanner()
    //{
    //    AdsManager.instance.showAdmobAdpativeBannerTop();
    //    AdsManager.instance.showAdMobRectangleBannerBottomLeft();

    //}

    public void profilepanal()
    {
        int prefValue = PlayerPrefs.GetInt("myPref");
        if (prefValue == 1)
        {
            finalprofile.SetActive(false);
            Mainmenu.SetActive(true);
        }
        else
        {
            RewardPanal.SetActive(true);
            finalprofile.SetActive(false);
        }
        //AdsManager.instance.ShowInterstitial();
    }
    public void MakePrefOne()
    {
        PlayerPrefs.SetInt("myPref", 1);
        PlayerPrefs.Save();
    }
    public void Intersialad()
    {
        if (AdsManager.instance)
        {
            AdsManager.instance.ShowInterstitial();
        }
    }
    public void rewarded()
    {
        AdsManager.instance.ShowRewardedVideo();
    }
}


