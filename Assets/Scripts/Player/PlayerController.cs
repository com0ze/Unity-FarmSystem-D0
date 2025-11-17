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
    public float FullHealth = 10.0f; // 최대 체력

    public Image[] hearts = {};
    public Sprite fullHeart;
    public Sprite emptyHeart;
    public float speed = 2f;

    // 추가된 부분 11/14 김강현
    public float damageMultiplier = 1.0f; // 데미지 배율

    //추가된 부분 (김강현 11/8)
    [Header("무기 상태 ")]
    public WeaponID currentWeaponState = WeaponID.Unarmed;
    private WeaponID previousWeaponState;
    private SpriteRenderer spriteRenderer;
    private Coroutine damageCoroutine;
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
    private Rigidbody2D rb;
    private Vector2 movementInput;

    // ★ 추가됨 : 플레이어 사망 여부
    private bool isDead = false;


    void Awake()
    {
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

        rb = GetComponent<Rigidbody2D>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }
        }
    }


    void Start()
    {
        previousWeaponState = currentWeaponState;
        ChangeWeapon(currentWeaponState);
        UpdateWeaponText();
        UpdatePowerText();
    }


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

    public void KillGame()
    {
        Application.Quit();
    }


    void Update()
    {
        if (isDead) return; // ★ 추가됨 : 죽었으면 조작 차단

        if (hearts != null && hearts.Length > 0)
        {
            for (int i = 0; i < hearts.Length; i++)
            {
                if (hearts[i] == null) continue;
                    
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
            }
        }

        var kb = Keyboard.current;
        if (kb == null)
            return;

        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) input.y += 1f;
        if (kb.sKey.isPressed) input.y -= 1f;
        if (kb.aKey.isPressed) input.x -= 1f;
        if (kb.dKey.isPressed) input.x += 1f;

        if (kb.escapeKey.wasPressedThisFrame)
        {
            if (!gamestopscreen.activeSelf)
                GameStop();
            else
                Continue();
        }

        if (input.sqrMagnitude > 1f) input = input.normalized;

        movementInput = input;
        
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


    void FixedUpdate()
    {
        if (isDead) return;

        if (rb != null)
        {
            Vector2 newPosition = rb.position + movementInput * speed * Time.fixedDeltaTime;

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


    // ★★★ 수정된 TakeDamage() 핵심 ★★★
    void TakeDamage(float value)
    {
        if (isDead) return;  // ★ 추가됨 : 이미 죽었으면 무시

        health -= value;

        // ★ 중복 재생 제거 + 사운드 안전하게 재생
        if (damageClip != null && audioSource != null)
            audioSource.PlayOneShot(damageClip);

        Debug.Log("player의 체력 : " + health);

        // ★ 사망 처리
        if (health <= 0 && !isDead)
        {
            isDead = true;

            // 모든 데미지 코루틴 종료
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
                damageCoroutine = null;
            }

            // 모든 사운드 종료
            if (audioSource != null)
                audioSource.Stop();

            Debug.Log("플레이어 사망");
        }
    }


    IEnumerator DamageOverTime(float damage, float delay)
    {
        while (!isDead) // ★ 추가됨
        {
            TakeDamage(damage);
            yield return new WaitForSeconds(delay);
        }
    }


    void OnTriggerEnter2D(Collider2D coll)
    {
        if (isDead) return; // ★ 추가됨

        if (!(coll.CompareTag("Enemy") || coll.CompareTag("Boss")))
            return;

        bool added = enemiesTouching.Add(coll);

        if (added && enemiesTouching.Count == 1)
        {
            if (damageCoroutine == null)
                damageCoroutine = StartCoroutine(DamageOverTime(1.0f, 1.0f));
        }
    }


    void OnTriggerExit2D(Collider2D coll)
    {
        if (!(coll.CompareTag("Enemy") || coll.CompareTag("Boss")))
            return;

        enemiesTouching.Remove(coll);

        if (enemiesTouching.Count == 0)
        {
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
                damageCoroutine = null;
            }
        }
    }


    // 무기 교체 로직 (그대로 유지)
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


    public void IncreaseMaxHealth(float amount)
    {
        FullHealth += amount;
        health = FullHealth;
        Debug.Log("최대 체력 증가, 현재 체력 : " + FullHealth);
    }

    public void IncreaseDamageMultiplier(float amount)
    {
        damageMultiplier += amount;
        UpdatePowerText();
        Debug.Log("데미지 배율 증가, 현재 데미지 배율 : " + damageMultiplier);
    }

    public void UpdateWeaponText()
    {
        weaponText.text = $"현재 무기 : {currentWeaponState}";
    }

    public void UpdatePowerText()
    {
        powerText.text = $"공격력 : {damageMultiplier}";
    }
}
