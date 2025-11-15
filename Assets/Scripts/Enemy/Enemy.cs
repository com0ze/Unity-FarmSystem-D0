using UnityEngine;
using System.Collections;
using Unity.Mathematics;

public class Enemy : MonoBehaviour
{
    public float speed;
    public float stopDistance;
    private Transform target;
    [Header("적 능력치")]
    [SerializeField] int health, maxHealth = 100;

    [SerializeField] HealthBar healthBar;

    private void Awake()
    {
        healthBar = GetComponentInChildren<HealthBar>();
    }

    private void Start()
    {
        health = maxHealth;
        healthBar.UpdateHealthBar(health, maxHealth);
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }
    private void Update()
    {
        if (Vector2.Distance(transform.position, target.position) > stopDistance)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        healthBar.UpdateHealthBar(health, maxHealth);
        Debug.Log("enemy의 체력 : " + health);

        // 체력 0 이하면 파괴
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