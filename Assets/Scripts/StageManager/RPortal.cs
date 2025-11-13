using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Mathematics;

public class RPortal : MonoBehaviour
{
    private Gamemanager gm;
    public GameObject RCanvas;
    [HideInInspector]
    public string NextMap;
    GameObject temp;
    private RewardData rewardToShow; // 추가한 부분 11/14 김강현 / 포탈이 보여줄 보상 정보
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
                // 추가된 부분 11/14 김강현
                if (gm != null && rewardToShow != null)
                {
                    gm.OnRewardSelected(rewardToShow); // gm의 리워드 함수 호출
                }
                // 여기까지 (11/14 김강현)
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
            Vector2 RPos = new(transform.position.x, transform.position.y + 1f);
            temp = Instantiate(RCanvas, RPos, quaternion.identity);

            // 추가된 부분 11/14 김강현
            // 오른쪽 포탈에 보상 정보 저장
            if (Gamemanager.Instance != null)
                this.rewardToShow = Gamemanager.Instance.rightPortalReward; 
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
