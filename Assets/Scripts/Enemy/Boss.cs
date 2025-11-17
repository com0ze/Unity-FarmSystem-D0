using UnityEngine;

public class Boss : MonoBehaviour
{
    [Header("돌진 설정")]
    public float dashSpeed = 15f;
    public float dashCooldown = 3f;
    public float dashDuration = 0.3f;
    [Header("맵 경계")]
    [Tooltip("화면 밖으로 나가지 않도록 뷰포트 여유 마진(0~0.5)\n0이면 정확한 뷰포트 경계, 0.05 권장")] 
    public float viewportMargin = 0.05f;
    private float lastDashTime = 0f;
    private bool isDashing = false;
    private Vector2 dashDirection;
    private float dashEndTime;

    private Enemy enemy;
    private Transform player;
    private Rigidbody2D rb;
    private Pathfinding.AIPath aiPath;
    private EnemyDashSpriteSwitcher dashSpriteSwitcher;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemy = GetComponent<Enemy>();
        rb = GetComponent<Rigidbody2D>();
        // Rigidbody2D가 없으면 자동으로 추가 (대시를 위해 필요)
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.angularDamping = 0f;
            rb.freezeRotation = true;
        }
        aiPath = GetComponent<Pathfinding.AIPath>();
        dashSpriteSwitcher = GetComponent<EnemyDashSpriteSwitcher>();
        if (enemy != null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
        lastDashTime = Time.time; // 시작 후 5초 뒤 첫 대시
    }

    // Update is called once per frame
    void Update()
    {
        // 돌진 중이면 물리 이동
        if (isDashing)
        {
            if (Time.time < dashEndTime)
            {
                if (rb != null)
                    rb.linearVelocity = dashDirection * dashSpeed;
            }
            else
            {
                isDashing = false;
                if (rb != null)
                    rb.linearVelocity = Vector2.zero;
                if (aiPath != null)
                    aiPath.canMove = true;
                dashSpriteSwitcher?.StopDashSprite();
            }
            return;
        }

        // 5초 간격 자동 돌진 (시작 후 5초 뒤 첫 대시)
        if (player != null && Time.time - lastDashTime >= 5f)
        {
            // 기본 목표 (플레이어 방향)
            Vector2 intendedDir = (player.position - transform.position).normalized;
            float dashDistance = dashSpeed * dashDuration;

            // 목표 위치 계산
            Vector2 intendedEnd = (Vector2)transform.position + intendedDir * dashDistance;

            // 카메라 뷰포트로 변환하여 클램프
            Camera cam = Camera.main;
            if (cam != null)
            {
                Vector3 vp = cam.WorldToViewportPoint(intendedEnd);
                vp.x = Mathf.Clamp(vp.x, viewportMargin, 1f - viewportMargin);
                vp.y = Mathf.Clamp(vp.y, viewportMargin, 1f - viewportMargin);
                Vector3 clampedWorld = cam.ViewportToWorldPoint(vp);
                Vector2 newDir = ((Vector2)clampedWorld - (Vector2)transform.position);
                float newDist = newDir.magnitude;
                if (newDist > 0.01f)
                {
                    dashDirection = newDir.normalized;
                    // 대시 지속시간을 목표까지 도달하도록 조정
                    float adjustedDuration = Mathf.Min(dashDuration, newDist / dashSpeed);
                    isDashing = true;
                    if (aiPath != null)
                        aiPath.canMove = false;
                    dashSpriteSwitcher?.StartDashSprite();
                    dashEndTime = Time.time + adjustedDuration;
                    lastDashTime = Time.time;
                }
                else
                {
                    // 이동할 여지가 거의 없으면 대시를 취소하고 다음 주기까지 대기
                    lastDashTime = Time.time;
                }
            }
            else
            {
                // 카메라가 없으면 기존 방식으로 대시
                dashDirection = intendedDir;
                isDashing = true;
                if (aiPath != null)
                    aiPath.canMove = false;
                dashSpriteSwitcher?.StartDashSprite();
                dashEndTime = Time.time + dashDuration;
                lastDashTime = Time.time;
            }
        }
    }
}
