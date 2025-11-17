using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonFunc : MonoBehaviour
{
    private PlayerController pc;
    public static ButtonFunc Instance;

    void Start()
    {
        pc = FindFirstObjectByType<PlayerController>();
    }

    public void LoadStart()
    {
        LoadingSceneManager.targetSceneName = "StartStage";
        LoadingSceneManager.shouldCleanDontDestroy = true;
        Initiate.Fade("Loading", Color.black, 1.0f);
    }
    public void LoadMain() 
    {
        LoadingSceneManager.targetSceneName = "Boot";
        LoadingSceneManager.shouldCleanDontDestroy = true; 
        Initiate.Fade("Loading", Color.black, 1.0f);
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
}
