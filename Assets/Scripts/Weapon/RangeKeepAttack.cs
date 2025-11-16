using UnityEngine;

public class RangeKeepAttack : MonoBehaviour
{
    private int Curdamage;
    private  float damageMultiplier = 1.0f;
    private float DealTime;

    public void Initialize(int damageFromWeapon, float dealtime, float multiplierFromPlayer)
    {
        Curdamage = damageFromWeapon;
        DealTime = dealtime;
        damageMultiplier = multiplierFromPlayer;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other == null || !other.CompareTag("Enemy"))
            return;

        Enemy enemyScript = other.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            int finalDamage = Mathf.RoundToInt(Curdamage * damageMultiplier);
            StartCoroutine(enemyScript.KeepTakeDamage(DealTime, finalDamage));
        }
    }
}