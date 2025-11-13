using UnityEngine;
using System.Collections.Generic;
public class Laser : MonoBehaviour
{
    [Header("레이저 무기 스탯")]
    public GameObject LaserPrefab;
    public GameObject hitboxPrefab;
    public float attackCooldown = 0.5f;
    public int damage = 1;

    private float lastAttackTime;
    private PlayerController player;
    private Dictionary<Vector2, Quaternion> visualRotations;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        InitializeRotations();
    }

    private void InitializeRotations()
    {
        visualRotations = new Dictionary<Vector2, Quaternion>();
        visualRotations.Add(Vector2.down, Quaternion.Euler(0f, 0f, -90f));
        visualRotations.Add(Vector2.up, Quaternion.Euler(0f, 0f, 90f));
        visualRotations.Add(Vector2.left, Quaternion.Euler(0f, 0f, 180f));
        visualRotations.Add(Vector2.right, Quaternion.Euler(0f, 0f, 0f));
    }

    void Update()
    {
        if (Time.time < lastAttackTime + attackCooldown)
        {
            return;
        }

        Vector2 attackDirection = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.UpArrow))
            attackDirection = Vector2.up;
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            attackDirection = Vector2.down;
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            attackDirection = Vector2.left;
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            attackDirection = Vector2.right;

        if (attackDirection != Vector2.zero)
        {
            lastAttackTime = Time.time;
            RotateLaserVisuals(attackDirection);
            PerformShoot(attackDirection);
        }
    }

    private void RotateLaserVisuals(Vector2 direction)
    {
        if (visualRotations.ContainsKey(direction))
        {
            player.LaserVisuals.transform.localRotation = visualRotations[direction];
        }
    }

    public void PerformShoot(Vector2 attackDirection)
    {
        GameObject laser = Instantiate(LaserPrefab);
        laser.transform.SetParent(player.LaserVisuals.transform);
        GameObject hitboxGO = Instantiate(hitboxPrefab);
        hitboxGO.transform.position = player.transform.position;
        RangedAttack hitboxScript = hitboxGO.GetComponent<RangedAttack>();

        if (hitboxScript != null)
        {
            hitboxScript.Initialize(this.damage);
        }
        else
        {
            Debug.LogError(hitboxPrefab.name + " 프리팹에 RangedAttack.cs 스크립트가 없습니다!");
        }

        Vector3 worldOffset = new Vector3(attackDirection.x * 2.0f, attackDirection.y * 2.0f, 0);
        laser.transform.position = player.LaserVisuals.transform.position + worldOffset;
        laser.transform.localRotation = Quaternion.identity; 

        Destroy(laser, 2.0f);
        Destroy(hitboxGO, 2.2f);
    }
}