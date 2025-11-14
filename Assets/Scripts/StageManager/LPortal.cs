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
    private RewardData rewardToShow; // 추가한 부분 11/14 김강현 / 포탈이 보여줄 보상 정보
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
                // 추가된 부분 11/14 김강현
                if (gm != null && rewardToShow != null)
                {
                    gm.OnRewardSelected(rewardToShow); // gm의 리워드 함수 호출
                }
                // 추가된 부분 끝

                Destroy(gameObject);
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

            // 추가된 부분 11/14 김강현
            // 왼쪽 포탈에 보상 정보 저장
            if (Gamemanager.Instance != null)
                this.rewardToShow = Gamemanager.Instance.leftPortalReward; 
            // 여기까지 (11/14 김강현)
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
