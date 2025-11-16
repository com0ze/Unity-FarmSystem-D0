using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Unity.Mathematics;
using System.Collections;
using TMPro;

public class RPortal : MonoBehaviour
{
    private Gamemanager gm;
    private StageManager sm;
    public GameObject RCanvas;
    [HideInInspector]
    public string NextMap;
    GameObject temp;
    private RewardData rewardToShow; // 추가한 부분 11/14 김강현 / 포탈이 보여줄 보상 정보
    private bool isLoading = false; // 로딩 중복 방지
    private bool isPlayerInPortal = false; // 플레이어가 포탈 안에 있는지
    void Start()
    {
        gm = FindFirstObjectByType<Gamemanager>();
        sm = FindFirstObjectByType<StageManager>();
        if (sm.n != 8759)
        {
            NextMap = gm.Rlist[sm.n];
            gm.Rlist.RemoveAt(sm.n);
        }
        else
        {
            NextMap = "Boss0";
        }
    }
    void Update()
    {
        transform.RotateAround(transform.position, Vector3.forward, -360f * Time.deltaTime);
        if (isPlayerInPortal && !isLoading && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            isLoading = true;
            // 추가된 부분 11/14 김강현
            if (gm != null && rewardToShow != null)
            {
                gm.OnRewardSelected(rewardToShow); // gm의 리워드 함수 호출
            }
            // 여기까지 (11/14 김강현)
            
            StartCoroutine(LoadNextScene());
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInPortal = true;
        }
    }
    
    IEnumerator LoadNextScene()
    {
        LoadingSceneManager.targetSceneName = NextMap;
        Initiate.Fade("Loading", Color.black, 1.0f);
        Destroy(gameObject);
        yield return null;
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
                rewardToShow = Gamemanager.Instance.rightPortalReward;
            
            // 보상 정보를 UI에 표시
            if (temp != null && rewardToShow != null)
            {
                UpdateRewardUI(temp);
            }
            // 여기까지 (11/14 김강현)
        }   
    }
    
    void UpdateRewardUI(GameObject canvas)
    {
        // 캔버스에서 텍스트 찾기
        TextMeshProUGUI rewardText = canvas.GetComponentInChildren<TextMeshProUGUI>();
        UnityEngine.UI.Image rewardImage = canvas.GetComponentInChildren<UnityEngine.UI.Image>();
        
        if (rewardText != null)
        {
            string rewardInfo = "";
            switch (rewardToShow.type)
            {
                case RewardType.Weapon:
                    rewardInfo = $"{rewardToShow.displayName}";
                    break;
                case RewardType.Health:
                    rewardInfo = $"{rewardToShow.displayName}\n+{rewardToShow.value}";
                    break;
                case RewardType.Damage:
                    rewardInfo = $"{rewardToShow.displayName}\n+{rewardToShow.value * 100}%";
                    break;
            }
            rewardText.text = rewardInfo;
        }
        
        if (rewardImage != null && rewardToShow.icon != null)
        {
            rewardImage.sprite = rewardToShow.icon;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInPortal = false;
            Destroy(temp);
            temp = null;               
        }
    }
}
