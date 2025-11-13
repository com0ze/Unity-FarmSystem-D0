using UnityEngine;
using UnityEngine.InputSystem;

public class Extinguisher : MonoBehaviour
{
    [Header("소화기 스탯")]
    public int damage = 1;
    public float spinSpeed = 360f;
    public float attackCooldown = 1.5f;

    [Header("회전축")]
    public GameObject smokePivotObject;

    private float lastAttackTime;
    private SpinAttack spinHitboxScript;
    
    private GameObject smokeHitboxObject_Child; 

    void Awake()
    {
        
    }

    void OnEnable()
    {
        if (smokePivotObject == null)
        {
            Debug.LogError("Extinguisher.cs에 'SmokePivot'이 연결되지 않음");
            return; 
        }

        if (smokePivotObject.transform.childCount > 0)
        {
            smokeHitboxObject_Child = smokePivotObject.transform.GetChild(0).gameObject;
        }
        else
        {
            Debug.LogError("SmokePivot에 자식 오브젝트가 없음");
            return;
        }

        spinHitboxScript = smokeHitboxObject_Child.GetComponent<SpinAttack>();
        if (spinHitboxScript != null)
        {
            spinHitboxScript.Initialize(this.damage);
        }

        smokeHitboxObject_Child.SetActive(false);
    }

    void OnDisable()
    {
        if (smokeHitboxObject_Child != null)
        {
            smokeHitboxObject_Child.SetActive(false);
        }

        if (smokePivotObject != null)
        {
            smokePivotObject.transform.rotation = Quaternion.identity;
        }
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (smokePivotObject == null || smokeHitboxObject_Child == null) return;

        bool isSpinning = kb.upArrowKey.isPressed ||
                          kb.downArrowKey.isPressed || 
                          kb.leftArrowKey.isPressed || 
                          kb.rightArrowKey.isPressed;

        bool isHitboxOn = smokeHitboxObject_Child.activeSelf;
        bool isCooldown = Time.timeSinceLevelLoad - lastAttackTime < attackCooldown && lastAttackTime != 0;

        if (isCooldown && !isHitboxOn)
        {
            return;
        }

        if (isSpinning)
        {
            PerformAttack();
        }
        else
        {
            StopAttack();
        }
    }

    void PerformAttack()
    {
        if (!smokeHitboxObject_Child.activeSelf)
        {
            smokeHitboxObject_Child.SetActive(true);
            lastAttackTime = Time.timeSinceLevelLoad;
        }
        
        smokePivotObject.transform.Rotate(0, 0, -spinSpeed * Time.deltaTime);
    }

    void StopAttack()
    {
        if (smokeHitboxObject_Child.activeSelf)
        {
            smokeHitboxObject_Child.SetActive(false);
        }

        smokePivotObject.transform.rotation = Quaternion.identity;
    }
}