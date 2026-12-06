using System.Collections;
using UnityEngine;
using WSMGameStudio.RailroadSystem;

// Doors, passengers and signal-turn logic, split out of GameManager.
// GameManager keeps forwarding methods with the same names, so existing scene UnityEvents still work.
public class LevelPassengers : MonoBehaviour
{
    public AudioSource doorsound;
    public GameObject[] Trains;
    public GameObject finishButton;      // was GameManager.ControlBtns[4]
    public GameObject[] Lvl1Passengers;
    public GameObject[] Lvl2Passengers;
    public GameObject[] Lvl3Passengers;
    public GameObject[] Lvl4Passengers;
    public GameObject[] Right;
    public GameObject[] Left;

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
        finishButton.SetActive(true);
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
        GameManager.instance.LevelComplete();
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
            GameManager.instance.Isright = true;
        }
        StartCoroutine(Turn(Left));
    }
}
