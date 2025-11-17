using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

//추가된 부분(김강현 11/8) : 무기 타입
public enum WeaponID
{
    Unarmed = 0,
    Chair = 1,
    Extinguisher = 2,
    Umbrella = 3, 
    Book = 4, 
    Laser = 5, 
    Flask = 6
}

public class PlayerController : MonoBehaviour
{
    public GameObject gamestopscreen;
    [SerializeField] private TextMeshProUGUI weaponText;
    [SerializeField] private TextMeshProUGUI powerText;

    [Header("플레이어 스탯")]
    public float health = 10.0f; // 현재 체력
    public float FullHealth = 10.0f; // 최대 체력 (10개 x)

    public Image[] hearts = {};
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public float speed = 2f;

    // 추가된 부분 11/14 김강현
    public float damageMultiplier = 1.0f; // 데미지 배율
    // 여기까지 (11/14 김강현)

    //추가된 부분 (김강현 11/8)
    [Header("무기 상태 ")]
    public WeaponID currentWeaponState = WeaponID.Unarmed;
    private WeaponID previousWeaponState;
    private SpriteRenderer spriteRenderer;
    private Coroutine damageCoroutine;
    // 현재 플레이어와 접촉 중인 적 콜라이더 집합
    private HashSet<Collider2D> enemiesTouching = new HashSet<Collider2D>();

    [Header("무기 스크립트")]
    public Unarmed UnarmedScript;
    public Chair chairScript;
    public Extinguisher ExtinguisherScript;
    public Umbrella UmbrellaScript;
    public Book BookScript;
    public Laser LaserScript;
    public Flask FlaskScript;

    [Header("무기 외형")]
    public GameObject unarmedVisuals;
    public GameObject chairVisuals;
    public GameObject ExtinguisherVisuals;
    public GameObject UmbrellaVisuals;
    //여기까지 (김강현 11/8)
    public GameObject BookVisuals;
    public GameObject LaserVisuals;
    public GameObject FlaskVisuals;

    [Header("이동 방향 스프라이트")]
    public Sprite upSprite;
    public Sprite downSprite;
    public Sprite leftSprite;
    public Sprite rightSprite;

    private static PlayerController instance;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip damageClip;

    // --- [수정된 부분 1] ---
    // 물리 이동을 위한 변수 추가
    private Rigidbody2D rb;
    private Vector2 movementInput; 
    // 대시 관련
    [Header("대시 설정")]
    public float dashSpeed = 8f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 1.0f;
    private bool isDashing = false;
    private Vector2 dashDirection = Vector2.zero;
    private float dashEndTime = 0f;
    private float lastDashTime = -Mathf.Infinity;
    // -----------------------

    void Awake()
    {
        // 버그 수정
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        DontDestroyOnLoad(gameObject);
        
        Transform GameStopCanvas = gamestopscreen.transform.root;
        DontDestroyOnLoad(GameStopCanvas.gameObject);
        
        if (hearts != null && hearts.Length > 0 && hearts[0] != null)
        {
            Transform heartsRoot = hearts[0].transform.root;
            DontDestroyOnLoad(heartsRoot.gameObject);
        }
        
        spriteRenderer = GetComponent<SpriteRenderer>();

        // --- [수정된 부분 2] ---
        // Rigidbody 컴포넌트 가져오기
        rb = GetComponent<Rigidbody2D>();
        // AudioSource 설정 (Inspector에 할당하지 않은 경우 자동으로 추가)
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }
        }
        // -----------------------
    }

    //추가된 부분 (김강현 11/8)
    void Start()
    {
        previousWeaponState = currentWeaponState;
        ChangeWeapon(currentWeaponState);
        UpdateWeaponText();
        UpdatePowerText();
    }
    //여기까지(김강현 11/8)

    public void Continue()
    {
        gamestopscreen.SetActive(false);
        Time.timeScale = 1;
    }

    public void GameStop()
    {
        gamestopscreen.SetActive(true);
        Time.timeScale = 0;
    }

    // 게임 종료 함수인데 에디터에서는 안 먹히고 빌드에서만 먹힙니다.
    public void KillGame()
    {
        Application.Quit();
    }

    void Update()
    {
        // hearts 배열 검증 (씬 전환 시 UI가 파괴될 수 있음)
        if (hearts != null && hearts.Length > 0)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] == null) // 개별 Image가 파괴되었는지 확인
                    continue;
                    
                if (i < health)
                {
                    hearts[i].sprite = fullHeart;
                    Color c = hearts[i].color;
                    c.a = 1f;
                    hearts[i].color = c;
                }
                else if (i < FullHealth)
                {
                    hearts[i].sprite = emptyHeart;
                    Color c = hearts[i].color;
                    c.a = 1f;
                    hearts[i].color = c;
                }
                else 
                    continue;
            }
        }
        // 키보드 객체
        var kb = Keyboard.current;
        if (kb == null)
            return;

        // --- [수정된 부분 3] ---
        // WASD 입력 벡터 구성 (입력만 받고 이동은 X)
        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) input.y += 1f;
        if (kb.sKey.isPressed) input.y -= 1f;
        if (kb.aKey.isPressed) input.x -= 1f;
        if (kb.dKey.isPressed) input.x += 1f;
        // -----------------------

        // 일시정지 메뉴
        if (kb.escapeKey.wasPressedThisFrame)
        {
            if (!gamestopscreen.activeSelf)
                GameStop();
            else
                Continue();
        }

        // 대각선 속도 보정
        if (input.sqrMagnitude > 1f) input = input.normalized;

        // --- [수정된 부분 4] ---
        // 입력값을 FixedUpdate에서 사용할 수 있도록 변수에 저장
        movementInput = input;
        // 스페이스바로 대시
        if (kb.spaceKey.wasPressedThisFrame && Time.time - lastDashTime >= dashCooldown)
        {
            // 대시 방향: 입력이 있으면 입력 방향, 없으면 현재 바라보는 방향 기준
            Vector2 dir = movementInput;
            if (dir.sqrMagnitude < 0.01f)
            {
                // 현재 스프라이트로 방향 추정
                if (spriteRenderer.sprite == rightSprite) dir = Vector2.right;
                else if (spriteRenderer.sprite == leftSprite) dir = Vector2.left;
                else if (spriteRenderer.sprite == upSprite) dir = Vector2.up;
                else dir = Vector2.down;
            }
            if (dir.sqrMagnitude > 0.01f)
            {
                dashDirection = dir.normalized;
                isDashing = true;
                dashEndTime = Time.time + dashDuration;
                lastDashTime = Time.time;
            }
        }

        // 대시 종료 처리 (Update에서 체크)
        if (isDashing && Time.time >= dashEndTime)
        {
            isDashing = false;
        }
        
        // ❌ 삭제된 부분: transform.Translate(delta, Space.World);
        // -----------------------

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            if (input.x > 0)
                spriteRenderer.sprite = rightSprite;
            else
                spriteRenderer.sprite = leftSprite;
        }
        else
        {
            if (input.y > 0)
                spriteRenderer.sprite = upSprite;
            else
                spriteRenderer.sprite = downSprite;
        }
    }

    // --- [수정된 부분 5] ---
    // 물리 이동을 위한 FixedUpdate 추가
    void FixedUpdate()
    {
        // Rigidbody를 이용해 이동 (벽에 막힘)
        if (rb != null)
        {
            if (isDashing)
            {
                Vector2 newPosition = rb.position + dashDirection * dashSpeed * Time.fixedDeltaTime;
                Camera currentCam = Camera.main;
                if (currentCam != null)
                {
                    Vector3 vp = currentCam.WorldToViewportPoint(newPosition);
                    vp.x = Mathf.Clamp01(vp.x);
                    vp.y = Mathf.Clamp01(vp.y);
                    newPosition = currentCam.ViewportToWorldPoint(vp);
                }
                rb.MovePosition(newPosition);
            }
            else
            {
                Vector2 newPosition = rb.position + movementInput * speed * Time.fixedDeltaTime;
                
                // 캐릭터 화면에 가두기 (Rigidbody 위치로)
                Camera currentCam = Camera.main;
                if (currentCam != null)
                {
                    Vector3 vp = currentCam.WorldToViewportPoint(newPosition);
                    vp.x = Mathf.Clamp01(vp.x);
                    vp.y = Mathf.Clamp01(vp.y);
                    newPosition = currentCam.ViewportToWorldPoint(vp);
                }
                rb.MovePosition(newPosition);
            }
        }
    }
    // -----------------------

    void TakeDamage(float value)
    {
        health -= value;
        // 데미지 소리 재생
        if (damageClip != null)
        {
            if (audioSource != null)
            {
                audioSource.PlayOneShot(damageClip);
            }
            else
            {
                AudioSource.PlayClipAtPoint(damageClip, transform.position);
            }
        }
        Debug.Log("player의 체력 : " + health);
    }

    IEnumerator DamageOverTime(float damage, float delay)
    {
        while (true)
        {
            TakeDamage(damage);
            yield return new WaitForSeconds(delay);
        }
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (!(coll.CompareTag("Enemy") || coll.CompareTag("Boss")))
            return;

        // 추가: 적 콜라이더를 집합에 추가
        bool added = enemiesTouching.Add(coll);
        // 첫 번째 적이 닿은 경우에만 코루틴 시작
        if (added && enemiesTouching.Count == 1)
        {
            if (damageCoroutine == null)
            {
                damageCoroutine = StartCoroutine(DamageOverTime(1.0f, 1.0f));
            }
        }
    }

    void OnTriggerExit2D(Collider2D coll)
    {
        if (!(coll.CompareTag("Enemy") || coll.CompareTag("Boss")))
            return;

        // 적 콜라이더 제거
        enemiesTouching.Remove(coll);
        // 더 이상 닿아있는 적이 없으면 코루틴 중지
        if (enemiesTouching.Count == 0)
        {
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
                damageCoroutine = null;
            }
        }
    }

    // 추가된 부분(김강현 11/8)
    public void ChangeWeapon(WeaponID newWeapon)
    {
        if (UnarmedScript != null) UnarmedScript.enabled = false;
        if (chairScript != null) chairScript.enabled = false;
        if (ExtinguisherScript != null) ExtinguisherScript.enabled = false;
        if (UmbrellaScript != null) UmbrellaScript.enabled = false;
        if (BookScript != null) BookScript.enabled = false;
        if (LaserScript != null) LaserScript.enabled = false;
        if (FlaskScript != null) FlaskScript.enabled = false;

        if (unarmedVisuals != null) unarmedVisuals.SetActive(false);
        if (chairVisuals != null) chairVisuals.SetActive(false);
        if (ExtinguisherVisuals != null) ExtinguisherVisuals.SetActive(false);
        if (UmbrellaVisuals != null) UmbrellaVisuals.SetActive(false);
        if (BookVisuals != null) BookVisuals.SetActive(false);
        if (LaserVisuals != null) LaserVisuals.SetActive(false);
        if (FlaskVisuals != null) FlaskVisuals.SetActive(false);

        switch (newWeapon)
        {
            case WeaponID.Unarmed:
                if (UnarmedScript != null) UnarmedScript.enabled = true;
                if (unarmedVisuals != null) unarmedVisuals.SetActive(true);
                break;

            case WeaponID.Chair:
                if (chairScript != null) chairScript.enabled = true;
                if (chairVisuals != null) chairVisuals.SetActive(true);
                break;

            case WeaponID.Extinguisher:
                if (ExtinguisherScript != null) ExtinguisherScript.enabled = true;
                if (ExtinguisherVisuals != null) ExtinguisherVisuals.SetActive(true);
                break;
            case WeaponID.Umbrella:
                if (UmbrellaScript != null) UmbrellaScript.enabled = true;
                if (UmbrellaVisuals != null) UmbrellaVisuals.SetActive(true);
                break;
            case WeaponID.Book:
                if (BookScript != null) BookScript.enabled = true;
                if (BookVisuals != null) BookVisuals.SetActive(true);
                break;
            case WeaponID.Laser:
                if (LaserScript != null) LaserScript.enabled = true;
                if (LaserVisuals != null) LaserVisuals.SetActive(true);
                break;
            case WeaponID.Flask:
                if (FlaskScript != null) FlaskScript.enabled = true;
                if (FlaskVisuals != null) FlaskVisuals.SetActive(true);
                break;
        }

        currentWeaponState = newWeapon;
        previousWeaponState = newWeapon;
        UpdateWeaponText();
    }
    //여기까지(김강현 11/8)


    //추가된 부분 11/14 김강현
    
    //최대 체력 증가 함수
    public void IncreaseMaxHealth(float amount)
    {
        FullHealth += amount;
        health = FullHealth; // 체력 회복
        Debug.Log("최대 체력 증가, 현재 체력 : " + FullHealth);
    }

    //데미지 배율 증가 함수
    public void IncreaseDamageMultiplier(float amount)
    {
        damageMultiplier += amount;
        UpdatePowerText();
        Debug.Log("데미지 배율 증가, 현재 데미지 배율 : " + damageMultiplier);
    }
    //여기까지(김강현 11/14)

    public void UpdateWeaponText()
    {
        weaponText.text = $"현재 무기 : {currentWeaponState}";
    }

    public void UpdatePowerText()
    {
        powerText.text = $"공격력 : {damageMultiplier}";
    }
}