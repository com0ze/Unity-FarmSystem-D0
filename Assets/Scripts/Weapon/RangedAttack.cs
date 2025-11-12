using UnityEngine;

public class RangedAttack : MonoBehaviour
{
    private int damage = 1; 

    public void Initialize(int damageFromWeapon)
    {
        this.damage = damageFromWeapon;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage);
            }
        }
    }
}