using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonFunc : MonoBehaviour
{
    private PlayerController pc;
    private string StartName = "StartStage";
    private string MainName = "Boot";
    [SerializeField]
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

    public void OpenSetting()
    {
        SettingCanvas.SetActive(true);
    }

    public void CloseSetting()
    {
        SettingCanvas.SetActive(false);
    }
}
