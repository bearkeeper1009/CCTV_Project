public interface IDeviceSwitch
{
    bool IsOn { get; }
    void SetOn(bool isOn);
}