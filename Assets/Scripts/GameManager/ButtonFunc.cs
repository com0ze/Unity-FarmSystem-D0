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
    
    public void Con()
    {
        pc.Continue();
    }
    
    public void St()
    {
        pc.GameStop();
    }
    
    public void Kil()
    {
        pc.KillGame();
    }
}
