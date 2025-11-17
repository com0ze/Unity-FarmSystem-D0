using UnityEngine;
using System.Collections.Generic;
using Unity.Mathematics;

public class Laser : MonoBehaviour
{
    [Header("레이저 무기 스탯")]
    public GameObject LaserPrefab;
    public GameObject hitboxPrefab;
    public float attackCooldown = 0.5f;
    public int damage = 1;
    public float DealTime = 0.1f;

    private float lastAttackTime;
    private PlayerController player;
    private Dictionary<Vector2, Quaternion> visualRotations;

    // ★ 추가된 부분: 레이저 사운드 변수
    [Header("레이저 공격 사운드")]
    public AudioClip attackClip;      // 발사 사운드
    public AudioSource audioSource;   // Player 오디오 재사용

    void Awake()
    {
        player = GetComponent<PlayerController>();
        InitializeRotations();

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

    private void InitializeRotations()
    {
        visualRotations = new Dictionary<Vector2, Quaternion>();
        visualRotations.Add(Vector2.down, Quaternion.Euler(0f, 0f, -90f));
        visualRotations.Add(Vector2.up, Quaternion.Euler(0f, 0f, 90f));
        visualRotations.Add(Vector2.left, Quaternion.Euler(0f, 0f, 180f));
        visualRotations.Add(Vector2.right, Quaternion.Euler(0f, 0f, 0f));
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
            RotateLaserVisuals(attackDirection);
            PerformShoot(attackDirection);
        }
    }

    private void RotateLaserVisuals(Vector2 direction)
    {
        if (visualRotations.ContainsKey(direction))
        {
            player.LaserVisuals.transform.localRotation = visualRotations[direction];
        }
    }

    public void PerformShoot(Vector2 attackDirection)
    {
        // ★ 추가된 부분: 레이저 발사 사운드 재생
        if (attackClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackClip);
        }

        player.LaserVisuals.gameObject.SetActive(true);

        GameObject laser = Instantiate(LaserPrefab);
        laser.transform.SetParent(player.LaserVisuals.transform);
        
        Vector3 worldOffset = new Vector3(attackDirection.x * 2.0f, attackDirection.y * 2.0f, 0);
        laser.transform.position = player.LaserVisuals.transform.position + worldOffset;
        laser.transform.localRotation = Quaternion.identity; 

        GameObject hitboxGO = Instantiate(hitboxPrefab, laser.transform.position, quaternion.identity);
        hitboxGO.transform.SetParent(laser.transform);
        hitboxGO.transform.localRotation = Quaternion.identity;
        hitboxGO.transform.localScale = Vector3.one;

        RangeKeepAttack hitboxScript = hitboxGO.GetComponent<RangeKeepAttack>();

        if (hitboxScript != null)
        {
            hitboxScript.Initialize(damage, DealTime, player.damageMultiplier);
        }
        else
        {
            Debug.LogError(hitboxPrefab.name + " 프리팹에 RangedAttack.cs 스크립트가 없습니다!");
        }

        Destroy(laser, 2.0f);
    }
}
