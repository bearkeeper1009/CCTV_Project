using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightDevice : MonoBehaviour, IDeviceSwitch
{
    [SerializeField] private Light2D[] lights;

    public bool IsOn { get; private set; }

    private void Awake()
    {
        if (lights == null || lights.Length == 0)
            lights = GetComponentsInChildren<Light2D>(true);

        IsOn = lights.Length > 0 && lights[0].enabled;
    }

    public void SetOn(bool isOn)
    {
        IsOn = isOn;

        foreach (Light2D targetLight in lights)
        {
            if (targetLight != null)
                targetLight.enabled = isOn;
        }
    }
}