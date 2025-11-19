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
    [SerializeField] private Animator chairAnimator;
    private const string ATTACK_TRIGGER_Up = "ChairAttackUp";
    private const string ATTACK_TRIGGER_Down = "ChairAttackDown";
    private const string ATTACK_TRIGGER_Right = "ChairAttack";
    private const string ATTACK_TRIGGER_Left = "ChairAttackLeft";
    [Header("의자 사운드")]
    public AudioClip attackClip;
    public AudioSource audioSource;
    void Awake()
    {
        player = GetComponent<PlayerController>();
        audioSource = player.audioSource;
    }

    void OnEnable()
    {
        lastAttackTime = Time.time;
    }

void Update()
    {
        //쿨다운 체크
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
        
        if (attackDirection == Vector2.up)
        {
            lastAttackTime = Time.time;
            PerformAttack(attackDirection);
            chairAnimator.SetTrigger(ATTACK_TRIGGER_Up);
        }
        if (attackDirection == Vector2.down)
        {
            lastAttackTime = Time.time;
            PerformAttack(attackDirection);
            chairAnimator.SetTrigger(ATTACK_TRIGGER_Down);
        }
        if (attackDirection == Vector2.right)
        {
            lastAttackTime = Time.time;
            PerformAttack(attackDirection);
            chairAnimator.SetTrigger(ATTACK_TRIGGER_Right);
        }
        if (attackDirection == Vector2.left)
        {
            lastAttackTime = Time.time;
            PerformAttack(attackDirection);
            chairAnimator.SetTrigger(ATTACK_TRIGGER_Left);
        }
    }
    void PerformAttack(Vector2 attackDirection)
    {
        audioSource.PlayOneShot(attackClip);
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