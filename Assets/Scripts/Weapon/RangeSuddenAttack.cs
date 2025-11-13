using UnityEngine;

public class RangeSuddenAttack : MonoBehaviour
{
    private int Curdamage; 
    private Enemy enemyScript;
    public void Initialize(int damageFromWeapon)
    {
        this.Curdamage = damageFromWeapon;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(Curdamage);
<<<<<<< Updated upstream
<<<<<<< Updated upstream
=======
                GameObject projectile = transform.parent.gameObject; 
                Destroy(projectile);
>>>>>>> Stashed changes
=======
                GameObject projectile = transform.parent.gameObject; 
                Destroy(projectile);
>>>>>>> Stashed changes
            }
        }
    }
}