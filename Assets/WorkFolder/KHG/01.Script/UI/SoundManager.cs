using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    [SerializeField] public AudioMixer audioMixer;

    private const string MasterVolumeKey = "Settings_MasterVolume";
    private const string SfxVolumeKey = "Settings_SfxVolume";

    public static float MasterVolume => PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
    public static float SfxVolume => PlayerPrefs.GetFloat(SfxVolumeKey, 1f);

    private void Start()
    {
        ApplyVolume("Master", MasterVolume);
        ApplyVolume("SFX", SfxVolume);
    }

    public void SetMasterVolume(float volume)
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, volume);
        ApplyVolume("Master", volume);
    }

    public void SetSFXVolume(float volume)
    {
        PlayerPrefs.SetFloat(SfxVolumeKey, volume);
        ApplyVolume("SFX", volume);
    }

    private void ApplyVolume(string parameter, float volume)
    {
        float decibels = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
        audioMixer.SetFloat(parameter, decibels);
    }
}
