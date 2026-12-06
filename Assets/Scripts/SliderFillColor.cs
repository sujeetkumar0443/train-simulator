using UnityEngine;
using UnityEngine.UI;

// Tints a slider's fill by its value: green (low) -> yellow -> red (high), or a fixed colour for the brake.
public class SliderFillColor : MonoBehaviour
{
    public Slider slider;
    public Image fill;
    public bool useGradient = true;
    public Color fixedColor = new Color(1f, 0.25f, 0.2f, 1f);

    void Update()
    {
        if (slider == null || fill == null) return;
        if (!useGradient) { fill.color = fixedColor; return; }
        float range = Mathf.Max(0.0001f, slider.maxValue - slider.minValue);
        float v = Mathf.Clamp01((slider.value - slider.minValue) / range);
        Color green = new Color(0.25f, 0.9f, 0.35f), yellow = new Color(1f, 0.85f, 0.2f), red = new Color(1f, 0.25f, 0.2f);
        fill.color = v < 0.5f ? Color.Lerp(green, yellow, v / 0.5f) : Color.Lerp(yellow, red, (v - 0.5f) / 0.5f);
    }
}
