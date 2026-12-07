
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
    GarageStage stage;
    void Start()
    {

        Time.timeScale = 1.0f;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        SaveService.UnlockTrain(0);
        totalCoins.text = SaveService.Coins.ToString();
        _index = Mathf.Clamp(SaveService.SelectedTrain, 0, Vehicle.Length - 1);
        stage = GetComponent<GarageStage>();
        if (stage == null) stage = gameObject.AddComponent<GarageStage>();
        StripPathTweens();
        SetVehicle();
    }

    // called by the Garage UI each time it opens (TrainStatsPanel.OnEnable)
    public void ReplayDriveIn()
    {
        if (stage != null && Vehicle != null && _index >= 0 && _index < Vehicle.Length && Vehicle[_index] != null)
            stage.Show(Vehicle[_index]);
    }

    // the old per-train DOTween move is replaced by GarageStage
    void StripPathTweens()
    {
        foreach (var v in Vehicle)
        {
            if (v == null) continue;
            foreach (var mb in v.GetComponents<MonoBehaviour>())
                if (mb != null && (mb.GetType().Name == "DOTweenAnimation" || mb.GetType().Name == "DOTweenPath")) Destroy(mb);
        }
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
        if (!SaveService.IsTrainOwned(_index))
        {
            if (SaveService.Coins >= PriceOf(_index))
            {
                SaveService.Coins = SaveService.Coins - PriceOf(_index);
                SaveService.UnlockTrain(_index);
                SaveService.SelectedTrain = _index;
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
        if (!SaveService.IsTrainOwned(_index))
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
        totalCoins.text = SaveService.Coins.ToString();
        DisableAllVehicles();
        if (Vehicle.Length > 0 && Vehicle[_index] != null)
        {
            Vehicle[_index].SetActive(true);
            if (stage != null) stage.Show(Vehicle[_index]);
        }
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
        if (SaveService.IsTrainOwned(_index)) SaveService.SelectedTrain = _index;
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

    if (!SaveService.IsTrainOwned(_index))
    {
        SaveService.UnlockTrain(_index); 
        SaveService.SelectedTrain = _index; 
        SetVehicle(); 
        Debug.Log("Vehicle " + _index + " unlocked for free!");
    }
    else
    {
        Debug.Log("Vehicle " + _index + " is already unlocked.");
    }
}




}
