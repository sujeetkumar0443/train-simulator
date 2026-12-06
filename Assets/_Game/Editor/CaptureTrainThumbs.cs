using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Renders one transparent PNG per train (no environment) for the Train Selection thumbnail strip.
public static class CaptureTrainThumbs
{
    public const string OutDir = "Assets/UIAssets/Train/";

    [MenuItem("Train Simulator/Capture Train Thumbnails")]
    public static void Run() { Capture(true); }

    public static bool Capture(bool force)
    {
        var sel = Object.FindFirstObjectByType<VehicleSelection>(FindObjectsInactive.Include);
        if (sel == null || sel.Vehicle == null || sel.Vehicle.Length == 0) { Debug.LogWarning("CaptureTrainThumbs: VehicleSelection not found."); return false; }
        int n = sel.Vehicle.Length;
        if (!force) { bool all = true; for (int i = 0; i < n; i++) if (!File.Exists(OutDir + "thumb_" + i + ".png")) all = false; if (all) return true; }
        Directory.CreateDirectory(OutDir);

        Camera main = Camera.main; if (main == null) main = Object.FindFirstObjectByType<Camera>();
        // hide the environment while capturing
        var hidden = new List<GameObject>();
        foreach (var go in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            if ((go.name == "Scene" || go.name == "Plane") && go.activeSelf) { hidden.Add(go); go.SetActive(false); }
        var states = new bool[n];
        for (int i = 0; i < n; i++) states[i] = sel.Vehicle[i].activeSelf;

        var camGo = new GameObject("__ThumbCam");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0, 0, 0, 0);
        cam.fieldOfView = main != null ? main.fieldOfView : 40f; cam.nearClipPlane = 0.3f; cam.farClipPlane = 5000f;
        cam.allowHDR = false; cam.allowMSAA = false; cam.cullingMask = ~0; cam.useOcclusionCulling = false;
        Vector3 fwd = main != null ? main.transform.forward : Vector3.forward;
        // look at the train from a 3/4 front angle that does not depend on the menu camera
        var rt = new RenderTexture(768, 384, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        try
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) sel.Vehicle[j].SetActive(j == i);
                var all = sel.Vehicle[i].GetComponentsInChildren<Renderer>();
                var rs = new List<Renderer>();
                foreach (var r in all) if ((r is MeshRenderer || r is SkinnedMeshRenderer) && r.enabled && r.gameObject.activeInHierarchy) rs.Add(r);
                if (rs.Count == 0) { Debug.LogWarning("CaptureTrainThumbs: no mesh renderers on " + sel.Vehicle[i].name); continue; }
                Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
                Debug.Log("CaptureTrainThumbs: " + sel.Vehicle[i].name + " bounds center " + b.center + " size " + b.size);
                float fovV = cam.fieldOfView * Mathf.Deg2Rad;
                float fovH = 2f * Mathf.Atan(Mathf.Tan(fovV / 2f) * cam.aspect);
                float radius = b.extents.magnitude;
                float dist = Mathf.Max(radius / Mathf.Sin(Mathf.Min(fovV, fovH) / 2f) * 0.85f, 1f);   // whole train in frame
                cam.farClipPlane = dist * 6f + 100f; cam.nearClipPlane = Mathf.Max(0.05f, dist * 0.02f);
                Vector3 dir = new Vector3(fwd.x, 0f, fwd.z);
                if (dir.sqrMagnitude < 0.0001f) dir = Vector3.forward;
                dir.Normalize(); dir.y = -0.18f; dir.Normalize();
                cam.transform.position = b.center - dir * dist;
                cam.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
                RenderTexture.active = null;
                var outTex = CropAndBrighten(tex);
                File.WriteAllBytes(OutDir + "thumb_" + i + ".png", outTex.EncodeToPNG());
                if (outTex != tex) Object.DestroyImmediate(outTex);
                Object.DestroyImmediate(tex);
            }
        }
        finally
        {
            cam.targetTexture = null; RenderTexture.active = null;
            Object.DestroyImmediate(rt); Object.DestroyImmediate(camGo);
            for (int i = 0; i < n; i++) sel.Vehicle[i].SetActive(states[i]);
            foreach (var go in hidden) go.SetActive(true);
        }
        AssetDatabase.Refresh();
        for (int i = 0; i < n; i++)
        {
            string p = OutDir + "thumb_" + i + ".png";
            var ti = AssetImporter.GetAtPath(p) as TextureImporter;
            if (ti == null) continue;
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }
        return true;
    }

    // cut away the empty transparent area (so the train fills the thumbnail) and lift the dark editor lighting
    static Texture2D CropAndBrighten(Texture2D src)
    {
        int w = src.width, h = src.height, minX = w, minY = h, maxX = -1, maxY = -1;
        Color32[] px = src.GetPixels32();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                if (px[y * w + x].a > 16) { if (x < minX) minX = x; if (x > maxX) maxX = x; if (y < minY) minY = y; if (y > maxY) maxY = y; }
        if (maxX < 0) return src;
        int pad = 8;
        minX = Mathf.Max(0, minX - pad); minY = Mathf.Max(0, minY - pad);
        maxX = Mathf.Min(w - 1, maxX + pad); maxY = Mathf.Min(h - 1, maxY + pad);
        int cw = maxX - minX + 1, ch = maxY - minY + 1;
        var dst = new Texture2D(cw, ch, TextureFormat.RGBA32, false);
        var o = new Color32[cw * ch];
        const float gain = 1.7f;
        for (int y = 0; y < ch; y++)
            for (int x = 0; x < cw; x++)
            {
                Color32 c = px[(y + minY) * w + (x + minX)];
                if (c.a > 0)
                {
                    c.r = (byte)Mathf.Min(255, c.r * gain); c.g = (byte)Mathf.Min(255, c.g * gain); c.b = (byte)Mathf.Min(255, c.b * gain);
                }
                o[y * cw + x] = c;
            }
        dst.SetPixels32(o); dst.Apply();
        return dst;
    }
}
