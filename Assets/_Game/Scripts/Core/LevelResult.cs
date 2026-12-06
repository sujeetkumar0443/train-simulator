using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Level complete / failed, rewards, retry / next / home, split out of GameManager.
public class LevelResult : MonoBehaviour
{
    const int LevelReward = 800;   // coins for finishing a level
    public GameObject Blackpanal;
    public GameObject Canvas;
    public GameObject Singnals;
    public GameObject Loading;
    public GameObject LevelCompletePanal;
    public GameObject LevelFailedPanal;
    public Text[] Totalcash;

    public void LevelComplete()
    {
        StartCoroutine(End(LevelCompletePanal));
        SaveService.SetLevelState(MainMenu.level, SaveService.LevelCompleted);
        SaveService.Coins = SaveService.Coins + LevelReward;
        UpdateCashUI();
        GameManager.instance.ShowEndBanner();
        GameManager.instance.ShowInterstitial();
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
        GameManager.instance.ShowEndBanner();
        GameManager.instance.ShowInterstitial();

    }
    IEnumerator End(GameObject Panal)
    {
        GameManager.instance.LevelCompleted();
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
        GameManager.instance.ShowInterstitial();
        Time.timeScale = 1;
        Loading.SetActive(true);
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(scene);
    }
    IEnumerator Reloads(int scenee)
    {
        GameManager.instance.ShowInterstitial();
        Time.timeScale = 1; 
        yield return new WaitForSeconds(0.01f);
        SceneManager.LoadScene(scenee);
    }
}
