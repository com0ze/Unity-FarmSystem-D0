using UnityEngine;
using System.Collections;
using Unity.Mathematics;
using Pathfinding;

public class Enemy : MonoBehaviour
{
    [Header("적 능력치")]
    [SerializeField] int health, maxHealth = 100;
    [SerializeField] HealthBar healthBar;

    private void Awake()
    {
        healthBar = GetComponentInChildren<HealthBar>();
    }

    void Start() 
    {
        health = maxHealth;
        healthBar.UpdateHealthBar(health, maxHealth);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        GetComponent<AIDestinationSetter>().target = player.transform;
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        healthBar.UpdateHealthBar(health, maxHealth);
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