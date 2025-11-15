using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonFunc : MonoBehaviour
{
    private PlayerController pc;
    private string StartName = "StartStage";
    private string MainName = "Boot";
    private GameObject Set;
    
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
    
    public void ToggleSettings()
    {
        // 자식 오브젝트도 찾을 수 있도록 FindObjectsByType 사용
        if (Set == null)
        {
            GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
            foreach (GameObject obj in allObjects)
            {
                if (obj.name == "SettingImage")
                {
                    Set = obj;
                    break;
                }
            }
        }
        
        if (Set != null) Set.SetActive(!Set.activeSelf);
    }
}
