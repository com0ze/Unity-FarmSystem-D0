using UnityEngine;

public class StartScene : MonoBehaviour
{
    private Gamemanager gm;
    
    void Start()
    {
        gm = Gamemanager.Instance;
        int ListCnt = gm.Llist.Count;
        if (ListCnt > 0)
        {
            int n = Random.Range(0, ListCnt);
        }
    }
}
