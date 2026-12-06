using UnityEngine;
using UnityEngine.UI;

// Pages the level cards (4 per page) with the left/right arrows and the "1 / N" pill.
public class LevelPager : MonoBehaviour
{
    public RectTransform[] cards;
    public Vector2[] slots;
    public Text pageText;
    public Image[] dots;
    public GameObject prevButton, nextButton;
    int page;

    int Pages { get { return Mathf.Max(1, Mathf.CeilToInt(cards.Length / (float)Mathf.Max(1, slots.Length))); } }

    void OnEnable() { page = 0; Refresh(); }

    public void Next() { if (page < Pages - 1) { page++; Refresh(); } }
    public void Prev() { if (page > 0) { page--; Refresh(); } }

    void Refresh()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i] == null) continue;
            int s = i - page * slots.Length;
            bool on = s >= 0 && s < slots.Length;
            cards[i].gameObject.SetActive(on);
            if (on) cards[i].anchoredPosition = slots[s];
        }
        if (pageText != null) pageText.text = (page + 1) + " / " + Pages;
        if (dots != null)
            for (int i = 0; i < dots.Length; i++)
                if (dots[i] != null) dots[i].color = i == page ? new Color(0.1f, 0.85f, 1f, 1f) : new Color(0.6f, 0.62f, 0.68f, 1f);
        if (prevButton != null) prevButton.SetActive(page > 0);
        if (nextButton != null) nextButton.SetActive(page < Pages - 1);
    }
}
