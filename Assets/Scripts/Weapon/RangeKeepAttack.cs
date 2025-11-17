using System.Collections.Generic;
using UnityEngine;

public class RangeKeepAttack : MonoBehaviour
{
    private float Curdamage;
    private float damageMultiplier = 1.0f;
    private float DealTime;

    // 각 적(Enemy)별 마지막 데미지 시간을 저장하여 범위 내 모든 적이 개별 타이머로 지속딜을 받게 함
    private Dictionary<Enemy, float> lastDealTimes = new Dictionary<Enemy, float>();

    public void Initialize(int damageFromWeapon, float dealtime, float multiplierFromPlayer)
    {
        Curdamage = damageFromWeapon;
        DealTime = dealtime;
        damageMultiplier = multiplierFromPlayer;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other == null)
            return;

        // 적 또는 보스 태그인지 확인
        if (!other.CompareTag("Enemy") && !other.CompareTag("Boss"))
            return;

        Enemy enemyScript = other.GetComponent<Enemy>();
        if (enemyScript == null)
            return;

        float lastTime;
        bool hasLast = lastDealTimes.TryGetValue(enemyScript, out lastTime);

        if (hasLast && Time.time - lastTime < DealTime)
            return;

        int finalDamage = Mathf.RoundToInt(Curdamage * damageMultiplier);
        StartCoroutine(enemyScript.KeepTakeDamage(DealTime, finalDamage));

        // 마지막 데미지 시간 갱신
        lastDealTimes[enemyScript] = Time.time;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other == null)
            return;

        if (!other.CompareTag("Enemy") && !other.CompareTag("Boss"))
            return;

        Enemy enemyScript = other.GetComponent<Enemy>();
        if (enemyScript != null && lastDealTimes.ContainsKey(enemyScript))
        {
            lastDealTimes.Remove(enemyScript);
        }
    }
}