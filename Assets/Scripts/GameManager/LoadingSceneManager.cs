using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;

public class LoadingSceneManager : MonoBehaviour
{
    public static string targetSceneName; // 로드할 목표 씬 이름
    public static bool shouldCleanDontDestroy = false; // 재시작 시에만 true
    [SerializeField] private TextMeshProUGUI loadingText;
    private Dictionary<string, string> PlaceList = new()
    {
        ["S1_L0(Field)"] = "운동장",
        ["S1_L1(Class)"] = "강의실",
        ["S1_L2(Library)"] = "도서관",
        ["S1_R0(Field)"] = "끝없는 운동장",
        ["S1_R1(Class)"] = "끝없는 강의실",
        ["S1_R2(Library)"] = "끝없는 도서관",
        ["StartStage"] = "미지의 공간",
        ["Boot"] = " "
    };
    private Dictionary<string, string> PlaceContext = new()
    {
        ["S1_L0(Field)"] = "바람이 불지 않는데 흙먼지가 스르륵 일어난다",
        ["S1_L1(Class)"] = "책상들은 누가 앉아 있었던 듯 어수선하게 어긋나 있다",
        ["S1_L2(Library)"] = "조용하지만 책장 사이에서 누군가 속삭이는 소리가 들리는 듯하다",
        ["S1_R0(Field)"] = "걷고 있어도 제자리인 듯한 섬뜩한 느낌이 든다",
        ["S1_R1(Class)"] = "배움엔 끝이 없다고 하였던가, 걷고 걸어도 끝은 보이지 않는다",
        ["S1_R2(Library)"] = "책장의 그림자가 사람 형상처럼 길게 뻗어 있다",
        ["StartStage"] = "알 수 없다",
        ["Boot"] = " "
    };
    [Header("UI 요소")]
    public Slider progressBar; // 로딩바
    public TextMeshProUGUI stageNameText; // 다음 스테이지 이름
    public TextMeshProUGUI stageContext; // 스테이지 설명
    public TextMeshProUGUI clickToContinueText; // 클릭하여 이동

    [Header("최소 로딩 시간 (초)")]
    public float minimumLoadTime = 2f; // 최소 로딩 화면 표시 시간
    
    void Start()
    {
        if (clickToContinueText != null)
        {
            clickToContinueText.gameObject.SetActive(false);
        }

        stageNameText.text = PlaceList[targetSceneName];
        stageContext.text = PlaceContext[targetSceneName];
        
        if (shouldCleanDontDestroy)
        {
            Clean();
            shouldCleanDontDestroy = false;
        }
        
        StartCoroutine(LoadSceneAsync());
    }
    
    private void Clean()
    {
        if (Gamemanager.Instance != null)
        {
            Destroy(Gamemanager.Instance.gameObject);
            Gamemanager.Instance = null;
        }
        PlayerController[] players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
        foreach (var player in players)
            Destroy(player.gameObject);
        ButtonFunc[] buttonFuncs = FindObjectsByType<ButtonFunc>(FindObjectsSortMode.None);
        foreach (var bf in buttonFuncs)
            Destroy(bf.gameObject);
        EventSystem[] eventSystems = FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
        foreach (var es in eventSystems)
            Destroy(es.gameObject);
    }
    
    IEnumerator LoadSceneAsync()
    {
        // Destroy가 실제로 적용되도록 한 프레임 대기
        yield return null;
        
        float startTime = Time.time;
        
        // 비동기 씬 로딩 시작
        AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneName);
        operation.allowSceneActivation = false; // 로딩 완료 후 자동 활성화 방지
        
        // 로딩 진행
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f); // 0~1로 정규화 (0.9 = 90%)
            loadingText.text = $"Loading... {operation.progress * 100}%";
            // UI 업데이트
            if (progressBar != null)
                progressBar.value = progress;
            
            // 로딩이 90% 완료되고 최소 시간이 지났으면
            if (operation.progress >= 0.9f)
            {
                float elapsedTime = Time.time - startTime;
                
                // 최소 로딩 시간 대기
                if (elapsedTime < minimumLoadTime)
                {
                    yield return new WaitForSeconds(minimumLoadTime - elapsedTime);
                }
                
                // 100% 표시
                if (progressBar != null)
                {
                    progressBar.value = 1f;
                    progressBar.gameObject.SetActive(false);
                }

                if (clickToContinueText != null)
                {
                    clickToContinueText.gameObject.SetActive(true);
                }
                
                // 마우스 왼쪽 버튼(0번) 입력을 대기
                while (!Input.GetMouseButtonDown(0))
                {
                    yield return null; 
                }    
                
                if (clickToContinueText != null)
                {
                    clickToContinueText.gameObject.SetActive(false);
                }

                Initiate.Fade(targetSceneName, Color.black, 1.0f);
                yield break;
            }
            
            yield return null;
        }
    }
}
