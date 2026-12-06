using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: Train Simulator > Build New 3D Backdrop (MainMenu scene)
// Hides the old Christmas scenery and puts a painted backdrop behind the 3D trains.
// Needs Assets/UIAssets/Menu/train_backdrop.jpg (or .png). To undo: close the scene WITHOUT saving.
public static class BuildBackdrop
{
    const string Dir = "Assets/UIAssets/Menu/";

    [MenuItem("Train Simulator/Build New 3D Backdrop (MainMenu scene)")]
    public static void Build()
    {
        string file = System.IO.File.Exists(Dir + "train_backdrop.jpg") ? "train_backdrop.jpg" :
                      System.IO.File.Exists(Dir + "train_backdrop.png") ? "train_backdrop.png" : null;
        if (file == null)
        {
            EditorUtility.DisplayDialog("Backdrop", "Put your backdrop picture at\nAssets/UIAssets/Menu/train_backdrop.jpg (or .png) and run this again.", "OK");
            return;
        }
        string path = Dir + file;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Default; ti.mipmapEnabled = false; ti.maxTextureSize = 2048;
            ti.wrapMode = TextureWrapMode.Clamp; ti.textureCompression = TextureImporterCompression.Compressed;
            ti.SaveAndReimport();
        }
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        Camera cam = Camera.main;
        if (tex == null || cam == null) { EditorUtility.DisplayDialog("Backdrop", "Texture or Main Camera not found. Open the MainMenu scene.", "OK"); return; }

        foreach (var go in cam.gameObject.scene.GetRootGameObjects())
            if (go.name == "Scene" || go.name == "Plane") { Undo.RecordObject(go, "hide"); go.SetActive(false); }

        Undo.RecordObject(cam, "cam");
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.03f, 0.05f, 0.1f, 1f);

        Transform old = cam.transform.Find("Backdrop");
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);

        string matPath = Dir + "backdrop.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null) { mat = new Material(Shader.Find("Unlit/Texture")); AssetDatabase.CreateAsset(mat, matPath); }
        mat.mainTexture = tex;
        EditorUtility.SetDirty(mat);

        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "Backdrop";
        Undo.RegisterCreatedObjectUndo(quad, "Backdrop");
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        quad.transform.SetParent(cam.transform, false);
        float far = Mathf.Min(cam.farClipPlane * 0.9f, 400f);
        float h, w;
        if (cam.orthographic) { h = cam.orthographicSize * 2f; w = h * cam.aspect; }
        else { h = 2f * far * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad); w = h * Mathf.Max(cam.aspect, 2.5f); }
        quad.transform.localPosition = new Vector3(0, 0, far);
        quad.transform.localRotation = Quaternion.identity;
        quad.transform.localScale = new Vector3(w * 1.02f, h * 1.02f, 1f);
        var mr = quad.GetComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;

        EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
        AssetDatabase.SaveAssets();
        FinishAll.Info("Backdrop", "Backdrop added and the old scenery is hidden.\nOpen Train Selection (turn PLayerSelection on) to check it, then Ctrl+S.\n(To undo: close the scene without saving.)", "OK");
    }
}
