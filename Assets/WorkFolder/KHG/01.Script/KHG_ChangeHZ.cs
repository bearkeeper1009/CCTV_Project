using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KHG_ChangeHZ : MonoBehaviour
{
    List<Resolution> resolutions = new List<Resolution>();
    private int x = 0;
    private int resoultionNum;
    public TMP_Dropdown resolutionDropdown;
    private void Start()
    {
        InitUI();
    }

    public void InitUI()
    {
        resolutions.AddRange(Screen.resolutions);
        resolutionDropdown.options.Clear();

        foreach (Resolution item in resolutions)
        {
            TMP_Dropdown.OptionData option = new TMP_Dropdown.OptionData();
            option.text = item.width + "x" + item.height;
            resolutionDropdown.options.Add(option);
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
