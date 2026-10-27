using UnityEngine;

public class KHG_SettingUI : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;

    private bool isWindowed = false;

    private void Start()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
    }

    public void ChangeMode()
    {
        isWindowed = !isWindowed;

        if (isWindowed)
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            Debug.Log("창");
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            Debug.Log("전체");
        }
        
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
}