using UnityEngine;

// Gentle "breathing" scale for a call-to-action button (e.g. PLAY / NEXT).
// Works on top of other scale animations (DOTween pop-in, PressFeedback): it only
// multiplies the current scale by a small factor instead of overwriting it.
public class UiPulse : MonoBehaviour
{
    public float amount = 0.035f;
    public float speed = 2.4f;
    PressFeedback press;
    float applied = 1f;   // factor applied last frame

    void OnEnable() { press = GetComponent<PressFeedback>(); applied = 1f; }

    void OnDisable()
    {
        if (applied != 0f) transform.localScale /= applied;   // restore the un-pulsed scale
        applied = 1f;
    }

    void LateUpdate()
    {
        float s = 1f + amount * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * speed));
        if (press != null) s *= press.Factor;
        transform.localScale = transform.localScale / applied * s;
        applied = s;
    }
}
