using UnityEngine;
using UnityEngine.EventSystems;

// Button feel: quick squash on press, springy overshoot on release. Works with any scale (ignores timeScale, so it works in Pause too).
public class PressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public float pressedScale = 0.90f;
    public float stiffness = 380f;
    public float damping = 15f;

    Vector3 baseScale = Vector3.one;
    bool captured;
    float target = 1f, value = 1f, velocity;
    UiPulse pulse;
    public float Factor { get { return value; } }

    void Capture() { if (!captured) { baseScale = transform.localScale; captured = true; } }

    void OnEnable() { value = 1f; velocity = 0f; target = 1f; pulse = GetComponent<UiPulse>(); }
    void OnDisable() { if (captured && pulse == null) transform.localScale = baseScale; value = 1f; velocity = 0f; target = 1f; }

    public void OnPointerDown(PointerEventData e) { Capture(); target = pressedScale; velocity = 0f; }
    public void OnPointerUp(PointerEventData e) { Capture(); Release(); }
    public void OnPointerExit(PointerEventData e) { Capture(); Release(); }

    void Release() { target = 1f; velocity += 3.2f; }   // small kick -> overshoot past 1.0 then settle

    void Update()
    {
        if (!captured) return;
        if (Mathf.Abs(value - target) < 0.0005f && Mathf.Abs(velocity) < 0.001f) { if (value != target) { value = target; if (pulse == null) transform.localScale = baseScale * value; } return; }
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.033f);
        float accel = (target - value) * stiffness - velocity * damping;
        velocity += accel * dt;
        value += velocity * dt;
        if (pulse == null) transform.localScale = baseScale * value;
    }
}
