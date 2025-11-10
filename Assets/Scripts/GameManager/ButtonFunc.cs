using UnityEngine;

public class ButtonFunc : MonoBehaviour
{
    private PlayerController pc;
    
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    
    void Start()
    {
        pc = FindFirstObjectByType<PlayerController>();
    }
    
    public void C()
    {
        pc.Continue();
    }
    
    public void S()
    {
        pc.GameStop();
    }
    
    public void K()
    {
        pc.KillGame();
    }
}
