using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class StageManager : MonoBehaviour
{
    [Header("스테이지 설정")]
    public bool isLimitedStage = true; // true: 유한맵 (적 전부 처치), false: 무한맵 (시간 제한)
    public float timeLimit = 30f; // 무한맵 제한 시간
    public int n;
    private bool stageClear = false;
    private bool portalSpawned = false;
    private float stageStartTime;
    private Gamemanager gm;
    
    [Header("카운트다운 UI")]
    public TextMeshProUGUI countdownText; // 카운트다운 텍스트
    public GameObject countdownPanel; // 카운트다운 패널 (선택사항)
    private float enemyMoveDelay = 3f; // Enemy.cs와 동일하게 3초
    private bool countdownActive = false;
    
    [Header("무한맵 타이머 UI")]
    public TextMeshProUGUI TimeText; // 무한맵 타이머 텍스트
    public GameObject TimePanel; // 무한맵 타이머 패널 (선택사항)
    private bool timerActive = false;
    
    void Awake()
    {
        // 사용자 설정
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
        AudioListener.volume = savedVolume;
        float savedBrightness = PlayerPrefs.GetFloat("MasterBrigtness", 1.0f);
        AudioListener.volume = savedBrightness;

        gm = FindAnyObjectByType<Gamemanager>();
        if (gm.Llist.Count > 0)
            n = Random.Range(0, gm.Llist.Count);
        else
            n = 8759;
    }
    void Start()
    {
        stageStartTime = Time.time;
        stageClear = false;
        portalSpawned = false;
        
        // 유한맵인 경우만 카운트다운 활성화
        if (isLimitedStage)
        {
            // 씬에 적이 있는지 확인
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            if (enemies.Length > 0)
            {
                countdownActive = true;
                if (countdownText != null)
                    countdownText.gameObject.SetActive(true);
                if (countdownPanel != null)
                    countdownPanel.SetActive(true);
            }
            else
            {
                // 적이 없으면 카운트다운 UI 숨기기
                if (countdownText != null)
                    countdownText.gameObject.SetActive(false);
                if (countdownPanel != null)
                    countdownPanel.SetActive(false);
            }
            
            // 무한맵 타이머 숨기기
            if (TimeText != null)
                TimeText.gameObject.SetActive(false);
            if (TimePanel != null)
                TimePanel.SetActive(false);
        }
        else
        {
            // 무한맵이면 카운트다운 UI 숨기기
            if (countdownText != null)
                countdownText.gameObject.SetActive(false);
            if (countdownPanel != null)
                countdownPanel.SetActive(false);
            
            // 무한맵 타이머 활성화
            timerActive = true;
            if (TimeText != null)
                TimeText.gameObject.SetActive(true);
            if (TimePanel != null)
                TimePanel.SetActive(true);
        }
    }
    
    void Update()
    {
        // 카운트다운 표시
        if (countdownActive)
        {
            float timeRemaining = enemyMoveDelay - Time.timeSinceLevelLoad;
            if (timeRemaining > 0)
            {
                if (countdownText != null)
                {
                    countdownText.text = $"{Mathf.Ceil(timeRemaining)}";
                }
            }
            else
            {
                // 카운트다운 종료
                countdownActive = false;
                if (countdownText != null)
                    countdownText.gameObject.SetActive(false);
                if (countdownPanel != null)
                    countdownPanel.SetActive(false);
            }
        }
        
        // 무한맵 타이머 표시
        if (timerActive && !stageClear)
        {
            float timeLeft = GetTimeLeft();
            if (TimeText != null)
            {
                int minutes = Mathf.FloorToInt(timeLeft / 60f);
                int seconds = Mathf.FloorToInt(timeLeft % 60f);
                TimeText.text = $"{minutes:00}:{seconds:00}";
            }
        }
        
        // 사망 시 포탈 생성 안 함
        if (Gamemanager.Instance == null || Gamemanager.Instance.IsDead())
            return;
        
        // 이미 포탈이 생성되었으면 더 이상 확인하지 않음
        if (portalSpawned)
            return;
        
        // 클리어 조건 확인
        CheckStageClear();
        
        // 클리어 시 포탈 생성
        if (stageClear && !portalSpawned)
        {
            SpawnPortals();
            portalSpawned = true;
        }
    }
    
    void CheckStageClear()
    {
        if (isLimitedStage)
        {
            // Boss0 씬이면 보스가 모두 죽었을 때 클리어
            if (SceneManager.GetActiveScene().name == "Boss0")
            {
                GameObject boss = GameObject.FindGameObjectWithTag("Boss");
                if (boss == null)
                {
                    stageClear = true;
                }
            }
            else
            {
                // 유한맵 클리어 조건: 일반 적 모두 처치
                GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
                if (enemy == null)
                {
                    stageClear = true;
                }
            }
        }
        else
        {
            // 무한맵 클리어 조건
            float timeElapsed = Time.time - stageStartTime;
            if (timeElapsed >= timeLimit)
            {
                stageClear = true;
                // 무한맵 클리어 시 모든 적 제거
                DestroyAllEnemies();
            }
        }
    }
    
    void DestroyAllEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            Destroy(enemy);
        }
    }
    
    void SpawnPortals()
    {
        if (Gamemanager.Instance != null)
        {
            if (SceneManager.GetActiveScene().name == "StartStage")
            {
                StartCoroutine(SpawnPortalsWithDelay(1f));
            }
            else
            {
                Gamemanager.Instance.SpawnPortals();
            }
        }
        
        // 무한맵 클리어 시 타이머 숨기기
        if (!isLimitedStage)
        {
            timerActive = false;
            if (TimeText != null)
                TimeText.gameObject.SetActive(false);
            if (TimePanel != null)
                TimePanel.SetActive(false);
        }
    }

    IEnumerator SpawnPortalsWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (Gamemanager.Instance != null)
            Gamemanager.Instance.SpawnPortals();
    }
    
    // 남은 시간 반환 (무한맵용)
    public float GetTimeLeft()
    {
        if (isLimitedStage)
            return 0f;
        
        float timeElapsed = Time.time - stageStartTime;
        return Mathf.Max(0f, timeLimit - timeElapsed);
    }
    
    // 적 수 반환 (유한맵용)
    public int GetEnemyCount()
    {
        if (!isLimitedStage)
            return 0;
        
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        return enemies.Length;
    }
}
