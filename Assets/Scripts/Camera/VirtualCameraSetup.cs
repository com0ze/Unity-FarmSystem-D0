using UnityEngine;
using Unity.Cinemachine;

public class VirtualCameraSetup : MonoBehaviour
{
    void Start()
    {
        GameObject player = Gamemanager.Instance.Player;
        if (player != null)
        {
            var vcam = GetComponent<CinemachineCamera>();
        }
    }
}
