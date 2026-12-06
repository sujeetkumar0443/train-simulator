using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using WSMGameStudio.RailroadSystem;

// Train Simulator > Build EP20 Train Prefab
// Makes Assets/NewAssets/Trains/EP20/EP20_Train.prefab from the WSM s_Locomotive_01_Blue rig:
//  - keeps the WSM controller, joints, sensors, audio, particles (so driving/coupling still work)
//  - hides the old body meshes and removes the old wheel scripts
//  - puts the EP-20 body + its 6 wheelsets in place, wheels on visual TrainWheel_v3 pivots
// It does NOT touch the existing locomotive prefabs.
public static class BuildEP20Train
{
    const string TemplatePath = "Assets/WSM Game Studio/Train Controller_v3/Prefabs/s_Locomotive_01_Blue.prefab";
    const string ModelPath    = "Assets/NewAssets/Trains/EP20/EP20.fbx";
    const string OutPath      = "Assets/NewAssets/Trains/EP20/EP20_Train.prefab";

    [MenuItem("Train Simulator/Build EP20 Train Prefab", false, 41)]
    public static void Run()
    {
        var tpl = AssetDatabase.LoadAssetAtPath<GameObject>(TemplatePath);
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (tpl == null || model == null)
        {
            EditorUtility.DisplayDialog("EP20 train", "Missing file:\n" + (tpl == null ? TemplatePath + "\n" : "") + (model == null ? ModelPath : ""), "OK");
            return;
        }

        var log = new StringBuilder();
        var root = (GameObject)PrefabUtility.InstantiatePrefab(tpl);
        root.name = "EP20_Train";
        try
        {
            var loco = root.GetComponentInChildren<SplineBasedLocomotive>(true);
            if (loco == null) { Fail("No SplineBasedLocomotive in template", root); return; }

            // 1. template: measure its body axis, then remove old wheels and hide old body meshes
            var tplMeshes = root.GetComponentsInChildren<MeshFilter>(true).Where(m => m.sharedMesh != null && !IsWheelObject(m.transform, root.transform)).ToList();
            Bounds tplB = RootBounds(tplMeshes, root.transform);
            int tplAxisIsX = tplB.size.x >= tplB.size.z ? 1 : 0;
            log.AppendLine("template body size: " + tplB.size);

            var oldWheels = root.GetComponentsInChildren<Component>(true)
                .Where(c => c is TrainWheel_v3 || c.GetType().Name == "FrontWheel" || c.GetType().Name == "BackWheel")
                .Select(c => c.gameObject).Distinct().ToList();
            foreach (var g in oldWheels) if (g != null && g.transform != root.transform) Object.DestroyImmediate(g);
            log.AppendLine("removed old wheel objects: " + oldWheels.Count);

            int hidden = 0;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer) continue;
                if (r.GetComponent<SplineBasedLocomotive>() != null) continue;
                r.enabled = false; hidden++;
            }
            log.AppendLine("hidden old renderers: " + hidden);

            // 2. put the EP-20 model in
            var m = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            // unpack so the wheelsets can be moved under their pivots (Unity blocks this on prefab instances)
            PrefabUtility.UnpackPrefabInstance(m, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            m.name = "EP20_Model";
            m.transform.localPosition = Vector3.zero;
            m.transform.localRotation = Quaternion.identity;
            m.transform.localScale = Vector3.one;

            var all = m.GetComponentsInChildren<MeshFilter>(true).Where(f => f.sharedMesh != null).ToList();
            var wheelMeshes = all.Where(f => f.name.ToLower().Contains("koleso")).ToList();
            var bodyMeshes = all.Except(wheelMeshes).ToList();
            log.AppendLine("EP20 meshes: body " + bodyMeshes.Count + ", wheel parts " + wheelMeshes.Count);
            if (wheelMeshes.Count == 0) { Fail("No koleso wheel meshes in EP20 model", root); return; }

            // 3. match the long axis to the template and stand the model on the rails
            Bounds eb = RootBounds(bodyMeshes, root.transform);
            int epAxisIsX = eb.size.x >= eb.size.z ? 1 : 0;
            if (epAxisIsX != tplAxisIsX)
            {
                m.transform.localRotation = Quaternion.Euler(0, 90, 0);
                log.AppendLine("rotated EP20 90 deg to match template direction");
            }
            Bounds all1 = RootBounds(all, root.transform);
            Bounds wb1 = RootBounds(wheelMeshes, root.transform);
            Vector3 shift = new Vector3(-all1.center.x, -wb1.min.y, -all1.center.z);
            m.transform.localPosition += shift;
            log.AppendLine("shifted model by " + shift);

            // 4. one visual wheel pivot per wheelset, axle on local X (what TrainWheel_v3 spins around)
            var sets = wheelMeshes.OrderBy(f => RootBounds(new List<MeshFilter> { f }, root.transform).center.z)
                                  .ThenBy(f => RootBounds(new List<MeshFilter> { f }, root.transform).center.x).ToList();
            var wheelScripts = new List<TrainWheel_v3>();
            for (int i = 0; i < sets.Count; i++)
            {
                var f = sets[i];
                Bounds b = RootBounds(new List<MeshFilter> { f }, root.transform);
                Vector3 s = b.size;
                int axis = (s.x >= s.y && s.x >= s.z) ? 0 : (s.y >= s.z ? 1 : 2);
                float radius = (axis == 0 ? (s.y + s.z) : axis == 1 ? (s.x + s.z) : (s.x + s.y)) * 0.25f;
                var pivot = new GameObject("Wheel_" + (i + 1)).transform;
                pivot.SetParent(root.transform, false);
                pivot.localPosition = b.center;
                pivot.localRotation = axis == 0 ? Quaternion.identity : axis == 1 ? Quaternion.Euler(0, 0, 90) : Quaternion.Euler(0, 90, 0);
                f.transform.SetParent(pivot, true);
                var tw = pivot.gameObject.AddComponent<TrainWheel_v3>();
                tw.visualWheels = true;
                tw.radius = radius;
                wheelScripts.Add(tw);
                log.AppendLine("wheel " + (i + 1) + ": radius " + radius.ToString("0.000") + " m, axle axis " + "XYZ"[axis]);
            }

            // 5. hand the wheel list to the WSM locomotive so it drives them
            var so = new SerializedObject(loco);
            var prop = so.FindProperty("_wheelsScripts");
            prop.ClearArray();
            for (int i = 0; i < wheelScripts.Count; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = wheelScripts[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            log.AppendLine("locomotive wheel list set: " + wheelScripts.Count);

            // 6. save as a new prefab
            PrefabUtility.SaveAsPrefabAsset(root, OutPath);
            Object.DestroyImmediate(root);
            AssetDatabase.Refresh();
            Debug.Log("[EP20] Built " + OutPath + "\n" + log);
            EditorUtility.DisplayDialog("EP20 train", "Built " + OutPath + "\n\n" + wheelScripts.Count + " wheels set up.\nNext: press Play in the Garage and check the wheels turn.", "OK");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[EP20] failed: " + e + "\n" + log);
            Object.DestroyImmediate(root);
        }
    }

    static void Fail(string why, GameObject root)
    {
        Debug.LogError("[EP20] " + why);
        Object.DestroyImmediate(root);
    }

    static bool IsWheelObject(Transform t, Transform stop)
    {
        for (var p = t; p != null && p != stop; p = p.parent)
            if (p.GetComponent<TrainWheel_v3>() != null || p.name.StartsWith("FrontWheel") || p.name.StartsWith("BackWheel")) return true;
        return false;
    }

    // bounds of the meshes, measured in the root's local space
    static Bounds RootBounds(List<MeshFilter> meshes, Transform root)
    {
        bool first = true; Bounds b = new Bounds();
        foreach (var f in meshes)
        {
            foreach (var v in f.sharedMesh.vertices)
            {
                Vector3 p = root.InverseTransformPoint(f.transform.TransformPoint(v));
                if (first) { b = new Bounds(p, Vector3.zero); first = false; }
                else b.Encapsulate(p);
            }
        }
        return b;
    }
}
