using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraLook : MonoBehaviour
{
    [SerializeField] CinemachinePanTilt panTilt; 
    [SerializeField] Transform player;
    [SerializeField] float tilt = 12f;  

    void Awake()
    {
        if (panTilt == null) panTilt = FindFirstObjectByType<CinemachinePanTilt>();
        if (player == null) player = FindFirstObjectByType<PlayerZombie>().transform;
    }

    IEnumerator Start()
    {
        while (panTilt != null && player != null)
        {
            panTilt.PanAxis.Value = Mathf.DeltaAngle(0f, player.eulerAngles.y);
            panTilt.TiltAxis.Value = tilt;
            yield return null;
        }
    }
}