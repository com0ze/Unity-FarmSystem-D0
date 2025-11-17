using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Linq; // 리스트 정렬(Sort)을 위해 추가
using Pathfinding; 

public class MapGenerator : MonoBehaviour
{
    [System.Serializable] // 인스펙터 창에 보이게 함
    public class NoiseTileRule
    {
        public string name; // 인스펙터에서 알아보기 쉬운 이름
        public TileBase tile; // 배치할 타일 에셋
        public bool isObstacle; // 이 타일이 장애물인지 여부
        
        [Range(0, 1)]
        public float noiseThreshold; // 이 값 "미만"일 때 이 타일이 선택됨 (0~1)
    }
    public static MapGenerator Instance;
    void Awake() { Instance = this; }

    [Header("타일맵 연결")]
    public Tilemap obstacleTilemap; 
    public Tilemap walkableTilemap; 
    private Transform playerTransform; 

    [Header("청크 설정")]
    public int chunkSize = 16;
    public int renderDistance = 3;

    [Header("펄린 노이즈 설정")]
    public float noiseScale = 0.1f;
    public float noiseOffsetX;
    public float noiseOffsetY;
    
    [Header("지형 생성 규칙 (노이즈 낮은 순으로 정렬됨)")]
    public List<NoiseTileRule> tileRules = new List<NoiseTileRule>();
    private Vector2Int lastPlayerChunk;
    private Dictionary<Vector2Int, bool> activeChunks = new Dictionary<Vector2Int, bool>();
    private bool isPlayerFound = false;

    void Start()
    {
        noiseOffsetX = Random.Range(-10000f, 10000f);
        noiseOffsetY = Random.Range(-10000f, 10000f);
        tileRules.Sort((a, b) => a.noiseThreshold.CompareTo(b.noiseThreshold));
        TryFindPlayer();
    }
    
    void TryFindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            isPlayerFound = true;
            lastPlayerChunk = GetChunkCoord(playerTransform.position);
            UpdateChunks(); 
        }
    }

    void Update()
    {
        if (!isPlayerFound)
        {
            TryFindPlayer();
            return; 
        }
        if (playerTransform == null)
        {
            isPlayerFound = false;
            return;
        }

        Vector2Int currentPlayerChunk = GetChunkCoord(playerTransform.position);
        if (currentPlayerChunk != lastPlayerChunk)
        {
            lastPlayerChunk = currentPlayerChunk;
            UpdateChunks(); 
        }
    }

    void UpdateChunks()
    {
        if (!isPlayerFound) return; 

        Dictionary<Vector2Int, bool> chunksToLoad = new Dictionary<Vector2Int, bool>();
        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int y = -renderDistance; y <= renderDistance; y++)
            {
                Vector2Int chunkCoord = new Vector2Int(lastPlayerChunk.x + x, lastPlayerChunk.y + y);
                chunksToLoad.Add(chunkCoord, true);

                if (!activeChunks.ContainsKey(chunkCoord))
                {
                    GenerateChunk(chunkCoord);
                    activeChunks.Add(chunkCoord, true);
                }
            }
        }
        List<Vector2Int> chunksToUnload = new List<Vector2Int>();
        foreach (var chunk in activeChunks)
        {
            if (!chunksToLoad.ContainsKey(chunk.Key)) chunksToUnload.Add(chunk.Key);
        }
        foreach (var chunkCoord in chunksToUnload)
        {
            UnloadChunk(chunkCoord);
            activeChunks.Remove(chunkCoord);
        }
    }

    void GenerateChunk(Vector2Int chunkCoord)
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                int worldX = (chunkCoord.x * chunkSize) + x;
                int worldY = (chunkCoord.y * chunkSize) + y;
                Vector3Int pos = new Vector3Int(worldX, worldY, 0);

                float noiseValue = GetNoiseValue(worldX, worldY);
                NoiseTileRule selectedRule = SelectTile(noiseValue);

                TileBase tile = selectedRule.tile;
                bool isObstacle = selectedRule.isObstacle;
                
                if (isObstacle)
                {
                    obstacleTilemap.SetTile(pos, tile);
                    walkableTilemap.SetTile(pos, null); 
                }
                else
                {
                    walkableTilemap.SetTile(pos, tile);
                    obstacleTilemap.SetTile(pos, null);
                }
            }
        }
        UpdateAStarGraph(chunkCoord);
    }

    NoiseTileRule SelectTile(float noiseValue)
    {
        foreach (NoiseTileRule rule in tileRules)
        {
            if (noiseValue < rule.noiseThreshold)
            {
                return rule;
            }
        }
        
        return tileRules[tileRules.Count - 1];
    }
    
    void UnloadChunk(Vector2Int chunkCoord)
    {
        for (int x = 0; x < chunkSize; x++)
        {
            for (int y = 0; y < chunkSize; y++)
            {
                int worldX = (chunkCoord.x * chunkSize) + x;
                int worldY = (chunkCoord.y * chunkSize) + y;
                Vector3Int pos = new Vector3Int(worldX, worldY, 0);
                
                obstacleTilemap.SetTile(pos, null);
                walkableTilemap.SetTile(pos, null);
            }
        }
        UpdateAStarGraph(chunkCoord);
    }

    void UpdateAStarGraph(Vector2Int chunkCoord)
    {
        if (AstarPath.active == null) return;
        Vector3 center = new Vector3(
            (chunkCoord.x * chunkSize) + (chunkSize / 2f),
            (chunkCoord.y * chunkSize) + (chunkSize / 2f), 0
        );
        Vector3 size = new Vector3(chunkSize, chunkSize, 1);
        Bounds bounds = new Bounds(center, size);
        AstarPath.active.UpdateGraphs(bounds);
    }

    float GetNoiseValue(int x, int y)
    {
        float xNoise = (x * noiseScale) + noiseOffsetX;
        float yNoise = (y * noiseScale) + noiseOffsetY;
        return Mathf.PerlinNoise(xNoise, yNoise);
    }

    Vector2Int GetChunkCoord(Vector3 worldPosition)
    {
        int x = Mathf.FloorToInt(worldPosition.x / chunkSize);
        int y = Mathf.FloorToInt(worldPosition.y / chunkSize);
        return new Vector2Int(x, y);
    }
}