using UnityEngine;
using Unity.Mathematics;

public class Book : MonoBehaviour
{
    [Header("책 무기 스탯")]
    public GameObject BookPrefab; 
    public GameObject hitboxPrefab;
    public float bookSpeed = 100f;
    public float attackCooldown = 0.5f;
    public int damage = 1;

    // ★ 추가된 부분: 공격 사운드
    [Header("책 공격 사운드")]
    public AudioClip attackClip;      // 공격할 때 나는 사운드
    public AudioSource audioSource;   // Player의 AudioSource를 재사용

    private float lastAttackTime; 
    private PlayerController player;

    void Awake()
    {
        player = GetComponent<PlayerController>();

        // ★ 추가된 부분: Player의 AudioSource 가져오기
        if (player != null)
        {
            audioSource = player.audioSource;
        }
    }

    void OnEnable()
    {
        lastAttackTime = Time.time;
    }
    
    void Update()
    {
        if (Time.time < lastAttackTime + attackCooldown)
        {
            return;
        }

        Vector2 attackDirection = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            attackDirection = Vector2.up;
        if (Input.GetKeyDown(KeyCode.DownArrow))
            attackDirection = Vector2.down; 
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            attackDirection = Vector2.left;
        if (Input.GetKeyDown(KeyCode.RightArrow))
            attackDirection = Vector2.right;

        if (attackDirection != Vector2.zero)
        {
            lastAttackTime = Time.time;
            PerformShoot(attackDirection);
        }
    }

    public void PerformShoot(Vector2 attackDirection)
    {
        // ★ 추가된 부분: 공격 사운드 재생
        if (attackClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackClip);
        }

        GameObject book = Instantiate(BookPrefab);
        book.transform.position = player.transform.position;
        book.GetComponent<Rigidbody2D>().AddForce(attackDirection * bookSpeed);

        GameObject hitboxGO = Instantiate(hitboxPrefab, book.transform.position, quaternion.identity);
        hitboxGO.transform.SetParent(book.transform);

        RangeSuddenAttack hitboxScript = hitboxGO.GetComponent<RangeSuddenAttack>();

        if (hitboxScript != null)
        {
            hitboxScript.Initialize(damage, player.damageMultiplier);

        }
        else
        {
            Debug.LogError(hitboxPrefab.name + " 프리팹에 RangedAttack.cs 스크립트가 없습니다!");
        }
        
        Destroy(book, 2.0f);
    }
}
