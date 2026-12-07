using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Tools > Garage > Apply New Background
// 1. Put your image at  Assets/_Game/UI/Garage/garage_bg.png   (16:9, 1920x1080 or bigger)
// 2. Run this menu (Play mode off). It puts the image on the Garage background quad (child of Main Camera),
//    and sets the train drive-in for a straight, head-on track (train comes straight toward the camera).
public static class ApplyGarageBackground
{
    const string Path = "Assets/_Game/UI/Garage/garage_bg.png";

    [MenuItem("Tools/Garage/Apply New Background")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) { EditorUtility.DisplayDialog("Garage", "Stop Play mode first.", "OK"); return; }
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        if (tex == null) { EditorUtility.DisplayDialog("Garage", "Put the image at:\n" + Path + "\nthen run this again.", "OK"); return; }

        var imp = (TextureImporter)AssetImporter.GetAtPath(Path);
        if (imp != null && (imp.mipmapEnabled || imp.maxTextureSize < 2048))
        {
            imp.mipmapEnabled = false; imp.maxTextureSize = 2048; imp.textureCompression = TextureImporterCompression.Compressed;
            imp.SaveAndReimport();
        }

        var cam = Camera.main;
        if (cam == null) { EditorUtility.DisplayDialog("Garage", "Main Camera not found (open the MainMenu scene).", "OK"); return; }
        MeshRenderer quad = null;
        foreach (var r in cam.GetComponentsInChildren<MeshRenderer>(true)) { quad = r; break; }
        if (quad == null) { EditorUtility.DisplayDialog("Garage", "Background quad under Main Camera not found.", "OK"); return; }

        // own material copy so nothing else changes
        var mat = new Material(quad.sharedMaterial);
        if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
        if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
        mat.mainTextureScale = Vector2.one; mat.mainTextureOffset = Vector2.zero;
        AssetDatabase.CreateAsset(mat, "Assets/_Game/UI/Garage/GarageBG.mat");
        quad.sharedMaterial = mat;

        // keep the quad's height, set width to the image's aspect (no stretching)
        var s = quad.transform.localScale;
        quad.transform.localScale = new Vector3(s.y * tex.width / (float)tex.height, s.y, s.z);

        // train: straight, head-on track, vanishing point near screen centre-right
        var vsel = Object.FindFirstObjectByType<VehicleSelection>(FindObjectsInactive.Include);
        if (vsel != null)
        {
            var st = vsel.GetComponent<GarageStage>();
            if (st == null) st = vsel.gameObject.AddComponent<GarageStage>();
            st.railAngle = 0f;          // 0 = train drives straight at the camera
            st.stopScreenX = 0.53f;   // the track's vanishing point in the photo
            st.floorScreenY = 0.38f;
            st.sizeOnScreen = 0.40f;
            EditorUtility.SetDirty(st);
        }
        EditorSceneManager.MarkSceneDirty(cam.gameObject.scene);
        EditorSceneManager.SaveScene(cam.gameObject.scene);
        AssetDatabase.SaveAssets();
        Debug.Log("[Garage] New background applied. Press Play > Train Selection to check.");
    }
}
