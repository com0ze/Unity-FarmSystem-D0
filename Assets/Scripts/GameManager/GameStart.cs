using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{
    public void Gs()
    {
        LoadingSceneManager.targetSceneName = "StartStage";
        Initiate.Fade("Loading", Color.black, 1.0f);
    }
}
