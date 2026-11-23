using UnityEngine;
using WorkFolder.PJH._00.Scripts;

public class CctvCameraNavigation : MonoBehaviour
{
    [SerializeField] private CameraMove cameraMove;

    public void OpenCamera(int index)
    {
        if (cameraMove == null || !CctvDevice.IsCameraEnabled(index))
            return;

        cameraMove.SwichCamera(index);
    }
}