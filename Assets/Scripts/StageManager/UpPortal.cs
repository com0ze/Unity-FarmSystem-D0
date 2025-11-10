using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UpPortal : MonoBehaviour
{
    private Gamemanager gm;
    [HideInInspector]
    public string NextMap;
    void Start()
    {
        gm = FindFirstObjectByType<Gamemanager>();
        NextMap = gm.Uplist[gm.n];
        gm.Uplist.RemoveAt(gm.n);
    }
    void Update()
    {
        transform.RotateAround(transform.position, Vector3.forward, -60f * Time.deltaTime);
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        var kb = Keyboard.current;
        if (kb.eKey.isPressed)
        {
            Destroy(gameObject);
            // StageClear 리셋
            gm.StageClear = false;
            SceneManager.LoadScene(NextMap);
        }
    }
}
