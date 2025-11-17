using System.Collections;
using UnityEngine;

public class EnemyDashSpriteSwitcher : MonoBehaviour
{
    [Tooltip("첫번째 돌진 스프라이트")]
    public Sprite dashSpriteA;
    [Tooltip("두번째 돌진 스프라이트")]
    public Sprite dashSpriteB;
    [Tooltip("스프라이트 전환 간격(초)")]
    public float switchInterval = 0.12f;

    private SpriteRenderer sr;
    private Sprite originalSprite;
    private Coroutine switchRoutine;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            originalSprite = sr.sprite;
    }

    public void StartDashSprite()
    {
        if (sr == null)
            return;

        if (switchRoutine != null)
            StopCoroutine(switchRoutine);

        switchRoutine = StartCoroutine(SwitchSprites());
    }

    public void StopDashSprite()
    {
        if (switchRoutine != null)
        {
            StopCoroutine(switchRoutine);
            switchRoutine = null;
        }

        if (sr != null)
            sr.sprite = originalSprite;
    }

    private IEnumerator SwitchSprites()
    {
        while (true)
        {
            if (dashSpriteA != null)
                sr.sprite = dashSpriteA;
            yield return new WaitForSeconds(switchInterval);

            if (dashSpriteB != null)
                sr.sprite = dashSpriteB;
            yield return new WaitForSeconds(switchInterval);
        }
    }
}
