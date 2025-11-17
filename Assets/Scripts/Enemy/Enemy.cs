using UnityEngine;
using System.Collections;
using Unity.Mathematics;
using Pathfinding;

public class Enemy : MonoBehaviour
{
    [Header("적 능력치")]
    [SerializeField] int health, maxHealth = 100;
    [SerializeField] HealthBar healthBar;
    
    private Transform player;
    private AIPath aiPath;
    private SpriteRenderer spriteRenderer;
    private bool canMove = false;

    // ★ 추가됨: 적 피격 사운드
    [Header("피격 사운드")]
    public AudioClip hitSound;          // 맞을 때 사운드
    private AudioSource audioSource;    // 적 오디오 소스

    private void Awake()
    {
        healthBar = GetComponentInChildren<HealthBar>();

        // ★ 추가됨: AudioSource 준비
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
    }

    void Start() 
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            GetComponent<AIDestinationSetter>().target = player;
        }
        
        aiPath = GetComponent<AIPath>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // 3초 후에 움직이기 시작
        if (aiPath != null)
        {
            aiPath.canMove = false;
            StartCoroutine(EnableMovementAfterDelay(3f));
        }

        health = maxHealth;
        healthBar.UpdateHealthBar(health, maxHealth);
    }

    IEnumerator EnableMovementAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (aiPath != null)
        {
            aiPath.canMove = true;
            canMove = true;
        }
    }

    void Update()
    {
        if (canMove && player != null && spriteRenderer != null)
        {
            if (player.position.x < transform.position.x)
                spriteRenderer.flipX = false;
            else
                spriteRenderer.flipX = true;
        }
    }

    public void TakeDamage(int damage)
    {
        // ★ 추가됨: 피격 사운드 재생
        if (hitSound != null && audioSource != null)
            audioSource.PlayOneShot(hitSound);

        health -= damage;
        healthBar.UpdateHealthBar(health, maxHealth);
        Debug.Log("enemy의 체력 : " + health);

        if (health <= 0)
            Destroy(gameObject);
    }

    public IEnumerator KeepTakeDamage(float dealtime, int damage)
    {
        yield return new WaitForSeconds(dealtime);

        if (gameObject != null)
        {
            // ★ 추가됨: 지속 데미지에도 사운드
            if (hitSound != null && audioSource != null)
                audioSource.PlayOneShot(hitSound);

            health -= damage;
            healthBar.UpdateHealthBar(health, maxHealth);
            Debug.Log("enemy의 체력 : " + health);

            if (health <= 0)
                Destroy(gameObject);
        }
    }
}
