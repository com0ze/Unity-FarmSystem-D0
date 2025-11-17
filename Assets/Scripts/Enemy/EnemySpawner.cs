using UnityEngine;
using System.Collections;
using System.Collections.Generic; // 리스트를 쓰기 위해 필수!

public class EnemySpawner : MonoBehaviour
{
    [Header("설정")]
    public List<GameObject> enemyPrefabs; 
    
    public float spawnInterval = 2f;    // 생성 간격
    public int maxEnemies = 20;         // 최대 적 수

    [Header("생성 범위 (도넛 모양)")]
    public float minSpawnRadius = 12f;
    public float maxSpawnRadius = 20f;

    [Header("충돌 체크")]
    public LayerMask obstacleLayer;

    private Transform playerTransform;
    private int currentEnemyCount = 0;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        // 플레이어 찾기 (DontDestroyOnLoad 대응)
        while (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
            yield return null;
        }

        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // 포탈이 이미 생성되어 있다면 더 이상 적을 스폰하지 않음
            if (FindFirstObjectByType<LPortal>() != null || FindFirstObjectByType<RPortal>() != null)
            {
                yield break; // 코루틴 종료 -> 스폰 중지
            }

            if (transform.childCount >= maxEnemies) continue; 

            TrySpawnEnemy();
        }
    }

    void TrySpawnEnemy()
    {
        if (enemyPrefabs.Count == 0) return;

        for (int i = 0; i < 10; i++)
        {
            Vector2 randomDir = Random.insideUnitCircle.normalized;
            float randomDist = Random.Range(minSpawnRadius, maxSpawnRadius);
            Vector2 spawnPos = (Vector2)playerTransform.position + (randomDir * randomDist);

            // 장애물이 없는지 확인
            if (!Physics2D.OverlapCircle(spawnPos, 0.5f, obstacleLayer))
            {
                int randomIndex = Random.Range(0, enemyPrefabs.Count);
                GameObject selectedPrefab = enemyPrefabs[randomIndex];

                Instantiate(selectedPrefab, spawnPos, Quaternion.identity);
                break;
            }
        }
    }
}