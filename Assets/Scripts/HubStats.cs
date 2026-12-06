using UnityEngine;
using UnityEngine.UI;

// Shows the player's name and real career progress on the main-menu profile bar.
// Level = completed levels + 1, XP bar = completed / total levels.
public class HubStats : MonoBehaviour
{
    public Text nameText;
    public Text levelText;
    public Image xpFill;
    public int totalLevels = 5;
    public string defaultName = "PLAYER";

    void OnEnable()
    {
        int done = 0;
        for (int i = 0; i < totalLevels; i++)
            if (PlayerPrefs.GetInt("levels" + i, 0) == 2) done++;

        if (levelText != null) levelText.text = Mathf.Min(done + 1, totalLevels + 1).ToString();
        if (xpFill != null) xpFill.fillAmount = totalLevels > 0 ? (float)done / totalLevels : 0f;

        if (nameText != null && string.IsNullOrEmpty(nameText.text))
        {
            string saved = PlayerPrefs.GetString("PlayerName", "");
            nameText.text = string.IsNullOrEmpty(saved) ? defaultName : saved;
        }
    }
}
