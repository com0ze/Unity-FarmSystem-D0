using System;
using UnityEngine;

public class RangeSuddenAttack : MonoBehaviour
{
    private int Curdamage;
    private float damageMultiplier = 1.0f;

    public void Initialize(int damageFromWeapon, float multiplierFromPlayer)
    {
        Curdamage = damageFromWeapon;
        damageMultiplier = multiplierFromPlayer;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") || other.CompareTag("Boss"))
        {
            Enemy enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                int finalDamage = Mathf.RoundToInt(Curdamage * damageMultiplier);
                enemyScript.TakeDamage(finalDamage);
                GameObject projectile = transform.parent.gameObject; 
                Destroy(projectile);
            }
        }
    }
}