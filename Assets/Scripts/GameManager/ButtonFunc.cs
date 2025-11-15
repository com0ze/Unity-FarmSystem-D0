using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonFunc : MonoBehaviour
{
    private PlayerController pc;
    private string StartName = "StartStage";
    private string MainName = "Boot";
    public static ButtonFunc Instance;
    private GameObject SettingCanvas;

    public void LoadStart()
    {
        LoadingSceneManager.targetSceneName = StartName;
        LoadingSceneManager.shouldCleanDontDestroy = true;
        Initiate.Fade("Loading", Color.black, 1.0f);
    }
    public void LoadMain() 
    {
        LoadingSceneManager.targetSceneName = MainName;
        LoadingSceneManager.shouldCleanDontDestroy = true; 
        Initiate.Fade("Loading", Color.black, 1.0f);
    }
    
    void Start()
    {
        pc = FindFirstObjectByType<PlayerController>();
        SettingCanvas = GameObject.Find("SettingCanvas");
        SettingCanvas.SetActive(false);
    }
    
    public void Con()
    {
        pc.Continue();
    }
    
    public void St()
    {
        pc.GameStop();
    }
    
    public void Kil()
    {
        pc.KillGame();
    }

    public void ToggleSettings()
    {
        SettingCanvas.SetActive(!SettingCanvas.activeSelf);
    }
}
