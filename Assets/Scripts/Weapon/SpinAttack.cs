using UnityEngine;
using System.Collections.Generic;

public class SpinAttack : MonoBehaviour
{
    [Header("공격 설정")]
    public float hitCooldown = 0.5f; // 데미지 틱 : 0.5초

    private int Curdamage = 1;
    private float damageMultiplier = 1.0f;

    private Dictionary<Collider2D, float> hitEnemies = new Dictionary<Collider2D, float>();

    
    public void Initialize(int damageFromWeapon, float multiplierFromPlayer)
    {
        Curdamage = damageFromWeapon;
        damageMultiplier = multiplierFromPlayer;
    }

    void OnEnable()
    {
        hitEnemies.Clear();
    }

    public void ResetHitEnemies()
    {
        hitEnemies.Clear();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy"))
        {
            return; 
        }

        if (hitEnemies.ContainsKey(other))
        {
            if (Time.time < hitEnemies[other] + hitCooldown)
            {
                return;
            }
        }

        Enemy enemyScript = other.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            int finalDamage = Mathf.RoundToInt(Curdamage * damageMultiplier);
            enemyScript.TakeDamage(finalDamage);
        }

        hitEnemies[other] = Time.time;
    }
}