using System.Collections.Generic;
using UnityEngine;

// Staggered slide-in of all child items (e.g. the main-menu button stack) each time this object is shown.
public class UiSlideIn : MonoBehaviour
{
    public Vector2 offset = new Vector2(420f, 0f);
    public float duration = 0.45f;
    public float stagger = 0.08f;

    class Item { public RectTransform rt; public CanvasGroup cg; public Vector2 basePos; }
    readonly List<Item> items = new List<Item>();
    bool built;
    float t;

    void Build()
    {
        items.Clear();
        foreach (Transform c in transform)
        {
            var rt = c as RectTransform;
            if (rt == null) continue;
            var cg = rt.GetComponent<CanvasGroup>();
            if (cg == null) cg = rt.gameObject.AddComponent<CanvasGroup>();
            items.Add(new Item { rt = rt, cg = cg, basePos = rt.anchoredPosition });
        }
        built = true;
    }

    void OnEnable()
    {
        if (!built) Build();
        t = 0f;
        Apply();
    }

    void OnDisable()
    {
        foreach (var it in items) { if (it.rt != null) it.rt.anchoredPosition = it.basePos; if (it.cg != null) it.cg.alpha = 1f; }
    }

    void Update()
    {
        float total = duration + stagger * items.Count;
        if (t >= total) return;
        t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        Apply();
    }

    void Apply()
    {
        for (int i = 0; i < items.Count; i++)
        {
            var it = items[i];
            float p = Mathf.Clamp01((t - i * stagger) / duration);
            float e = 1f - Mathf.Pow(1f - p, 3f);                 // ease-out cubic
            it.rt.anchoredPosition = it.basePos + offset * (1f - e);
            it.cg.alpha = Mathf.Clamp01(p * 2f);
        }
    }
}
