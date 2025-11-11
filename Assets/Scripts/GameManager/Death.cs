using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Death : MonoBehaviour
{
    private string SceneName = "";   
    public void Load() 
    {
        SceneManager.LoadScene(SceneName);
    }
}