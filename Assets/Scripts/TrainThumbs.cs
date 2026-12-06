using UnityEngine;
using UnityEngine.UI;

// Bottom thumbnail strip of Train Selection: click a thumbnail to jump to that train.
public class TrainThumbs : MonoBehaviour
{
    public VehicleSelection sel;
    public Button[] buttons;
    public Image[] pics;
    public GameObject[] selectedFrames;
    public GameObject[] lockedTags;

    void Awake()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int k = i;
            if (buttons[i] != null) buttons[i].onClick.AddListener(() => { if (sel != null) sel.GoTo(k); });
        }
    }

    void Update()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            bool owned = i == 0 || PlayerPrefs.GetInt("Vehicle" + i, 0) == 1;
            if (selectedFrames != null && i < selectedFrames.Length && selectedFrames[i] != null) selectedFrames[i].SetActive(i == VehicleSelection._index);
            if (pics != null && i < pics.Length && pics[i] != null) pics[i].color = owned ? Color.white : new Color(0.72f, 0.72f, 0.78f, 1f);
            if (lockedTags != null && i < lockedTags.Length && lockedTags[i] != null) lockedTags[i].SetActive(!owned);
        }
    }
}
