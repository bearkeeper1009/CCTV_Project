using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KHG_SettingUI : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject settingsPanel;
    
    [Header("창전체모드")]
    [SerializeField] private TMP_Dropdown dropdown;

    public enum ScreenMode
    {
        FullScreen,
        Window
    }
    private void Start()
    { 
        List<string> options = new List<string> {
            "전체화면",
            "창모드"
        };
        dropdown.ClearOptions(); //옵션을 선택하면 전체 화면 모드를 변경하도록 연결하는콛
        dropdown.AddOptions(options); //options(전체화면,창모드)에 들어 있는 목록을 드롭다운에 추가
        dropdown.onValueChanged.AddListener(index => ChangeFullScreenMode((ScreenMode)index));

        switch (dropdown.value)
        {
            case 0:
                Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow);
                break;
            case 1:
                Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
                break;
        }
        
        
        if (settingsPanel != null)
        {  
            settingsPanel.SetActive(false);
        }
    }

    public void ChangeFullScreenMode(ScreenMode mode)
    {
        switch (mode)
        {
            case ScreenMode.FullScreen:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
            case ScreenMode.Window:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }   
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
}
