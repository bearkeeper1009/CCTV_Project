using System.Collections.Generic;
using UnityEngine;

public class CctvDevice : MonoBehaviour, IDeviceSwitch
{
    private static readonly HashSet<int> blockedCameras =
        new HashSet<int>();

    [SerializeField] private int cameraIndex;

    public bool IsOn => !blockedCameras.Contains(cameraIndex);

    public void SetOn(bool isOn)
    {
        if (isOn)
            blockedCameras.Remove(cameraIndex);
        else
            blockedCameras.Add(cameraIndex);
    }

    public static bool IsCameraEnabled(int index)
    {
        return !blockedCameras.Contains(index);
    }
}