using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KHG_ChangeHZ : MonoBehaviour
{
    List<Resolution> resolutions = new List<Resolution>();
    public TMP_Dropdown resolutionDropdown;
    private void Start()
    {
        InitUI();
    }

    public void InitUI()
    {
        resolutions.Clear();
        resolutionDropdown.options.Clear();

        foreach (Resolution item in Screen.resolutions)
        {
            bool alreadyAdded = resolutions.Exists(
                r => r.width == item.width && r.height == item.height
            );

            if (alreadyAdded)
                continue;

            resolutions.Add(item);

            resolutionDropdown.options.Add(
                new TMP_Dropdown.OptionData($"{item.width}x{item.height}")
            );
        }

        resolutionDropdown.RefreshShownValue();
    }
    public void DropDownChange(int index)
    {
        if (index < 0 || index >= resolutions.Count)
            return;

        Resolution resolution = resolutions[index];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }
}
