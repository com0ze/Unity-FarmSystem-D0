using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonFunc : MonoBehaviour
{
    private PlayerController pc;
    private string StartName = "StartScene";
    private string MainName = "Boot";
    public void LoadStart()
    {
        SceneManager.LoadScene(StartName);
    }
    public void LoadMain() 
    {
        SceneManager.LoadScene(MainName);
    }
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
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
}
