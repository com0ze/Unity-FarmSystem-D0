using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gamemanager : MonoBehaviour
{
    public static Gamemanager Instance; // 싱글톤 인스턴스
    [HideInInspector]
    public bool StageClear;
    [HideInInspector]
    public int n;
    public GameObject Player;
    private Transform Ptransform;
    public GameObject LPortal;
    public GameObject RPortal;
    public GameObject UpPortal;
    public float TriangleSize; // 포탈 소환할 삼각형 한 변의 길이
    [HideInInspector]
    public bool SemiStop;
    [Header("좌, 우, 상 씬 목록")]
    [SerializeField]
    public List<string> Llist;
    public List<string> Rlist;
    public List<string> Uplist;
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
            Ptransform = Player.GetComponent<Transform>();
    }
    void Update()
    {
        if (StageClear == true && SemiStop == false)
        {
            Vector2 L = new (Ptransform.position.x - (TriangleSize / 2f), Ptransform.position.y - (TriangleSize / (2 * Mathf.Sqrt(3))));
            Instantiate(LPortal, L, Quaternion.identity);
            Vector2 R = new (Ptransform.position.x + (TriangleSize / 2f), Ptransform.position.y - (TriangleSize / (2 * Mathf.Sqrt(3))));
            Instantiate(RPortal, R, Quaternion.identity);
            Vector2 Up = new (Ptransform.position.x, Ptransform.position.y + (TriangleSize / Mathf.Sqrt(3f)));
            Instantiate(UpPortal, Up, Quaternion.identity);
            SemiStop = true;
        }
    }
}
