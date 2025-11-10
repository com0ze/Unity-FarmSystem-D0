using UnityEngine;

public class NewEmptyCSharpScript : MonoBehaviour
{
    void Start() 
    {
        Invoke("DestroySelf", 2.0f);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }
}
