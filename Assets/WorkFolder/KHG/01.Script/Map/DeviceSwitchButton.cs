using UnityEngine;

public class DeviceSwitchButton : MonoBehaviour
{
    [SerializeField] private MonoBehaviour deviceComponent;

    private IDeviceSwitch device;

    private void Awake()
    {
        device = GetComponent<IDeviceSwitch>();
    }

    public void Toggle()
    {
        if (device == null)
            return;

        device.SetOn(!device.IsOn);
    }
}