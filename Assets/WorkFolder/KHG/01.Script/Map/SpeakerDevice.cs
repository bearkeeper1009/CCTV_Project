using System.Collections;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

public class SpeakerDevice : MonoBehaviour, IDeviceSwitch
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private ElectricalManager electricalManager;
    [SerializeField] private int eleAmount = 1;
    [SerializeField] private float time = 2f;

    public bool IsOn { get; private set; }

    private Coroutine drainCoroutine;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = true;
            audioSource.Stop();
        }

        IsOn = false;
    }

    public void SetOn(bool isOn)
    {
        if (isOn)
        {
            if (IsOn || audioSource == null || electricalManager == null)
                return;

            if (electricalManager.CurrentEt <= 0)
                return;

            IsOn = true;
            audioSource.Play();
            drainCoroutine = StartCoroutine(DrainElectrical());
        }
        else
        {
            TurnOff();

            if (drainCoroutine != null)
            {
                StopCoroutine(drainCoroutine);
                drainCoroutine = null;
            }
        }
    }

    private IEnumerator DrainElectrical()
    {
        while (IsOn)
        {
            yield return new WaitForSeconds(time);

            if (!IsOn)
                yield break;

            electricalManager.UseElectrical(eleAmount);

            if (electricalManager.CurrentEt <= 0)
            {
                TurnOff();
                drainCoroutine = null;
                yield break;
            }
        }
    }

    private void TurnOff()
    {
        IsOn = false;

        if (audioSource != null)
            audioSource.Stop();
    }
}