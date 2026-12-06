using UnityEngine;
using UnityEngine.UI;

namespace WSMGameStudio.RailroadSystem
{
    public class DemoUI_v3 : MonoBehaviour
    {
        public GameObject hornbtn;
        public GameObject[] train;
        public Slider maxSpeedSlider;
        public Slider accelerationSlider;
        public Slider brakeSlider;
        public Toggle automaticBrakes;
        public Text playerInputText;
        private ILocomotive _locomotive;

        private ITrainDoorsController _doorController;
        private TrainPlayerInput _playerInput;
        public static DemoUI_v3 instance;
        private ILocomotive[] _locomotives;
        private ITrainDoorsController[] _doorControllers;
        private TrainPlayerInput[] _playerInputs;
        public bool Speedtutorial;
        public bool Isacceleration;
        public bool ishonk;
        public bool Isreverse;
        public bool Isengineon;
        private void Awake()
        {

            instance = this;
        }
        private void Start()
        {

            if (train == null || train.Length == 0) return;

            _locomotives = new ILocomotive[train.Length];
            _doorControllers = new ITrainDoorsController[train.Length];
            _playerInputs = new TrainPlayerInput[train.Length];

            for (int i = 0; i < train.Length; i++)
            {
                _locomotives[i] = train[i].GetComponent<ILocomotive>();
                _doorControllers[i] = train[i].GetComponent<ITrainDoorsController>();
                _playerInputs[i] = train[i].GetComponent<TrainPlayerInput>();
            }

            ConfigureInputText();
        }


        private void Update()
        {
            if (_locomotives == null) return;

            for (int i = 0; i < _locomotives.Length; i++)
            {
                if (_locomotives[i] == null) continue;

                if (_playerInputs[i] != null && _playerInputs[i].enablePlayerInput)
                    continue;

                if (maxSpeedSlider != null)
                {
                    _locomotives[i].MaxSpeed = maxSpeedSlider.value;
                    if (maxSpeedSlider.value >= 20)
                        Speedtutorial = true;
                }

                if (accelerationSlider != null)
                {

                    _locomotives[i].Acceleration = accelerationSlider.value;
                    if (accelerationSlider.value == 1) { 
                        Isacceleration = true;
                    }

                    if (accelerationSlider.value == -1 && Trigger.instance.StartReversing)
                    {
                        Isreverse = true;
                    }
                }
                if (automaticBrakes != null)
                    _locomotives[i].AutomaticBrakes = automaticBrakes.isOn;

                if (brakeSlider != null)
                {
                    brakeSlider.enabled = !_locomotives[i].AutomaticBrakes;

                    if (_locomotives[i].AutomaticBrakes)
                        brakeSlider.value = _locomotives[i].Brake;
                    else
                        _locomotives[i].Brake = brakeSlider.value;
                }
            }
        }


        private void ConfigureInputText()
        {
            if (playerInputText != null && _playerInput != null && _playerInput.inputSettings != null)
            {
                playerInputText.text = string.Format("Engines: {1}{0}" +
                    "Forward: {2}{0}" +
                    "Reverse: {3}{0}" +
                    "Speed (+): {4}{0}" +
                    "Speed (-): {5}{0}" +
                    "Brakes: {6}{0}" +
                    "Lights: {7}{0}" +
                    "Cabin Lights: {8}{0}" +
                    "Honk: {9}{0}" +
                    "Bell: {10}{0}" +
                    "Cabin Door: {11}{0}"
                    , System.Environment.NewLine, _playerInput.inputSettings.toggleEngine
                    , _playerInput.inputSettings.forward
                    , _playerInput.inputSettings.reverse
                    , _playerInput.inputSettings.increaseSpeed
                    , _playerInput.inputSettings.decreaseSpeed
                    , _playerInput.inputSettings.brakes
                    , _playerInput.inputSettings.lights
                    , _playerInput.inputSettings.internalLights
                    , _playerInput.inputSettings.honk
                    , _playerInput.inputSettings.bell
                    , _playerInput.inputSettings.cabinRightDoor
                    );
            }
        }

        public void ToggleEngine()
        {
            foreach (var loco in _locomotives)
            {
                if (loco != null)
                    loco.ToggleEngine();
            }
            if (MainMenu.level == 0)
                Isengineon = true;
        }


        public void ToggleLights()
        {
            if (_locomotives == null) return;

            foreach (var loco in _locomotives)
            {
                if (loco != null)
                    loco.ToggleLights();
            }
        }


        public void ToggleInternalLights()
        {
            if (_locomotives == null) return;

            foreach (var loco in _locomotives)
            {
                if (loco != null)
                    loco.ToggleInternalLights();
            }
        }

        public void Honk()
        {
            //if (_locomotives == null) return;
            //foreach (var loco in _locomotives)
            //{
            //    if (loco != null)
            //        loco.Honk();
            //}
            if (MainMenu.level == 0)
            {

                ishonk = true;
            }
        }



        public void ToggleBell()
        {
            if (_locomotives == null) return;

            foreach (var loco in _locomotives)
            {
                if (loco != null)
                    loco.ToogleBell();
            }
        }


        public void CabinDoor()
        {
            if (_doorController.CabinRightDoorOpen)
                _doorController.CloseCabinDoorRight();
            else
            {
                _doorController.OpenCabinDoorRight();
            }
        }
    }
}
