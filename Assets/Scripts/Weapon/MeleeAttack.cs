using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    public float destroyAfterTime = 0.2f; // Prefab 사라지는 시간
    private Enemy enemyScript;
    private int damage = 1;                 // 데미지

    public void Initialize(int damageFromWeapon)
    {
        this.damage = damageFromWeapon;
    }

    void Start()
    {
        Destroy(gameObject, destroyAfterTime);
    }

    // 충돌 감지
    void OnTriggerEnter2D(Collider2D other)
    {
        // 충돌 대상이 Enemy인지 확인
        if (other.CompareTag("Enemy"))
        {
            enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage);
            }
        }
    }
}