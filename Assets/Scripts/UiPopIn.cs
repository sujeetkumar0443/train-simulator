using UnityEngine;

// Pop-in for a panel or popup box every time it is shown: scale up with a slight overshoot + fade.
[RequireComponent(typeof(RectTransform))]
public class UiPopIn : MonoBehaviour
{
    public float startScale = 0.82f;
    public float duration = 0.32f;
    public bool fade = true;

    CanvasGroup group;
    Vector3 baseScale = Vector3.one;
    bool captured;
    float t;

    void OnEnable()
    {
        if (!captured) { baseScale = transform.localScale; captured = true; }
        if (group == null) { group = GetComponent<CanvasGroup>(); if (group == null) group = gameObject.AddComponent<CanvasGroup>(); }
        t = 0f;
        Apply(0f);
    }

    void OnDisable() { if (captured) transform.localScale = baseScale; if (group != null) group.alpha = 1f; }

    void Update()
    {
        if (t >= duration) return;
        t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        Apply(Mathf.Clamp01(t / duration));
    }

    void Apply(float p)
    {
        // ease-out-back
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float e = 1f + c3 * Mathf.Pow(p - 1f, 3f) + c1 * Mathf.Pow(p - 1f, 2f);
        transform.localScale = baseScale * Mathf.LerpUnclamped(startScale, 1f, e);
        if (group != null) group.alpha = fade ? Mathf.Clamp01(p * 2.2f) : 1f;
    }
}
