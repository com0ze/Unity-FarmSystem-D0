using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class RPortal : MonoBehaviour
{
    private Gamemanager gm;
    public GameObject RCanvas;
    [HideInInspector]
    public string NextMap;
    void Start()
    {
        gm = FindFirstObjectByType<Gamemanager>();
        NextMap = gm.Rlist[gm.n];
        gm.Rlist.RemoveAt(gm.n);
    }
    void Update()
    {
        transform.RotateAround(transform.position, Vector3.forward, -360f * Time.deltaTime);
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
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

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            RCanvas.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            RCanvas.SetActive(false);
    }
}
