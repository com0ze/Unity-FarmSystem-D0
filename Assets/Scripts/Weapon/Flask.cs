using UnityEngine;
using System.Collections;
using Unity.Mathematics;

public class Flask : MonoBehaviour
{
    [Header("플라스크 무기 스탯")]
    public GameObject FlaskPrefab;
    public GameObject hitboxPrefab;
    public GameObject crashedFlaskPrefab;
    public float flaskSpeed = 700f;
    public float attackCooldown = 0.5f;
    public int damage = 1;
    public float DealTime = 0.3f;
    private float lastAttackTime;
    private PlayerController player;
    private float power = 1.5f;

    // ★ 추가된 부분: 사운드 2종류
    [Header("플라스크 사운드")]
    public AudioClip throwSound;      // 던질 때 소리
    public AudioClip crashSound;      // 깨질 때 소리
    public AudioSource audioSource;   // Player 오디오 재사용

    void Awake()
    {
        player = GetComponent<PlayerController>();

        // ★ 추가된 부분: Player의 AudioSource 가져오기
        if (player != null)
        {
            audioSource = player.audioSource;
        }
    }

    void Update()
    {
        power = 1.5f;

        if (Time.timeSinceLevelLoad - lastAttackTime < attackCooldown && lastAttackTime != 0)
            return;

        Vector2 attackDirection = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            attackDirection = Vector2.up;

        if (Input.GetKeyDown(KeyCode.DownArrow))
            attackDirection = Vector2.down;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            attackDirection = Vector2.left;

        if (Input.GetKeyDown(KeyCode.RightArrow))
            attackDirection = Vector2.right;          

        // 공격 방향에 따라 파워 변동
        if (attackDirection != Vector2.zero && (attackDirection == Vector2.left || attackDirection == Vector2.right))
        {
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformThrow(attackDirection, power);
        }
        if (attackDirection != Vector2.zero && (attackDirection == Vector2.up))
        {
            power = 1.5f;
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformThrow(attackDirection, power);
        }
        if (attackDirection != Vector2.zero && (attackDirection == Vector2.down))
        {
            power = 1.6f;
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformThrow(attackDirection, power);
        }
    }

    public void PerformThrow(Vector2 attackDirection, float Power)
    {
        // ★ 추가된 부분: 던질 때 사운드 재생
        if (throwSound != null && audioSource != null)
            audioSource.PlayOneShot(throwSound);

        GameObject flask = Instantiate(FlaskPrefab, transform.position, quaternion.identity);
        flask.GetComponent<Rigidbody2D>().AddForce((attackDirection + (Vector2.up * Power)) * flaskSpeed);
        StartCoroutine(AutoCrashAfterTime(flask, 0.5f));
    }

    IEnumerator AutoCrashAfterTime(GameObject flaskToDestroy, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (flaskToDestroy != null)
        {
            Crash(flaskToDestroy);
        }
    }

    public void Crash(GameObject flaskDestroy)
    {
        // ★ 추가된 부분: 깨질 때 사운드 재생
        if (crashSound != null && audioSource != null)
            audioSource.PlayOneShot(crashSound);

        GameObject crahsedSprite = Instantiate(crashedFlaskPrefab, flaskDestroy.transform.position, quaternion.identity);
        Destroy(crahsedSprite, 1.0f);

        GameObject hitboxGO = Instantiate(hitboxPrefab, flaskDestroy.transform.position, quaternion.identity);
        RangeKeepAttack hitboxScript = hitboxGO.GetComponent<RangeKeepAttack>();

        if (hitboxScript != null)
        {
            hitboxScript.Initialize(damage, DealTime, player.damageMultiplier);
        }
        else
        {
            Debug.LogError(hitboxPrefab.name + " 프리팹에 알맞는 스크립트가 없습니다!");
        }

        Destroy(hitboxGO, 1.0f);
        Destroy(flaskDestroy);
    }
}
