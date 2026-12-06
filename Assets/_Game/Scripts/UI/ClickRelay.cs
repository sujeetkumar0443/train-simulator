using UnityEngine;
using UnityEngine.UI;

// Makes this button trigger the same action as another button (e.g. GARAGE = PLAY).
[RequireComponent(typeof(Button))]
public class ClickRelay : MonoBehaviour
{
    public Button source;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (source != null) source.onClick.Invoke();
        });
    }
}
