using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("설정 참조")]
    public AudioMixer audioMixer;
    public Image brightnessOverlay;
    
    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        SetVolume(savedVolume);
        float savedBrightness = PlayerPrefs.GetFloat("Brightness", 1f);
        SetBrightness(savedBrightness);
    }

    public void SetVolume(float value)
    {
        float dbVolume = (value <= 0.001f) ? -80f : (Mathf.Log10(value) * 20);
        if(audioMixer != null) audioMixer.SetFloat("MasterVolume", dbVolume);
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void SetBrightness(float value)
    {
        if (brightnessOverlay != null)
        {
            float alpha = 1.0f - value;
            Color color = brightnessOverlay.color;
            color.a = alpha;
            brightnessOverlay.color = color;
        }
        PlayerPrefs.SetFloat("Brightness", value);
    }

    public float GetCurrentVolume() { return PlayerPrefs.GetFloat("Volume", 1f); }
    public float GetCurrentBrightness() { return PlayerPrefs.GetFloat("Brightness", 1f); }
}