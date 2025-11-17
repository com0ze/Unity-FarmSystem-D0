using UnityEngine;

public class DespawnOnDistance : MonoBehaviour
{
    public float despawnDistance = 40f;
    private Transform player;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player != null)
        {
            if (Vector2.Distance(transform.position, player.position) > despawnDistance)
            {
                Destroy(gameObject);
            }
        }
    }
}