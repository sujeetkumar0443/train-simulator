using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Garage stage: presents the selected train on the painted turntable ring of the garage background.
// The background picture is a quad glued to the camera, so the ring position is read from that quad every frame
// (works for any screen aspect). The train pops onto the ring (turn + grow) and then stands still or turns slowly.
public class GarageStage : MonoBehaviour
{
    [Tooltip("Heading of the train, degrees (270 = side-on, nose to the left).")]
    public float railAngle = 300f;
    [Tooltip("Ring centre inside the background picture: 0..1 from left (U) and 0..1 from bottom (V).")]
    public float ringU = 0.665f;
    public float ringV = 0.43f;
    [Tooltip("Fallback (no background quad found): screen position of the ring centre.")]
    public float stopScreenX = 0.667f;
    public float floorScreenY = 0.432f;
    [Tooltip("Train length as a fraction of the background picture width.")]
    public float sizeOnScreen = 0.26f;
    public float duration = 0.9f;
    [Tooltip("Degrees per second the train turns on the ring (0 = still).")]
    public float spinSpeed = 0f;
    public float platformThickness = 0f;
    [Tooltip("Draw a 3D platform. Off: the background picture already has a painted turntable ring.")]
    public bool drawPlatform = false;

    GameObject platform;
    GameObject shadow;
    Vector3 lastStop;
    Coroutine run;
    Transform quad;

    class Measure { public float length; public Vector3 anchorWorld; public Vector3 baseScale; }
    readonly Dictionary<Transform, Measure> cache = new Dictionary<Transform, Measure>();

    void Awake()
    {
        railAngle = 300f; spinSpeed = 0f; platformThickness = 0f; sizeOnScreen = 0.26f; duration = 0.9f;
    }

    public void Show(GameObject train)
    {
        if (train == null) return;
        if (run != null) StopCoroutine(run);
        var cam = Camera.main;
        if (cam == null) return;
        var m = Measured(train.transform);
        PlaceNow(train.transform, cam, m, 0f, 0f);          // no frame at the old scene position
        run = StartCoroutine(Animate(train.transform, cam, m));
    }

    Measure Measured(Transform t)
    {
        Measure m;
        if (cache.TryGetValue(t, out m)) return m;
        m = new Measure();
        var rends = t.GetComponentsInChildren<Renderer>(false);
        Bounds b = new Bounds(t.position, Vector3.zero);
        bool any = false;
        foreach (var r in rends) { if (r is ParticleSystemRenderer) continue; if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); }
        m.length = any ? Mathf.Max(b.size.x, b.size.z) : 20f;
        Vector3 bottomCentre = any ? new Vector3(b.center.x, b.min.y, b.center.z) : t.position;
        // offset from the root pivot to the bottom-centre of the visuals, expressed for the train's own rotation
        m.anchorWorld = Quaternion.Inverse(t.rotation) * (bottomCentre - t.position);
        m.baseScale = t.localScale;
        cache[t] = m;
        return m;
    }

    IEnumerator Animate(Transform t, Camera cam, Measure m)
    {
        float k = 0f, spin = 0f;
        while (t != null && t.gameObject.activeInHierarchy)
        {
            if (k < 1f) k = Mathf.Min(1f, k + Time.unscaledDeltaTime / Mathf.Max(0.1f, duration));
            float e = 1f - Mathf.Pow(1f - k, 3f);
            spin += spinSpeed * Time.unscaledDeltaTime;
            PlaceNow(t, cam, m, e, spin);
            yield return null;
        }
    }

    // finds the background quad (child of the camera) and returns the ring centre / picture width in viewport units
    bool RingOnScreen(Camera cam, out Vector2 centre, out float pictureWidth)
    {
        centre = new Vector2(stopScreenX, floorScreenY); pictureWidth = 1f;
        if (quad == null)
            foreach (var mr in cam.GetComponentsInChildren<MeshRenderer>(true))
                if (mr.transform != cam.transform && mr.enabled) { quad = mr.transform; break; }
        if (quad == null) return false;
        Vector3 l = cam.WorldToViewportPoint(quad.TransformPoint(new Vector3(-0.5f, 0f, 0f)));
        Vector3 r = cam.WorldToViewportPoint(quad.TransformPoint(new Vector3(0.5f, 0f, 0f)));
        Vector3 b = cam.WorldToViewportPoint(quad.TransformPoint(new Vector3(0f, -0.5f, 0f)));
        Vector3 tp = cam.WorldToViewportPoint(quad.TransformPoint(new Vector3(0f, 0.5f, 0f)));
        pictureWidth = Mathf.Abs(r.x - l.x);
        if (pictureWidth < 0.05f) { pictureWidth = 1f; return false; }
        centre = new Vector2(Mathf.Lerp(l.x, r.x, ringU), Mathf.Lerp(b.y, tp.y, ringV));
        return true;
    }

    // e = 0 : just appearing (smaller, turned), e = 1 : final pose
    void PlaceNow(Transform t, Camera cam, Measure m, float e, float spin)
    {
        Vector2 ring; float picW;
        RingOnScreen(cam, out ring, out picW);

        Transform c = cam.transform;
        Vector3 f = c.forward; f.y = 0f; f.Normalize();
        Vector3 r = c.right; r.y = 0f; r.Normalize();

        float halfW = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * cam.aspect;
        float dist = m.length * 0.8f / Mathf.Max(0.05f, sizeOnScreen * picW * 2f * halfW);
        float sx = (ring.x - 0.5f) * 2f * halfW * dist;
        Vector3 stop = c.position + f * dist + r * sx;

        float lo = c.position.y - dist * 2f, hi = c.position.y + dist * 2f;
        for (int i = 0; i < 18; i++)
        {
            float mid = 0.5f * (lo + hi);
            Vector3 vp = cam.WorldToViewportPoint(new Vector3(stop.x, mid, stop.z));
            if (vp.y > ring.y) hi = mid; else lo = mid;
        }
        stop.y = 0.5f * (lo + hi);
        lastStop = stop;
        stop.y += platformThickness;

        float yaw = c.eulerAngles.y - railAngle + 180f + (1f - e) * 70f;
        Quaternion rot = Quaternion.Euler(0f, yaw + spin, 0f);
        float s = Mathf.Lerp(0.8f, 1f, e);

        t.rotation = rot;
        t.localScale = m.baseScale * s;
        // anchorWorld is given for the train's scene rotation; rebuild it for the current rotation and scale
        Vector3 off = rot * Vector3.Scale(m.anchorWorld, Vector3.one) * s;
        t.position = stop - off;

        if (e >= 1f || shadow == null)
        {
            if (drawPlatform) EnsurePlatform(lastStop, m.length * 0.52f);
            EnsureShadow(lastStop, m.length);
        }
    }

    // round showroom platform: dark disc with a bright rim
    void EnsurePlatform(Vector3 floorPoint, float radius)
    {
        if (platform == null)
        {
            platform = new GameObject("GaragePlatform");
            platform.transform.SetParent(transform, false);
            var rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder); rim.name = "Rim"; rim.transform.SetParent(platform.transform, false);
            var top = GameObject.CreatePrimitive(PrimitiveType.Cylinder); top.name = "Top"; top.transform.SetParent(platform.transform, false);
            foreach (var g in new[] { rim, top }) { var col = g.GetComponent<Collider>(); if (col != null) Destroy(col); }
            Tint(rim, new Color(0.15f, 0.75f, 1f, 1f));
            Tint(top, new Color(0.30f, 0.33f, 0.40f, 1f));
        }
        platform.SetActive(true);
        platform.transform.position = floorPoint;
        platform.transform.rotation = Quaternion.identity;
        platform.transform.localScale = Vector3.one;
        // cylinder primitive: height 2 at scale 1, so scale.y = thickness/2
        var rimT = platform.transform.Find("Rim"); var topT = platform.transform.Find("Top");
        float th = Mathf.Max(0.1f, platformThickness);
        rimT.localPosition = new Vector3(0f, th * 0.5f - 0.05f, 0f);
        rimT.localScale = new Vector3(radius * 2f * 1.05f, (th - 0.1f) * 0.5f, radius * 2f * 1.05f);
        topT.localPosition = new Vector3(0f, th * 0.5f, 0f);
        topT.localScale = new Vector3(radius * 2f, th * 0.5f, radius * 2f);
    }

    static void Tint(GameObject g, Color c)
    {
        var r = g.GetComponent<Renderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.material.color = c;
        if (r.material.HasProperty("_BaseColor")) r.material.SetColor("_BaseColor", c);
        if (r.material.HasProperty("_EmissionColor") && c.b > 0.9f) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", c * 1.6f); }
    }

    // soft dark blob on the floor under the train so it does not look like it floats
    void EnsureShadow(Vector3 floorPoint, float length)
    {
        if (shadow == null)
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d); a = a * a * 0.75f;
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
                }
            tex.Apply();
            var sp = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
            shadow = new GameObject("TrainShadow");
            shadow.transform.SetParent(transform, false);
            shadow.AddComponent<SpriteRenderer>().sprite = sp;
        }
        shadow.SetActive(true);
        shadow.transform.position = floorPoint + Vector3.up * 0.05f;
        shadow.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        shadow.transform.localScale = Vector3.one * (length * 1.15f);
    }
}
