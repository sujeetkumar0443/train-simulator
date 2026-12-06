
using UnityEngine;

using UnityEngine.UI;
public class VehicleSelection : MonoBehaviour
{
    public MainMenu Main;
    public GameObject[] Panel, Vehicle;
    public int[] VehiclePrice;
    public GameObject lockImage, buyButton, selectButton, BtnRight, BtnLeft, GarageVehicles;
    public Text totalCoins, price;
    public static int _index;
    public GameObject[] sidebar;
    public GameObject notEnoughMsg;   // optional "not enough coins" toast
    int index = 0;
    void Start()
    {

        Time.timeScale = 1.0f;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        PlayerPrefs.SetInt("Vehicle0", 1);
        totalCoins.text = PlayerPrefs.GetInt("TotalCash").ToString();
        _index = Mathf.Clamp(PlayerPrefs.GetInt("Player", 0), 0, Vehicle.Length - 1);

        if (PlayerPrefs.GetInt("UnlockAllCars") == 1)
        {
            for (int i = 0; i < Vehicle.Length; i++)
            {
                PlayerPrefs.SetInt("Vehicle" + i, 1);
            }
        }
        SetVehicle();
    }
    public void Left()
    {
        if (_index > 0)
        {

            _index--;
            //index--;
            BtnRight.SetActive(true);
        }
        if (_index <= 0)
        {

            BtnLeft.SetActive(false);
            BtnRight.SetActive(true);

        }
        SetVehicle();
    }
    public void GoTo(int i)
    {
        if (i < 0 || i >= Vehicle.Length) return;
        _index = i;
        SetVehicle();
    }
    public void Right()
    {
        if (_index < Vehicle.Length - 1)
        {
            // Engine_sound.Play();
            _index++;
            //index++;
            BtnLeft.SetActive(true);
        }
        if (_index >= Vehicle.Length - 1)
        {

            BtnRight.SetActive(false);
            BtnLeft.SetActive(true);
        }
        SetVehicle();
    }
    public void Buy()
    {
        if (PlayerPrefs.GetInt("Vehicle" + _index) != 1)
        {
            if (PlayerPrefs.GetInt("TotalCash") >= PriceOf(_index))
            {
                PlayerPrefs.SetInt("TotalCash", PlayerPrefs.GetInt("TotalCash") - PriceOf(_index));
                PlayerPrefs.SetInt("Vehicle" + _index, 1);
                PlayerPrefs.SetInt("Player", _index);
            }
            else
            {
                ShowNotEnough();
            }
        }
        SetVehicle();
    }

    // price of a garage slot; 0 if the price list is shorter than the vehicle list
    int PriceOf(int i)
    {
        return (VehiclePrice != null && i >= 0 && i < VehiclePrice.Length) ? VehiclePrice[i] : 0;
    }

    void ShowNotEnough()
    {
        if (notEnoughMsg == null) return;
        notEnoughMsg.SetActive(true);
        CancelInvoke("HideNotEnough");
        Invoke("HideNotEnough", 1.6f);
    }
    void HideNotEnough() { if (notEnoughMsg != null) notEnoughMsg.SetActive(false); }

    void SetVehicle()
    {
        if (PlayerPrefs.GetInt("Vehicle" + _index) != 1)
        {
            price.text = PriceOf(_index).ToString();
            lockImage.SetActive(true);

            buyButton.SetActive(true);
            selectButton.SetActive(false);
        }
        else
        {
            price.text = "Owned";
            lockImage.SetActive(false);

            buyButton.SetActive(false);
            selectButton.SetActive(true);
        }
        totalCoins.text = PlayerPrefs.GetInt("TotalCash").ToString();
        DisableAllVehicles();
        if (Vehicle.Length > 0 && Vehicle[_index] != null) Vehicle[_index].SetActive(true);
        if (BtnLeft != null) BtnLeft.SetActive(_index > 0);
        if (BtnRight != null) BtnRight.SetActive(_index < Vehicle.Length - 1);
        SetSidebar();
    }
    void SetSidebar()
    {
        // Deactivate all sidebars first
        for (int i = 0; i < sidebar.Length; i++)
        {
            sidebar[i].SetActive(false);
        }

        // Activate the current one if within bounds
        if (_index < sidebar.Length)
        {
            sidebar[_index].SetActive(true);
        }
    }
    void DisableAllVehicles()
    {
        for (int i = 0; i < Vehicle.Length; i++)
        {
            if (Vehicle[i] != null) Vehicle[i].SetActive(false);
        }
    }
    public void Select()
    {
        if (PlayerPrefs.GetInt("Vehicle" + _index) == 1) PlayerPrefs.SetInt("Player", _index);
        //Main.Panels[7].SetActive(false);
        //Main.Panels[3].SetActive(true);
    }
    public void Rewarded()
    {
        // Pass the method reference without parentheses
      AdsManager.instance.ShowRewardedVideo(CompletedMethod);
    }

   

    private void CompletedMethod(bool completed)
    {
        if (completed)
        {
            UnlockVehicleFree();
        }
        else
        {
            print("Missed!");
        }
    }


public void UnlockVehicleFree()
{

    if (PlayerPrefs.GetInt("Vehicle" + _index) != 1)
    {
        PlayerPrefs.SetInt("Vehicle" + _index, 1); 
        PlayerPrefs.SetInt("Player", _index); 
        SetVehicle(); 
        Debug.Log("Vehicle " + _index + " unlocked for free!");
    }
    else
    {
        Debug.Log("Vehicle " + _index + " is already unlocked.");
    }
}




}
