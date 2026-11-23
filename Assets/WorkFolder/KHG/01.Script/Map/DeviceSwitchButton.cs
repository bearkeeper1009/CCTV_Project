using UnityEngine;

public class DeviceSwitchButton : MonoBehaviour
{
    [SerializeField] private GameObject deviceObject;

    private IDeviceSwitch device;

    private void Awake()
    {
        if (deviceObject == null)
            return;

        foreach (MonoBehaviour component in deviceObject.GetComponents<MonoBehaviour>())
        {
            if (component is IDeviceSwitch switchable)
            {
                device = switchable;
                break;
            }
        }
    }

    public void Toggle()
    {
        if (device != null)
            device.SetOn(!device.IsOn);
    }
}