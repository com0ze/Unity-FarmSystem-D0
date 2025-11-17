using UnityEngine;
using UnityEngine.InputSystem;

public class Extinguisher : MonoBehaviour
{
    [Header("소화기 스탯")]
    public int damage = 1;
    public float spinSpeed = 360f;
    public float spinDuration = 3.0f; // 지속시간
    public float attackCooldown = 1.0f; // 쿨타임

    // 무기의 현재 상태 관리
    private enum SpinState { Ready, Spinning, Cooldown }
    private SpinState currentState = SpinState.Ready;

    private float spinEndTime;      // 회전이 멈춰야 하는 시간
    private float cooldownEndTime;  // 쿨타임이 끝나는 시간

    [Header("회전축")]
    public GameObject smokePivotObject;

    private SpinAttack spinHitboxScript;
    private GameObject smokeHitboxObject_Child; 
    private PlayerController player;

    // ★ 추가된 부분: 소화기 사운드
    [Header("소화기 사운드")]
    public AudioClip loopAttackSound;   // 공격 중 반복 재생할 사운드
    public AudioSource audioSource;     // Player 오디오 재사용

    void Awake()
    {
        player = GetComponent<PlayerController>();

        // ★ 추가된 부분: Player의 AudioSource를 재사용
        if (player != null)
        {
            audioSource = player.audioSource;
        }
    }

    void OnEnable()
    {
        if (smokePivotObject == null)
        {
            Debug.LogError("Extinguisher.cs에 'SmokePivot'이 연결되지 않음");
            return; 
        }

        if (smokePivotObject.transform.childCount > 0)
        {
            smokeHitboxObject_Child = smokePivotObject.transform.GetChild(0).gameObject;
        }
        else
        {
            Debug.LogError("SmokePivot에 자식 오브젝트가 없음");
            return;
        }

        spinHitboxScript = smokeHitboxObject_Child.GetComponent<SpinAttack>();
        if (spinHitboxScript != null)
        {
            spinHitboxScript.Initialize(this.damage, player.damageMultiplier);
        }

        smokeHitboxObject_Child.SetActive(false);
        currentState = SpinState.Ready;
        cooldownEndTime = Time.time;
    }

    void OnDisable()
    {
        if (smokeHitboxObject_Child != null)
        {
            smokeHitboxObject_Child.SetActive(false);
        }

        if (smokePivotObject != null)
        {
            smokePivotObject.transform.rotation = Quaternion.identity;
        }

        // ★ 추가된 부분: 공격 종료 시 사운드도 꺼주기
        if (audioSource != null)
            audioSource.Stop();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (smokePivotObject == null || smokeHitboxObject_Child == null) return;

        switch (currentState)
        {
            case SpinState.Ready:
                bool spinKeyPressed = kb.upArrowKey.wasPressedThisFrame || 
                                      kb.downArrowKey.wasPressedThisFrame || 
                                      kb.leftArrowKey.wasPressedThisFrame || 
                                      kb.rightArrowKey.wasPressedThisFrame;
                
                if (spinKeyPressed)
                {
                    StartAttack();
                }
                break;

            case SpinState.Spinning:
                if (Time.time >= spinEndTime)
                {
                    StopAttack();
                }
                else
                {
                    PerformSpinRotation();
                }
                break;

            case SpinState.Cooldown:
                if (Time.time >= cooldownEndTime)
                {
                    currentState = SpinState.Ready;
                }
                break;
        }
    }

    void StartAttack()
    {
        currentState = SpinState.Spinning;
        
        spinEndTime = Time.time + spinDuration; 

        if (!smokeHitboxObject_Child.activeSelf)
        {
            smokeHitboxObject_Child.SetActive(true);

            if (spinHitboxScript != null)
            {
                spinHitboxScript.ResetHitEnemies();
            }
        }

        // ★ 추가된 부분: 공격 시작 시 루프 사운드 재생
        if (audioSource != null && loopAttackSound != null)
        {
            audioSource.clip = loopAttackSound;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void PerformSpinRotation()
    {
        smokePivotObject.transform.Rotate(0, 0, -spinSpeed * Time.deltaTime);
    }

    void StopAttack()
    {
        currentState = SpinState.Cooldown;
        cooldownEndTime = Time.time + attackCooldown;

        if (smokeHitboxObject_Child.activeSelf)
        {
            smokeHitboxObject_Child.SetActive(false);
        }

        smokePivotObject.transform.rotation = Quaternion.identity;

        // ★ 추가된 부분: 공격 종료 시 사운드 멈춤
        if (audioSource != null)
        {
            audioSource.Stop();       // 루프 사운드 종료
            audioSource.loop = false; // loop 초기화
        }
    }
}
