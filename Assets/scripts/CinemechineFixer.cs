using UnityEngine;
using Unity.Cinemachine;

public class CameraFollowFix : MonoBehaviour
{
    private CinemachineCamera vcam;

    void Start()
    {
        vcam = GetComponent<CinemachineCamera>();
    }

    void LateUpdate()
    {
        if (vcam != null && vcam.Follow == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                vcam.Follow = player.transform;
            }
        }
    }
}