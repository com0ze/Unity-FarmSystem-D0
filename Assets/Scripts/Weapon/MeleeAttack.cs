using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    public float destroyAfterTime = 0.2f; // Prefab 사라지는 시간
    
    private int Curdamage;                 // 데미지
    private float damageMultiplier = 1.0f;

    private PlayerController player;

    public void Initialize(int damageFromWeapon, float multiplierFromPlayer)
    {
        Curdamage = damageFromWeapon;
        damageMultiplier = multiplierFromPlayer;
    }

    void Start()
    {
        Destroy(gameObject, destroyAfterTime);
    }

    // 충돌 감지
    void OnTriggerEnter2D(Collider2D other)
    {
        // 충돌 대상이 Enemy인지 확인
        if (other.CompareTag("Enemy") || other.CompareTag("Boss"))
        {
            Enemy enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                int finalDamage = Mathf.RoundToInt(Curdamage * damageMultiplier);
                enemyScript.TakeDamage(finalDamage);
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.matrix = transform.localToWorldMatrix;

        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            Gizmos.DrawWireCube(boxCollider.offset, boxCollider.size);
        }
        else
        {
            PolygonCollider2D polyCollider = GetComponent<PolygonCollider2D>();
            if (polyCollider != null)
            {
                Vector2[] points = polyCollider.points;
                for (int i = 0; i < points.Length; i++)
                {
                    Gizmos.DrawLine(points[i], points[(i + 1) % points.Length]);
                }
            }
        }
    }
}