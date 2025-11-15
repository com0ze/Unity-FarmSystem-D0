using UnityEngine;
using UnityEngine.SceneManagement;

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
    void Awake()
    {
        // 사용자 설정
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
        AudioListener.volume = savedVolume;
        float savedBrightness = PlayerPrefs.GetFloat("MasterBrigtness", 1.0f);
        AudioListener.volume = savedBrightness;

        gm = FindAnyObjectByType<Gamemanager>();
        n = Random.Range(0, gm.Llist.Count);
    }
    void Start()
    {
        stageStartTime = Time.time;
        stageClear = false;
        portalSpawned = false;
    }
    
    void Update()
    {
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
            // 유한맵 클리어 조건
            GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
            if (enemy == null)
            {
                stageClear = true;
            }
        }
        else
        {
            // 무한맵 클리어 조건
            float timeElapsed = Time.time - stageStartTime;
            if (timeElapsed >= timeLimit)
            {
                stageClear = true;
            }
        }
    }
    
    void SpawnPortals()
    {
        if (Gamemanager.Instance != null)
        {
            Gamemanager.Instance.SpawnPortals();
        }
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
