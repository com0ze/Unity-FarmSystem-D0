using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider brightnessSlider;

    void OnEnable()
    {
        volumeSlider.value = UIManager.Instance.GetCurrentVolume();
        brightnessSlider.value = UIManager.Instance.GetCurrentBrightness();

        volumeSlider.onValueChanged.RemoveAllListeners();
        volumeSlider.onValueChanged.AddListener(UIManager.Instance.SetVolume);
        
        brightnessSlider.onValueChanged.RemoveAllListeners();
        brightnessSlider.onValueChanged.AddListener(UIManager.Instance.SetBrightness);
    }
}