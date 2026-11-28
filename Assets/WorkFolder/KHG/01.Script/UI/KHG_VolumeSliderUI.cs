using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KHG_VolumeSliderUI : MonoBehaviour
{
    [Header("MASTER")]
    public Slider masterSlider;
    public TextMeshProUGUI masterText;

    [Header("SFX")]
    public Slider sfxSlider;
    public TextMeshProUGUI sfxText;

    private void Start()
    {
        masterSlider.onValueChanged.AddListener(UpdateMasterText);
        sfxSlider.onValueChanged.AddListener(UpdateSFXText);

        UpdateMasterText(masterSlider.value);
        UpdateSFXText(sfxSlider.value);
    }

    private void UpdateMasterText(float value)
    {
        masterText.text = Mathf.RoundToInt(value * 100) + "%";
    }

    private void UpdateSFXText(float value)
    {
        sfxText.text = Mathf.RoundToInt(value * 100) + "%";
    }
}
