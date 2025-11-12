using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gamemanager : MonoBehaviour
{
    private int mobcount = 0; // 유한맵의 남은 몹 수
    private float TimeLeft = 30f; // 무한맵 남은 시간
    private bool LimitedStage = true; // 유한맵이면 true 무한이면 false
    private bool Dead = false;
    public static Gamemanager Instance; // 싱글톤 인스턴스
    public GameObject DeathScreen;
    public float SpawnLength;
    [HideInInspector]
    public bool StageClear;
    [HideInInspector]
    public int n;
    public GameObject Player;
    private Transform Ptransform;
    private PlayerController playerController;
    public GameObject LPortal;
    public GameObject RPortal;
    [HideInInspector]
    public bool SemiStop; // 포탈 중복 출현 방지
    [Header("좌, 우 씬 목록")]
    [SerializeField]
    public List<string> Llist;
    public List<string> Rlist;
    public List<string> Bosslist;
    
    void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Player != null)
        {
            Player.transform.position = Vector3.zero;
            Ptransform = Player.GetComponent<Transform>();
            
            var vcam = FindFirstObjectByType<Unity.Cinemachine.CinemachineCamera>();
            if (vcam != null)
            {
                vcam.Follow = Player.transform;
            }
        }
    }

    void Start()
    {
        if (Player != null)
        {
            Ptransform = Player.GetComponent<Transform>();
            playerController = Player.GetComponent<PlayerController>();
        }  
    }
    
    void Update()
    {
        // 죽음 처리
        if (playerController.health <= 0f && SemiStop == false)
            Dead = true;

        // 클리어 기준 및 포탈 생성
        if (SemiStop == false && Dead == false && ((LimitedStage == true && mobcount == 0) || (LimitedStage == false && TimeLeft - Time.timeSinceLevelLoad <= 0))) // 유한맵
            StageClear = true;
        if ((StageClear == true && Dead == false && SemiStop == false) || )
        {
            Vector2 L = new(Ptransform.position.x - SpawnLength, Ptransform.position.y);
            Instantiate(LPortal, L, Quaternion.identity);
            Vector2 R = new(Ptransform.position.x + SpawnLength, Ptransform.position.y);
            Instantiate(RPortal, R, Quaternion.identity);
            SemiStop = true;
        }

        // 사망
        if (Dead == true && SemiStop == false)
        {
            SemiStop = true;
            DeathScreen.SetActive(true);
        }
    }
}
