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
        if ((other == null || !other.CompareTag("Enemy")) && (other == null || !other.CompareTag("Boss")))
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
            hitEnemies[other] = Time.time;
        }
    }

    void Update()
    {
        List<Collider2D> keysToRemove = new List<Collider2D>();
        foreach (var key in hitEnemies.Keys)
        {
            if (key == null)
            {
                keysToRemove.Add(key);
            }
        }
        foreach (var key in keysToRemove)
        {
            hitEnemies.Remove(key);
        }
    }
}