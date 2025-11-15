using UnityEngine;
using System.Collections;
using Unity.Mathematics;
using Pathfinding;

public class Enemy : MonoBehaviour
{
    [Header("적 능력치")]
    public int health = 100;
    void Start() 
{
    GameObject player = GameObject.FindGameObjectWithTag("Player");
    GetComponent<AIDestinationSetter>().target = player.transform;
}
    public void TakeDamage(int damage)
    {
        health -= damage;
        // 체력 0 이하면 파괴
        Debug.Log("enemy의 체력 : " + health);
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator KeepTakeDamage(float dealtime, int damage)
    {
        yield return new WaitForSeconds(dealtime);
        if (gameObject != null)
        {
            health -= damage;
            Debug.Log("enemy의 체력 : " + health);
            if (health <= 0)
                Destroy(gameObject);
            
        }
    }
}