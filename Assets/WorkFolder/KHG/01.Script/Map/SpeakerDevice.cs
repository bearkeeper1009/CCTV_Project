using UnityEngine;

public class SpeakerDevice : MonoBehaviour, IDeviceSwitch
{
    [SerializeField] private AudioSource audioSource;

    public bool IsOn { get; private set; }

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
            audioSource.loop = true;
    }

    public void SetOn(bool isOn)
    {
        IsOn = isOn;

        if (audioSource == null)
            return;

        if (isOn)
        {
            if (!audioSource.isPlaying)
                audioSource.Play();
        }
        else
        {
            audioSource.Stop();
        }
    }
}