using UnityEngine;

public class CameraSwitcherSimple : MonoBehaviour
{
    public Camera cam0;
    public Camera cam1;
    public Camera cam2;
    public Camera cam3;
    public Camera cam4;
    public bool IscameraClick;
    public static CameraSwitcherSimple instance;
    private int currentCamera = 0;

    void Start()
    {
        instance = this;
        cam0.gameObject.SetActive(true);
        cam1.gameObject.SetActive(false);
        cam2.gameObject.SetActive(false);
        cam3.gameObject.SetActive(false);
        cam4.gameObject.SetActive(false);
    }

    public void SwitchCamera()
    {
        if (MainMenu.level == 0)
        {
            IscameraClick = true;
        }
        cam0.gameObject.SetActive(false);
        cam1.gameObject.SetActive(false);
        cam2.gameObject.SetActive(false);
        cam3.gameObject.SetActive(false);
        cam4.gameObject.SetActive(false);

        if (currentCamera == 0)
        {
            cam1.gameObject.SetActive(true);
            currentCamera = 1;
        }
        else if (currentCamera == 1)
        {
            cam2.gameObject.SetActive(true);
            currentCamera = 2;
        }
        else if (currentCamera == 2)
        {
            cam3.gameObject.SetActive(true);
            currentCamera = 3;
        }
        else if (currentCamera == 3)
        {
            cam4.gameObject.SetActive(true);
            currentCamera = 4;
        }
        else if (currentCamera == 4)
        {
            cam0.gameObject.SetActive(true);
            currentCamera = 0;
        }
    }
}
