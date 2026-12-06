using UnityEngine;

// One entry per train, same order as the Garage (VehicleSelection.Vehicle).
// Asset lives at Assets/Resources/TrainCatalog.asset (made by Train Simulator > Build Train Catalog).
[CreateAssetMenu(fileName = "TrainCatalog", menuName = "Train Simulator/Train Catalog")]
public class TrainCatalog : ScriptableObject
{
    [System.Serializable]
    public class Train
    {
        public string name = "TRAIN";
        public int price;
        public Material paint;              // locomotive body material (slot 0)
        public float topSpeed = 60f;        // km/h cap (max-speed slider max)
        public float accelRate = 5f;        // SplineBasedLocomotive.AccelerationRate
        public float brakeRate = 5f;        // SplineBasedLocomotive.BrakingDecelerationRate
        public int horsepower = 100;        // shown in Garage only
        public GameObject prefab;           // optional full model (EP-20); used in Gameplay when this train is selected
    }

    public Material defaultBody;            // body material the level trains are built with
    public Train[] trains;

    static TrainCatalog _inst;
    public static TrainCatalog Get()
    {
        if (_inst == null) _inst = Resources.Load<TrainCatalog>("TrainCatalog");
        return _inst;
    }

    // The train the player selected and owns (not just the one browsed in the Garage).
    public static int SelectedIndex
    {
        get
        {
            int i = PlayerPrefs.GetInt("Player", 0);
            if (PlayerPrefs.GetInt("Vehicle" + i, i == 0 ? 1 : 0) != 1) i = 0;
            var c = Get();
            int n = c != null && c.trains != null ? c.trains.Length : 1;
            return Mathf.Clamp(i, 0, Mathf.Max(0, n - 1));
        }
    }

    public Train Selected { get { return trains != null && trains.Length > 0 ? trains[SelectedIndex] : null; } }
}
