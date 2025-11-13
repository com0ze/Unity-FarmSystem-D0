using UnityEngine;

public class RangeKeepAttack : MonoBehaviour
{
    private int Curdamage; 
    private float DealTime;
    private Enemy enemyScript;
    public void Initialize(int damageFromWeapon, float dealtime)
    {
        Curdamage = damageFromWeapon;
        DealTime = dealtime;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemyScript = other.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                StartCoroutine(enemyScript.KeepTakeDamage(DealTime, Curdamage));
            }
        }
    }
}