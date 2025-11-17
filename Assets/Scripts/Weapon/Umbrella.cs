using UnityEngine;

public class Umbrella : MonoBehaviour
{
    [Header("우산 무기 스탯")]
    public GameObject hitboxPrefab;
    public int damage = 1;
    public float attackCooldown = 0.8f;


    private float lastAttackTime;
    private PlayerController player;
    [SerializeField] private Animator umbrellaAnimator;
    private const string ATTACK_TRIGGER_Up = "UmbrellaAttackUp";
    private const string ATTACK_TRIGGER_Down = "UmbrellaAttackDown";
    private const string ATTACK_TRIGGER_Right = "UmbrellaAttack";
    private const string ATTACK_TRIGGER_Left = "UmbrellaAttackLeft";

    void Awake()
    {
        player = GetComponent<PlayerController>();

    }

    void Update()
    {
        //쿨다운 체크
        if (Time.timeSinceLevelLoad - lastAttackTime < attackCooldown && lastAttackTime != 0)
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

        if (attackDirection == Vector2.up)
        {
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformAttack(attackDirection);
            umbrellaAnimator.SetTrigger(ATTACK_TRIGGER_Up);
        }
        if (attackDirection == Vector2.down)
        {
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformAttack(attackDirection);
            umbrellaAnimator.SetTrigger(ATTACK_TRIGGER_Down);
        }
        if (attackDirection == Vector2.left)
        {
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformAttack(attackDirection);
            umbrellaAnimator.SetTrigger(ATTACK_TRIGGER_Left);
        }
        if (attackDirection == Vector2.right)
        {
            lastAttackTime = Time.timeSinceLevelLoad;
            PerformAttack(attackDirection);
            umbrellaAnimator.SetTrigger(ATTACK_TRIGGER_Right);
        }
    }
    void PerformAttack(Vector2 attackDirection)
    {
        Quaternion attackRotation = Quaternion.FromToRotation(Vector3.up, attackDirection);

        GameObject hitboxGO = Instantiate(hitboxPrefab, player.transform.position, attackRotation);

        MeleeAttack hitboxScript = hitboxGO.GetComponent<MeleeAttack>();

        if (hitboxScript != null)
        {
            hitboxScript.Initialize(damage, player.damageMultiplier);
        }
        else
        {
            Debug.LogError(hitboxPrefab.name + " 프리팹에 MeleeAttack.cs 스크립트가 없습니다");
        }
    }
}