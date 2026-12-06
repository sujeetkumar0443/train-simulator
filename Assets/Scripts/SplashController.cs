using UnityEngine;
using UnityEngine.UI;

// Drives the loading / splash screen: progress bar, train, percentage, rotating tips.
// Restarts every time the Loading panel is enabled.
public class SplashController : MonoBehaviour
{
    [Header("Bar")]
    public RectTransform barArea;   // inner area of the bar
    public RectTransform fill;      // anchored to the left, anchorMax.x = progress
    public RectTransform train;     // pivot = right edge, rides the head of the bar

    [Header("Texts")]
    public Text percentText;
    public Text loadingText;
    public Text tipText;
    public Text versionText;

    [Header("Extras")]
    public RectTransform logo;

    [Header("Timing")]
    public float duration = 3f;
    public float tipInterval = 1.6f;

    [Header("Tips")]
    public string[] tips =
    {
        "Brake early. Heavy trains need a long distance to stop.",
        "Slow down when you see the station sign.",
        "Red signal means stop. Wait for green.",
        "Use the horn to warn people on the crossing.",
        "Finish levels to earn coins and unlock new trains.",
        "Switch cameras to see the track from the cabin."
    };

    float t;
    float tipTimer;
    int tipIndex;
    Vector3 logoBaseScale = Vector3.one;

    void Awake()
    {
        if (logo != null) logoBaseScale = logo.localScale;
        if (versionText != null) versionText.text = "v" + Application.version;
    }

    void OnEnable()
    {
        t = 0f;
        tipTimer = 0f;
        tipIndex = tips != null && tips.Length > 0 ? Random.Range(0, tips.Length) : 0;
        ShowTip();
        Apply(0f);
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        t += dt;

        float p = Mathf.Clamp01(t / Mathf.Max(0.1f, duration));
        p = Mathf.SmoothStep(0f, 1f, p);
        Apply(p);

        if (loadingText != null)
            loadingText.text = "LOADING" + new string('.', ((int)(t * 3f)) % 4);

        if (tips != null && tips.Length > 1)
        {
            tipTimer += dt;
            if (tipTimer >= tipInterval)
            {
                tipTimer = 0f;
                tipIndex = (tipIndex + 1) % tips.Length;
                ShowTip();
            }
        }

        if (logo != null)
            logo.localScale = logoBaseScale * (1f + 0.02f * Mathf.Sin(Time.unscaledTime * 2.2f));
    }

    void Apply(float p)
    {
        if (fill != null)
        {
            Vector2 max = fill.anchorMax;
            max.x = p;
            fill.anchorMax = max;
        }

        if (train != null && barArea != null)
        {
            Vector2 pos = train.anchoredPosition;
            pos.x = barArea.rect.width * p;
            train.anchoredPosition = pos;
        }

        if (percentText != null)
            percentText.text = Mathf.RoundToInt(p * 100f) + "%";
    }

    void ShowTip()
    {
        if (tipText != null && tips != null && tips.Length > 0)
            tipText.text = tips[tipIndex];
    }
}
