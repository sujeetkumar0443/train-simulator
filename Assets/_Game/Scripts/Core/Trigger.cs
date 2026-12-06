using System.Collections;
using UnityEngine;
using WSMGameStudio.RailroadSystem;
public class Trigger : MonoBehaviour
{
    public GameObject Aitrain;
    public GameObject SignPanal;
    public GameObject YellowSignal;
    public GameObject Redignal;
    public GameObject Greenignal;
    public GameObject[] Cars;
    public static Trigger instance;
    public bool StartReversing;
    public TriggerType Mytrigger;
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Train"))
        {
            this.gameObject.GetComponent<BoxCollider>().enabled = false;
            if (Mytrigger == TriggerType.Turorial)
            {
                if (MainMenu.level == 0)
                {
                    StartReversing = true;
                    DemoUI_v3.instance.accelerationSlider.maxValue = 0;

                }
            }
            if (Mytrigger == TriggerType.Complete)
            {
                if (MainMenu.level == 0)
                {
                    foreach (GameObject game in DemoUI_v3.instance.train)
                    {
                        game.GetComponent<SplineBasedLocomotive>().StopTrain();
                    }
                    GameManager.instance.LevelComplete();
                }
                else
                {
                    StartCoroutine(Complete());
                    foreach (GameObject game in DemoUI_v3.instance.train)
                    {
                        game.GetComponent<SplineBasedLocomotive>().StopTrain();
                    }
                }
            }
            if (Mytrigger == TriggerType.AiTrain)
            {

                if (Aitrain != null)
                {
                    Aitrain.SetActive(true);
                    StartCoroutine(Sign());
                }
            }
            if (Mytrigger == TriggerType.Signs)
            {

                if (SignPanal != null)
                {
                    StartCoroutine(Sign());
                }
            }
            if (Mytrigger == TriggerType.StationStop)
            {
                GameManager.instance.horn.Play();
                foreach (GameObject game in DemoUI_v3.instance.train)
                {
                    game.GetComponent<SplineBasedLocomotive>().ToggleEngine();

                }
            }
            if (Mytrigger == TriggerType.failed)
            {
                foreach (GameObject game in DemoUI_v3.instance.train)
                {
                    game.GetComponent<SplineBasedLocomotive>().ToggleEngine();
                }
                GameManager.instance.LevelFailed();
            }
            if (Mytrigger == TriggerType.TrafficSignal)
            {
                foreach (GameObject game in Cars)
                {
                    game.SetActive(true);
                }
                StartCoroutine(TrafficSign());
            }
        }
        if (other.CompareTag("AiTrain"))
        {
            StartCoroutine(Sign());
        }
    }
    IEnumerator Sign()
    {
        SignPanal.SetActive(true);
        yield return new WaitForSeconds(3f);
        SignPanal.SetActive(false);
    }
    IEnumerator TrafficSign()
    {
        SignPanal.SetActive(true);
        yield return new WaitForSeconds(2f);
        SignPanal.SetActive(false);
        YellowSignal.SetActive(true);
        yield return new WaitForSeconds(2f);
        YellowSignal.SetActive(false);
        Redignal.SetActive(true);
        yield return new WaitForSeconds(20f);
        Redignal.SetActive(false);
        Greenignal.SetActive(true);
        yield return new WaitForSeconds(2f);
        Greenignal.SetActive(false);

    }
    IEnumerator Complete()
    {
        GameManager.instance.Canvas.SetActive(false);
        GameManager.instance.Blackpanal.SetActive(true);
        yield return new WaitForSeconds(3f);
        foreach (GameObject game in GameManager.instance.Camera)
        {
            game.SetActive(false);
        }
        foreach (GameObject game in GameManager.instance.EndCamera)
        {
            game.SetActive(true);
        }
        GameManager.instance.Blackpanal.SetActive(false);
        GameManager.instance.ControlBtns[3].SetActive(true);
    }
    public enum TriggerType
    {
        Turorial,
        Complete,
        AiTrain,
        Signs,
        StationStop,
        failed,
        TrafficSignal
    }
}