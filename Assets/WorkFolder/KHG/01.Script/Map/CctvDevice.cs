using System.Collections.Generic;
using UnityEngine;

public class CctvDevice : MonoBehaviour, IDeviceSwitch
{
    [SerializeField] private int cameraIndex;

    private static readonly HashSet<int> disabledCameras =
        new HashSet<int>();

    public bool IsOn => !disabledCameras.Contains(cameraIndex);

    public void SetOn(bool isOn)
    {
        if (isOn)
            disabledCameras.Remove(cameraIndex);
        else
            disabledCameras.Add(cameraIndex);
    }

    public static bool IsCameraEnabled(int index)
    {
        return !disabledCameras.Contains(index);
    }
}