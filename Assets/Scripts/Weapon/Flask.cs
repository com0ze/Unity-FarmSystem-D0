using UnityEngine;
using System.Collections;

public class Flask : MonoBehaviour
{
    [Header("플라스크 무기 스탯")]
    public GameObject FlaskPrefab;
    public GameObject hitboxPrefab;
    public GameObject crashedFlaskPrefab;
    public float flaskSpeed = 700f;
    public float attackCooldown = 0.5f;
    public int damage = 1;

    private float lastAttackTime;
    private PlayerController player;

    void Update()
    {
        if (Time.time < lastAttackTime + attackCooldown)
        {
            return;
        }

        Vector2 attackDirection = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            attackDirection = Vector2.up;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            attackDirection = Vector2.down;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            attackDirection = Vector2.left;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            attackDirection = Vector2.right;          
        }

        if (attackDirection != Vector2.zero)
        {
            lastAttackTime = Time.time;
            PerformThrow(attackDirection);
        }
    }

    public void PerformThrow(Vector2 attackDirection)
    {
        GameObject flask = Instantiate(FlaskPrefab);
        flask.transform.position = transform.position;
        flask.GetComponent<Rigidbody2D>().AddForce((attackDirection + (Vector2.up * 1.5f)) * flaskSpeed);
        StartCoroutine(AutoCrashAfterTime(flask, 0.5f));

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

        Destroy(hitboxGO, 0.7f);
    }

    IEnumerator AutoCrashAfterTime(GameObject flaskToDestroy, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (flaskToDestroy != null)
        {
            Crash(flaskToDestroy);
        }
    }

    public void Crash(GameObject flaskDestroy)
    {
        GameObject crahsedSprite = Instantiate(crashedFlaskPrefab);
        crahsedSprite.transform.position = flaskDestroy.transform.position;
        Destroy(crahsedSprite, 1.0f);
        Destroy(flaskDestroy);
    }
}