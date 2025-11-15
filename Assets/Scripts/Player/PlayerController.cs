using System.Collections;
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

        // WASD 입력 벡터 구성
        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) input.y += 1f;
        if (kb.sKey.isPressed) input.y -= 1f;
        if (kb.aKey.isPressed) input.x -= 1f;
        if (kb.dKey.isPressed) input.x += 1f;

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

        // 이동 (월드 기준)
        Vector3 delta = new Vector3(input.x, input.y, 0f) * speed * Time.deltaTime;
        transform.Translate(delta, Space.World);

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

        // 캐릭터 화면에 가두기
        Camera currentCam = Camera.main;
        Vector3 vp = currentCam.WorldToViewportPoint(transform.position);
        vp.x = Mathf.Clamp01(vp.x);
        vp.y = Mathf.Clamp01(vp.y);
        transform.position = currentCam.ViewportToWorldPoint(vp);
    }

    void TakeDamage(float value)
    {
        health -= value;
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

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Enemy"))
        {
            if (damageCoroutine == null)
            {
                damageCoroutine = StartCoroutine(DamageOverTime(1.0f, 1.0f));
            }
        }
    }

    void OnCollisionExit2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Enemy"))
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