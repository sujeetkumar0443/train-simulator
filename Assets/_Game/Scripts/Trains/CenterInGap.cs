using UnityEngine;

// Keeps this UI element centred in the free space to the right of 'leftRef' (e.g. the train thumbnail strip),
// whatever the screen width. Needed because the canvas matches height, so wide phones get extra width.
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class CenterInGap : MonoBehaviour
{
    public RectTransform leftRef;
    public float rightMargin = 40f;
    public float leftPadding = 0f;

    void OnEnable() { Apply(); }
    void LateUpdate() { Apply(); }

    void Apply()
    {
        var rt = (RectTransform)transform;
        var p = rt.parent as RectTransform;
        if (p == null || leftRef == null) return;
        float leftEdge = p.InverseTransformPoint(leftRef.TransformPoint(new Vector3(leftRef.rect.xMax, 0f, 0f))).x + leftPadding;
        float rightEdge = p.rect.xMax - rightMargin;
        float centre = 0.5f * (leftEdge + rightEdge);
        rt.anchorMin = new Vector2(0.5f, rt.anchorMin.y);
        rt.anchorMax = new Vector2(0.5f, rt.anchorMax.y);
        float x = (centre - p.rect.center.x) + (rt.pivot.x - 0.5f) * rt.rect.width;
        if (Mathf.Abs(rt.anchoredPosition.x - x) > 0.01f) rt.anchoredPosition = new Vector2(x, rt.anchoredPosition.y);
    }
}
