using System.Collections;
using UnityEngine;
using WSMGameStudio.RailroadSystem;

public class AiTrainCollision : MonoBehaviour
{
    public GameObject PlayerTrain;
    public GameObject PlayerTrainInstance;
    public GameObject AiTrain;
    public GameObject AiTrainInstance;
    public GameObject Timeline;
    public bool Istrain;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("AiTrain"))
        {
            other.gameObject.GetComponent<SplineBasedLocomotive>().enabled = false;
            StartCoroutine(Collision());

        }
        if (other.CompareTag("Train"))
        {
            if (Istrain == true)
            {
            gameObject.GetComponent<WaypointMover>().enabled = false; 
            }
            AiTrain.SetActive(false);
            StartCoroutine(Collisionss());
        }

    }
    IEnumerator Collision()
    {
        foreach (GameObject game in DemoUI_v3.instance.train)
        {
            game.GetComponent<SplineBasedLocomotive>().StopTrain();
        }
        foreach (GameObject game in GameManager.instance.Camera)
        {
            game.SetActive(false);
        }
        gameObject.GetComponent<SplineBasedLocomotive>().enabled = false;
        Timeline.SetActive(true);
        PlayerTrain.SetActive(false);
        AiTrain.SetActive(false);
        PlayerTrainInstance.SetActive(true);
        PlayerTrainInstance.transform.GetChild(VehicleSelection._index).gameObject.SetActive(true);
        AiTrainInstance.SetActive(true);
        yield return new WaitForSeconds(3f);
        GameManager.instance.LevelFailed();
        AudioListener.volume = 0;
    }
    IEnumerator Collisionss()
    {
        Timeline.SetActive(true);
        foreach (GameObject game in DemoUI_v3.instance.train)
        {
            game.GetComponent<SplineBasedLocomotive>().StopTrain();
        }
        foreach (GameObject game in GameManager.instance.Camera)
        {
            game.SetActive(false);
        }
        
        if(gameObject.GetComponent<SplineBasedLocomotive>() !=null)
        {

            gameObject.GetComponent<SplineBasedLocomotive>().enabled = false;
        }
      
        PlayerTrain.SetActive(false);
        
        AiTrain.SetActive(false);
        PlayerTrainInstance.SetActive(true);
        PlayerTrainInstance.transform.GetChild(VehicleSelection._index).gameObject.SetActive(true);
        AiTrainInstance.SetActive(true);
        yield return new WaitForSeconds(2f);
        GameManager.instance.LevelFailed();
        AudioListener.volume = 0;

    }
}
