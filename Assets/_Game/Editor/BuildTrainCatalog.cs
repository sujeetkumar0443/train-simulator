using UnityEditor;
using UnityEngine;

// Train Simulator > Build Train Catalog : creates/updates Assets/Resources/TrainCatalog.asset
// with the 4 current Garage trains. Existing values you edited by hand are kept.
public static class BuildTrainCatalog
{
    const string Path = "Assets/Resources/TrainCatalog.asset";
    const string DefaultBody = "2fd10cf24d843494fad583fc01526999";   // Locomotive_01 body (Train 1)
    static readonly string[] Paints = {
        "fa4b65168252e094c8200c025785083e",         // Train      (Garage 1)
        "0b6aaae383730d248a00c945a1e3bb68",         // Train .1 1 (Garage 2)
        "06b09d197060afb49a43821e8680d25b",         // Train .2   (Garage 3)
        "b17bd10560d143c459fc7db0d2cc4322" };       // Train .3   (Garage 4)
    static readonly string[] Names = { "CITY SHUTTLE", "METRO RUNNER", "INTERCITY", "EXPRESS" };
    static readonly int[]   Price = { 0, 2000, 2800, 3500 };
    static readonly float[] Top   = { 60, 70, 80, 90 };
    static readonly float[] Acc   = { 4, 5, 6, 7 };
    static readonly float[] Brk   = { 5, 5.5f, 6.5f, 7.5f };
    static readonly int[]   Hp    = { 900, 1200, 1600, 2100 };

    [MenuItem("Train Simulator/Build Train Catalog", false, 40)]
    public static void Run()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
        var cat = AssetDatabase.LoadAssetAtPath<TrainCatalog>(Path);
        bool fresh = cat == null;
        if (fresh) { cat = ScriptableObject.CreateInstance<TrainCatalog>(); AssetDatabase.CreateAsset(cat, Path); }

        cat.defaultBody = Mat(DefaultBody);
        // The 4 garage trains are kept as they are.
        int total = Paints.Length;
        if (cat.trains == null || cat.trains.Length != total)
        {
            var old = cat.trains;
            cat.trains = new TrainCatalog.Train[total];
            for (int i = 0; i < total; i++)
            {
                if (old != null && i < old.Length && old[i] != null) { cat.trains[i] = old[i]; continue; }
                cat.trains[i] = new TrainCatalog.Train {
                    name = Names[i], price = Price[i], topSpeed = Top[i],
                    accelRate = Acc[i], brakeRate = Brk[i], horsepower = Hp[i] };
            }
        }
        for (int i = 0; i < total; i++)
            if (cat.trains[i].paint == null) cat.trains[i].paint = Mat(Paints[i]);

        EditorUtility.SetDirty(cat);
        AssetDatabase.SaveAssets();
        int missing = 0; foreach (var t in cat.trains) if (t.paint == null) missing++;
        Debug.Log("[TrainCatalog] " + (fresh ? "created " : "updated ") + Path + (missing > 0 ? "  (missing paints: " + missing + ")" : ""));
    }

    static Material Mat(string guid)
    {
        var p = AssetDatabase.GUIDToAssetPath(guid);
        return string.IsNullOrEmpty(p) ? null : AssetDatabase.LoadAssetAtPath<Material>(p);
    }
}
