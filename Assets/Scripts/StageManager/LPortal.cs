using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Mathematics;

public class LPortal : MonoBehaviour
{
    private Gamemanager gm;
    public GameObject LCanvas;
    [HideInInspector]
    public string NextMap;
    GameObject temp;
    void Start()
    {
        gm = FindFirstObjectByType<Gamemanager>();
        NextMap = gm.Llist[gm.n];
        gm.Llist.RemoveAt(gm.n);
    }
    void Update()
    {
        transform.RotateAround(transform.position, Vector3.forward, 360f * Time.deltaTime);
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
        {
            Vector2 LPos = new(transform.position.x, transform.position.y + 1f);
            temp = Instantiate(LCanvas, LPos, quaternion.identity);
        }    
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(temp);
            temp = null;               
        }
    }
}
