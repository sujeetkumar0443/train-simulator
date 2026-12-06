using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using WSMGameStudio.RailroadSystem;

// Level intro timeline, tutorial steps and skip button, split out of GameManager.
public class TutorialFlow : MonoBehaviour
{
    public GameObject Blackpanal;
    public GameObject Canvas;
    public GameObject[] Trains;
    public GameObject[] Tutorial;
    public GameObject[] ControlBtns;
    public PlayableDirector[] StartTimelines;
    public Button skip;

    // Called from GameManager.Start()
    public void Begin()
    {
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
        yield return new WaitUntil(() => GameManager.instance.Isright == true);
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

    public void Skips()
    {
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
