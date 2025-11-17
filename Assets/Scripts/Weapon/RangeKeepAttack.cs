using UnityEngine;

public class RangeKeepAttack : MonoBehaviour
{
    private float Curdamage;
    private  float damageMultiplier = 1.0f;
    private float DealTime;
    private float lastDealTime = 0f;

    public void Initialize(int damageFromWeapon, float dealtime, float multiplierFromPlayer)
    {
        Curdamage = damageFromWeapon;
        DealTime = dealtime;
        damageMultiplier = multiplierFromPlayer;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if ((other == null || !other.CompareTag("Enemy")) && (other == null || !other.CompareTag("Boss")))
            return;

        if (Time.time - lastDealTime < DealTime)
            return;

        Enemy enemyScript = other.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            int finalDamage = Mathf.RoundToInt(Curdamage * damageMultiplier);
            StartCoroutine(enemyScript.KeepTakeDamage(DealTime, finalDamage));
            lastDealTime = Time.time;
        }
    }
}