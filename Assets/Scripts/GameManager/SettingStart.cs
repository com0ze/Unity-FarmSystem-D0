using UnityEngine;

public class SettingStart : MonoBehaviour
{
    public GameObject SettingCanvas;

    void Start()
    {
        SettingCanvas.SetActive(false);
    }

    public void ToggleSettings()
    {
        SettingCanvas.SetActive(!SettingCanvas.activeSelf);
    }
}
