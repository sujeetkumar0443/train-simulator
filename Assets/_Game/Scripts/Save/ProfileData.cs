using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProfileData : MonoBehaviour
{
    [Header("References")]
    public MainMenu menu;

    [Header("UI Elements")]
    public Text nameInputField;       // Drag your Age input field here      
    public Text nameInputField2;       // Drag your name input field here      
    public Text displayAgeText;            // Drag your text object to display saved Age                
    public Text displayNameText;            // Drag your text object to display saved name                
    public GameObject Save_Button;
    public Button[] profileButtons;
    public Button[] countryButtons;

    [Header("Profile Images and Names")]
    public GameObject[] Profile_Pic;        // Profile pictures   
    public GameObject[] Profile_Pic2;        // Profile pictures   
    public GameObject[] country_show5;        // Profile pictures
    public GameObject[] country_show;        // Profile pictures
   

    private void Start()
    {
        // Load saved player name & age
        string savedName = SaveService.PlayerName;
        string savedAge = SaveService.PlayerAge;

        // Fill input fields if assigned
        if (nameInputField != null) nameInputField.text = savedAge;      // Age input
        if (nameInputField2 != null) nameInputField2.text = savedName;  // Name input

        // Fill display texts if assigned
        if (displayAgeText != null) displayAgeText.text = savedAge;
        if (displayNameText != null) displayNameText.text = savedName;
       

        // Load selected profile index and apply
        int savedProfile = SaveService.Avatar;
        ApplyProfile(savedProfile);
        int Country = SaveService.Country;
        ApplyCountry(Country);

        // Button listeners (unchanged)
        for (int i = 0; i < profileButtons.Length; i++)
        {
            int index = i;
            profileButtons[i].onClick.AddListener(() => Select_Profile(index));
        }
        for (int i = 0; i < countryButtons.Length; i++)
        {
            int index = i;
            countryButtons[i].onClick.AddListener(() => Select_Country(index));
        }
    }

   
    public void SaveName()
    {
        // Return if either input field is missing
        if (nameInputField == null || nameInputField2 == null) return;

        string age = nameInputField.text;         // Age input
        string playerName = nameInputField2.text; // Name input

        SaveService.PlayerAge = age;
        SaveService.PlayerName = playerName;
        SaveService.Save();

        // Update display texts safely
        if (displayAgeText != null) displayAgeText.text = age;
        if (displayNameText != null) displayNameText.text = playerName;
      
    

        Debug.Log("Saved Player Age: " + age);
        Debug.Log("Saved Player Name: " + playerName);
    }


    public void Select_Profile(int index)
    {
        ApplyProfile(index);

        // Save selected index
        SaveService.Avatar = index;
        SaveService.Save();

        // Activate selector for the selected button, deactivate all others
        for (int i = 0; i < profileButtons.Length; i++)
        {
            Transform selector = profileButtons[i].transform.GetChild(0);
            if (selector != null)
               selector.gameObject.SetActive(i == index);
        }

        Save_Button.SetActive(true);
    }
    public void Select_Country(int index)
    {
        ApplyCountry(index);

        // Save selected index
        SaveService.Country = index;
        SaveService.Save();

        // Activate selector for the selected button, deactivate all others
        for (int i = 0; i < countryButtons.Length; i++)
        {
            Transform selector = countryButtons[i].transform.GetChild(0);
            if (selector != null)
               selector.gameObject.SetActive(i == index);
        }

        Save_Button.SetActive(true);
    }

    //public void Select_Country(int index)
    //{
    //    ApplyCountry(index);
    //    for (int i = 0; i < countryButtons.Length; i++)
    //    {
    //        Transform selector = countryButtons[i].transform.GetChild(0);
    //        if (selector != null)
    //            selector.gameObject.SetActive(i == index);
    //    }
    //}
    private void ApplyProfile(int index)
    {
        GameObject[][] arrays = {
        Profile_Pic,
        Profile_Pic2
    };
        foreach (var arr in arrays)
        {
            for (int i = 0; i < arr.Length; i++)
                arr[i].SetActive(i == index);
        }
    }
    private void ApplyCountry(int index)
    {
        GameObject[][] arrays = {
        country_show,
        country_show5
    };
        foreach (var arr in arrays)
        {
            for (int i = 0; i < arr.Length; i++)
                arr[i].SetActive(i == index);
        }
    }
    //private void ApplyCountry(int index)
    //{
    //    GameObject[][] arrays = {
    //   country_show5,
    //   country_show
    //};

    //    foreach (var arr in arrays)
    //    {
    //        for (int i = 0; i < arr.Length; i++)
    //            arr[i].SetActive(i == index);
    //    }
    //}
}
