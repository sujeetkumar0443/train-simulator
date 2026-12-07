using UnityEngine;
using UnityEngine.UI;

// Live stats for the train shown in Train Selection (replaces the old baked-in stat pictures).
// Order of every array = order of VehicleSelection.Vehicle.
public class TrainStatsPanel : MonoBehaviour
{
    public Text nameText;
    public Text counterText;
    public Text[] valueTexts = new Text[4];   // speed, power, acceleration, braking
    public Image[] fills = new Image[4];
    public string[] trainNames = { "TRAIN 1", "TRAIN 2", "TRAIN 3", "TRAIN 4" };
    public float[] speed = { 210, 180, 145, 175 };
    public float[] power = { 150, 110, 90, 110 };
    public float[] accel = { 79, 80, 80, 95 };
    public float[] brake = { 80, 55, 85, 50 };
    public float maxSpeed = 250, maxPower = 200, maxAccel = 100, maxBrake = 100;
    public int trainCount = 4;

    int shown = -1;
    float[] target = new float[4];

    void OnEnable()
    {
        shown = -1; for (int i = 0; i < fills.Length; i++) if (fills[i] != null) fills[i].fillAmount = 0;
        var vs = FindFirstObjectByType<VehicleSelection>();
        if (vs != null) vs.ReplayDriveIn();   // replay the train drive-in whenever the Garage opens
    }

    void Update()
    {
        var cc = TrainCatalog.Get();
        int n = cc != null && cc.trains != null && cc.trains.Length > 0 ? cc.trains.Length : speed.Length;
        int idx = Mathf.Clamp(VehicleSelection._index, 0, n - 1);
        if (idx != shown) { shown = idx; Apply(idx); }
        for (int i = 0; i < fills.Length; i++)
            if (fills[i] != null) fills[i].fillAmount = Mathf.MoveTowards(fills[i].fillAmount, target[i], Time.unscaledDeltaTime * 2.2f);
    }

    void Apply(int i)
    {
        var cat = TrainCatalog.Get();
        if (cat != null && cat.trains != null && i < cat.trains.Length && cat.trains[i] != null)
        {
            var t = cat.trains[i];
            float maxTop = 0, maxAcc = 0, maxBrk = 0, maxHp = 0;
            foreach (var x in cat.trains) { if (x == null) continue; maxTop = Mathf.Max(maxTop, x.topSpeed); maxAcc = Mathf.Max(maxAcc, x.accelRate); maxBrk = Mathf.Max(maxBrk, x.brakeRate); maxHp = Mathf.Max(maxHp, x.horsepower); }
            float a = Mathf.Round(100f * t.accelRate / Mathf.Max(0.01f, maxAcc)), b = Mathf.Round(100f * t.brakeRate / Mathf.Max(0.01f, maxBrk));
            target[0] = t.topSpeed / Mathf.Max(1f, maxTop); target[1] = t.horsepower / Mathf.Max(1f, maxHp); target[2] = a / 100f; target[3] = b / 100f;
            Set(0, t.topSpeed.ToString("0") + " km/h"); Set(1, t.horsepower.ToString("0") + " hp");
            Set(2, a.ToString("0")); Set(3, b.ToString("0") + "%");
            if (nameText != null) nameText.text = t.name;
            if (counterText != null) counterText.text = (i + 1) + " / " + cat.trains.Length;
            return;
        }
        target[0] = speed[i] / maxSpeed; target[1] = power[i] / maxPower; target[2] = accel[i] / maxAccel; target[3] = brake[i] / maxBrake;
        Set(0, speed[i].ToString("0") + " km/h"); Set(1, power[i].ToString("0") + " hp");
        Set(2, accel[i].ToString("0")); Set(3, brake[i].ToString("0") + "%");
        if (nameText != null) nameText.text = i < trainNames.Length ? trainNames[i] : "TRAIN " + (i + 1);
        if (counterText != null) counterText.text = (i + 1) + " / " + trainCount;
    }
    void Set(int k, string v) { if (k < valueTexts.Length && valueTexts[k] != null) valueTexts[k].text = v; }
}
