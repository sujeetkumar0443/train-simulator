using UnityEngine;
using UnityEngine.UI;

// Loading bar that stays inside the frame:
// - the fill is clipped by a mask shaped exactly like the frame's inner area (pointed ends included)
// - the fill grows left -> right with the progress
// - stripes scroll, a glow rides on the fill tip and a light sweep runs across the filled part
// Art is loaded from Assets/Resources/LoadingBar if the fields are left empty.
public class LoadingBar : MonoBehaviour
{
    public Image fill;                 // simple filled image (used when useShapedFill is off)
    public bool useShapedFill = true;  // shaped, animated fill clipped to the frame
    public RectTransform barFrame;     // the bar frame; if empty, fill's parent is used
    public Text label;
    public Text tip;
    public float duration = 3f;
    public string[] tips =
    {
        "Brake early to stop exactly at the station.",
        "Watch the signals: red means stop.",
        "Complete levels to unlock new trains.",
        "Claim your daily reward every day for bonus coins.",
        "Use the horn when passing through crossings."
    };

    [Header("Bar art (auto-loaded from Resources/LoadingBar)")]
    public Sprite innerShape;          // white shape of the frame's inner area, same size as the frame art
    public Sprite gloss;               // shine/shade overlay, same size as the frame art
    public Texture2D stripeTex;        // tileable diagonal stripes

    [Header("Inner area of the frame (0..1 of frame width)")]
    public float innerLeft = 0.0248f;
    public float innerRight = 0.9776f;

    [Header("Animation")]
    public float stripeSpeed = 0.8f;   // stripe tiles per second
    public float stripeScale = 0.9f;   // stripe tile size relative to bar height
    public float sweepInterval = 1.4f; // seconds between light sweeps

    RectTransform bar, progress, stripesRT, glossRT, edge, sweep;
    RawImage stripes;
    Image edgeImg;
    float t;
    bool built;

    void Awake() { Build(); }

    void OnEnable()
    {
        Build();
        t = 0f;
        Apply(0f);
        if (tip != null && tips != null && tips.Length > 0) tip.text = tips[Random.Range(0, tips.Length)];
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        float p = Mathf.Clamp01(t / Mathf.Max(0.1f, duration));
        Apply(Mathf.SmoothStep(0f, 1f, p));
        if (label != null) label.text = "LOADING" + new string('.', (int)(t * 3f) % 4);
    }

    void Apply(float e)
    {
        if (!built || bar == null)
        {
            if (fill != null) fill.fillAmount = e;
            return;
        }

        float w = bar.rect.width, h = bar.rect.height;

        // grow the clip area from the inner left edge to the inner right edge
        progress.anchorMax = new Vector2(Mathf.Lerp(innerLeft, innerRight, e), 1f);

        // stripes + gloss always cover the full frame, so they don't stretch while the fill grows
        stripesRT.sizeDelta = new Vector2(w, 0f);
        glossRT.sizeDelta = new Vector2(w, 0f);

        float tile = Mathf.Max(1f, h * stripeScale);
        stripes.uvRect = new Rect(-t * stripeSpeed, 0f, w / tile, h / tile);

        // glow on the fill tip
        edge.sizeDelta = new Vector2(h * 0.9f, 0f);
        Color c = edgeImg.color;
        c.a = (e > 0.01f && e < 0.999f) ? 0.55f + 0.25f * Mathf.Sin(t * 10f) : 0f;
        edgeImg.color = c;

        // light sweep across the filled part
        float fillW = w * (Mathf.Lerp(innerLeft, innerRight, e));
        float s = (t % sweepInterval) / sweepInterval;
        sweep.sizeDelta = new Vector2(h * 1.6f, 0f);
        sweep.anchoredPosition = new Vector2(Mathf.Lerp(-h * 1.6f, fillW + h * 1.6f, s), 0f);
    }

    void Build()
    {
        if (built || !useShapedFill) return;
        bar = barFrame != null ? barFrame : (fill != null ? fill.rectTransform.parent as RectTransform : null);
        if (bar == null) return;

        if (innerShape == null) innerShape = Resources.Load<Sprite>("LoadingBar/ld_bar_inner");
        if (gloss == null) gloss = Resources.Load<Sprite>("LoadingBar/ld_bar_gloss");
        if (stripeTex == null) stripeTex = Resources.Load<Texture2D>("LoadingBar/ld_bar_stripes");
        if (innerShape == null || stripeTex == null)
        {
            Debug.LogWarning("LoadingBar: art missing in Resources/LoadingBar, using the old fill.");
            return;
        }
        stripeTex.wrapMode = TextureWrapMode.Repeat;

        int idx = 0;
        if (fill != null) { fill.enabled = false; idx = fill.transform.GetSiblingIndex() + 1; }

        // 1) mask with the exact inner shape of the frame
        RectTransform shape = NewRect("FillShape", bar);
        shape.SetSiblingIndex(Mathf.Min(idx, bar.childCount - 1));
        Stretch(shape);
        Image shapeImg = shape.gameObject.AddComponent<Image>();
        shapeImg.sprite = innerShape;
        shapeImg.raycastTarget = false;
        shape.gameObject.AddComponent<Mask>().showMaskGraphic = false;

        // 2) rectangle that grows with progress
        progress = NewRect("Progress", shape);
        progress.anchorMin = Vector2.zero;
        progress.anchorMax = new Vector2(innerLeft, 1f);
        progress.pivot = new Vector2(0f, 0.5f);
        progress.offsetMin = progress.offsetMax = Vector2.zero;
        progress.gameObject.AddComponent<RectMask2D>();

        // 3) scrolling stripes
        stripesRT = NewRect("Stripes", progress);
        LeftFull(stripesRT);
        stripes = stripesRT.gameObject.AddComponent<RawImage>();
        stripes.texture = stripeTex;
        stripes.raycastTarget = false;

        // 4) light sweep
        sweep = NewRect("Sweep", progress);
        sweep.anchorMin = new Vector2(0f, 0f);
        sweep.anchorMax = new Vector2(0f, 1f);
        sweep.pivot = new Vector2(0.5f, 0.5f);
        Image sweepImg = sweep.gameObject.AddComponent<Image>();
        sweepImg.sprite = GradientSprite(true);
        sweepImg.color = new Color(1f, 1f, 1f, 0.35f);
        sweepImg.raycastTarget = false;

        // 5) gloss (top shine, bottom shade)
        glossRT = NewRect("Gloss", progress);
        LeftFull(glossRT);
        if (gloss != null)
        {
            Image g = glossRT.gameObject.AddComponent<Image>();
            g.sprite = gloss;
            g.raycastTarget = false;
        }

        // 6) bright edge at the fill tip
        edge = NewRect("Edge", progress);
        edge.anchorMin = new Vector2(1f, 0f);
        edge.anchorMax = new Vector2(1f, 1f);
        edge.pivot = new Vector2(1f, 0.5f);
        edge.anchoredPosition = Vector2.zero;
        edgeImg = edge.gameObject.AddComponent<Image>();
        edgeImg.sprite = GradientSprite(false);
        edgeImg.color = new Color(1f, 0.97f, 0.8f, 0f);
        edgeImg.raycastTarget = false;

        built = true;
    }

    static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        return rt;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static void LeftFull(RectTransform rt)
    {
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
    }

    // soft horizontal gradient: symmetric band (sweep) or fade-in to the right (edge glow)
    static Sprite GradientSprite(bool symmetric)
    {
        const int W = 64;
        Texture2D tex = new Texture2D(W, 4, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < W; x++)
        {
            float u = x / (W - 1f);
            float a = symmetric ? Mathf.Sin(u * Mathf.PI) : u * u;
            a = a * a * (3f - 2f * a);
            for (int y = 0; y < 4; y++) tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, W, 4), new Vector2(0.5f, 0.5f));
    }
}
