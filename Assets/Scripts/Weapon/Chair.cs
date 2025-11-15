using UnityEngine;
using UnityEngine.InputSystem;

public class Chair : MonoBehaviour
{
    [Header("의자 무기 스탯")]
    public GameObject hitboxPrefab; // 부채꼴 모양 프리팹
    public int damage = 1;
    public float attackCooldown = 0.8f;


    private float lastAttackTime;
    private PlayerController player; // 플레이어 정보 (위치 등)

    void Awake()
    {
        player = GetComponent<PlayerController>();

    }

void Update()
    {
        var kb = Keyboard.current;
        if (kb == null)
            return;

        //쿨다운 체크
        if (Time.timeSinceLevelLoad - lastAttackTime < attackCooldown && lastAttackTime != 0)
        {
            return;
        }

        Vector2 attackDirection = Vector2.zero;

        if (kb.upArrowKey.wasPressedThisFrame) 
            attackDirection = Vector2.up;
        else if (kb.downArrowKey.wasPressedThisFrame)
            attackDirection = Vector2.down;
        else if (kb.leftArrowKey.wasPressedThisFrame)
            attackDirection = Vector2.left;
        else if (kb.rightArrowKey.wasPressedThisFrame)
            attackDirection = Vector2.right;


        if (attackDirection != Vector2.zero)
        {
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformAttack(attackDirection);
        }
    }
    void PerformAttack(Vector2 attackDirection)
    {
        Quaternion attackRotation = Quaternion.FromToRotation(Vector3.up, attackDirection);

        GameObject hitboxGO = Instantiate(hitboxPrefab, player.transform.position, attackRotation);

        MeleeAttack hitboxScript = hitboxGO.GetComponent<MeleeAttack>();

        if (hitboxScript != null)
        {
            hitboxScript.Initialize(this.damage, player.damageMultiplier);
        }
        else
        {
            Debug.LogError(hitboxPrefab.name + " 프리팹에 MeleeAttack.cs 스크립트가 없음");
        }
    }
}