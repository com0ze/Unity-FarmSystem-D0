using UnityEngine;
using UnityEngine.SceneManagement;

public class EventSystem : MonoBehaviour
{
    void Awake()
    {
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            if (obj != gameObject && obj.name == gameObject.name)
            {
                if (obj.scene.buildIndex == -1)
                {
                    Destroy(gameObject);
                    return;
                }
            }
        }
        DontDestroyOnLoad(gameObject);
    }
}
