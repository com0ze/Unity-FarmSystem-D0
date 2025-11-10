using UnityEngine;

public class Chair : MonoBehaviour
{
    [Header("의자 무기 스탯")]
    public GameObject hitboxPrefab; // 부채꼴 모양 프리팹
    public int damage = 1;
    public float attackCooldown = 0.8f;


    private float lastAttackTime;
    private PlayerController player; // 플레이어 정보 (위치 등)

    void Awake()
    {
        // 이 스크립트가 붙어있는 Player 오브젝트의 PlayerController를 가져옴
        player = GetComponent<PlayerController>();

        // PlayerController가 이 스크립트를 비활성화 상태로 시작시킬 수 있으므로
        // Awake에서 설정하는 것이 안전합니다.
    }

    // [중요]
    // 이 스크립트는 PlayerController에 의해 '활성화(enabled = true)'될 때만
    // Update 함수가 매 프레임 실행됩니다.
    // '비활성화(enabled = false)'되면 Update가 멈춥니다.
    void Update()
    {
        // 1. 쿨다운 체크
        if (Time.time < lastAttackTime + attackCooldown)
        {
            return; // 쿨다운 중이면 아무것도 안 함
        }

        // 2. '한 번 누르기(GetKeyDown)' 입력 감지
        Vector2 attackDirection = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            attackDirection = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            attackDirection = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            attackDirection = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            attackDirection = Vector2.right;

        // 3. 공격 실행
        if (attackDirection != Vector2.zero) // 방향키 입력이 있었다면
        {
            // 마지막 공격 시간을 지금 시간으로 갱신
            lastAttackTime = Time.time;
            // 공격 실행
            PerformAttack(attackDirection);
        }
    }

    /// <summary>
    /// 실제 공격(히트박스 생성)을 수행하는 함수
    /// </summary>
    /// <param name="attackDirection">공격할 방향 (Vector2)</param>
    void PerformAttack(Vector2 attackDirection)
    {
        Quaternion attackRotation = Quaternion.FromToRotation(Vector3.up, attackDirection);

        GameObject hitboxGO = Instantiate(hitboxPrefab, player.transform.position, attackRotation);

        MeleeAttack hitboxScript = hitboxGO.GetComponent<MeleeAttack>();

        if (hitboxScript != null)
        {
            hitboxScript.Initialize(this.damage);
        }
        else
        {
            Debug.LogError(hitboxPrefab.name + " 프리팹에 MeleeAttack.cs 스크립트가 없습니다!");
        }
    }
}