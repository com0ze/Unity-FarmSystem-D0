using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections;

public class Gamemanager : MonoBehaviour
{
    private bool Dead = false;
    private bool DeadStop = false;
    public static Gamemanager Instance; // 싱글톤 인스턴스
    public GameObject DeathScreen;
    public float SpawnLength;
    [HideInInspector]
    public int n;
    public GameObject Player;
    private Transform Ptransform;
    private PlayerController playerController;
    public GameObject LPortal;
    public GameObject RPortal;
    [Header("좌, 우 씬 목록")]
    [SerializeField]
    public List<string> Llist;
    public List<string> Rlist;
    public List<string> Bosslist;

    // 추가된 부분 11/14 김강현
    // 게임 진행 상태
    public int currentStageIndex = 0;
    public enum WeaponPath { None, Melee, Ranged }
    public WeaponPath currentPath = WeaponPath.None;
    private WeaponID currentWeaponID = WeaponID.Unarmed;
    
    // 보상 데이터
    public List<RewardData> meleeWeaponRewards;
    public List<RewardData> rangedWeaponRewards;
    public RewardData healthReward;
    public RewardData damageReward;

    //다음 포탈 보상
    public RewardData leftPortalReward;
    public RewardData rightPortalReward;
    // 여기까지 (11/14 김강현)
    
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

        // 추가된 부분 11/14 김강현
        // 다음 스테이지 넘어갈 때 보상 계산
        AssignNextRewards();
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
        if (playerController.health <= 0f)
            Dead = true;
        // 사망
        if (Dead == true && DeadStop == false)
        {
            DeadStop = true;
            StartCoroutine(ShowDeathScreen());
        }
    }
    
    // 포탈 생성 (StageManager에서 호출)
    public void SpawnPortals()
    {
        if (Player != null && Ptransform != null)
        {
            Vector2 L = new(Ptransform.position.x - SpawnLength, Ptransform.position.y);
            Instantiate(LPortal, L, Quaternion.identity);
            Vector2 R = new(Ptransform.position.x + SpawnLength, Ptransform.position.y);
            Instantiate(RPortal, R, Quaternion.identity);
        }
    }
    
    // 사망 상태 확인 (StageManager에서 호출)
    public bool IsDead()
    {
        return Dead;
    }
    
    // 사망 페이드
    IEnumerator ShowDeathScreen()
    {
        DeathScreen.SetActive(true);
        yield return null;
    }


    // 추가된 부분 11/14 김강현

    // 다음 스테이지 보상 계산 함수
    void AssignNextRewards()
    {
        // 0 스테이지
        if (currentStageIndex == 0)
        {
            leftPortalReward = meleeWeaponRewards[Random.Range(0, meleeWeaponRewards.Count)];
            rightPortalReward = rangedWeaponRewards[Random.Range(0, rangedWeaponRewards.Count)];
            if (Random.value < 0.5f) { var temp = leftPortalReward; leftPortalReward = rightPortalReward; rightPortalReward = temp; }
            return;
        }
        // 1~3 스테이지
        if (currentStageIndex >= 1 && currentStageIndex <= 3)
        {
            List<RewardData> weaponPool;
            // 무기 경로 ( 근거리 / 원거리 )
            if (currentPath == WeaponPath.Melee)
                weaponPool = meleeWeaponRewards.Where(reward => reward.weaponID != currentWeaponID).ToList();
            else
                weaponPool = rangedWeaponRewards.Where(reward => reward.weaponID != currentWeaponID).ToList();
            
            // 확률에 따라 보상 계산
            leftPortalReward = CalculateReward(weaponPool);
            rightPortalReward = CalculateReward(weaponPool);
        }
    }

    // 보상 확률 계산 함수
    RewardData CalculateReward(List<RewardData> availableWeapons)
    {
        float roll = Random.value;
        if (roll <= 1f / 6f && availableWeapons.Count > 0) return availableWeapons[0];
        else if (roll <= 2f / 6f && availableWeapons.Count > 1) return availableWeapons[1];
        else if (roll <= 4f / 6f) return healthReward;
        else return damageReward;
    }


    public void OnRewardSelected(RewardData reward)
    {
        currentStageIndex++;

        switch (reward.type)
        {
            case RewardType.Weapon:
                playerController.ChangeWeapon(reward.weaponID);
                currentWeaponID = reward.weaponID;
                if (currentStageIndex == 1) // 스테이지가 1이면 무기 경로 (근거리 / 원거리 ) 확정됨
                {
                    currentPath = meleeWeaponRewards.Contains(reward) ? WeaponPath.Melee : WeaponPath.Ranged;
                }
                break;
            case RewardType.Health:
                playerController.IncreaseMaxHealth(reward.value);
                break;
            case RewardType.Damage:
                playerController.IncreaseDamageMultiplier(reward.value);
                break;
        }
    }
    // 여기까지 (11/14 김강현) 
}
