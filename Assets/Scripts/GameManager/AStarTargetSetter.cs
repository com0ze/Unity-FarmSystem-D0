using UnityEngine;
using Pathfinding;

public class AStarTargetSetter : MonoBehaviour
{
    private ProceduralGridMover gridMover;
    private Transform playerTransform;

    void Start()
    {
        gridMover = GetComponent<ProceduralGridMover>();

        if (gridMover == null)
        {
            Debug.LogError("AStarTargetSetter: 'ProceduralGridMover' 컴포넌트를 찾을 수 없습니다!");
            return;
        }
        TryFindPlayer();
    }

    void Update()
    {
        if (playerTransform == null && gridMover != null)
        {
            TryFindPlayer();
        }
    }

    void TryFindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            gridMover.target = playerTransform; 
            this.enabled = false;
        }
    }
}