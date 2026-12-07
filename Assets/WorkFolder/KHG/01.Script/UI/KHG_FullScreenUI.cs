using UnityEngine;
using UnityEngine.UI;

public class KHG_FullScreenUI : MonoBehaviour
{
    private const string FullScreenKey = "Settings_FullScreen";

    [Header("색깔")]
    [SerializeField] Color baseColor;
    [SerializeField] Color selectColor;

    [SerializeField] private Image OnButtonColor;
     [SerializeField]private Image offButtonColor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RestoreScreenMode()
    {
        if (PlayerPrefs.HasKey(FullScreenKey))
            ApplyScreenMode(PlayerPrefs.GetInt(FullScreenKey) != 0);
    }

    private void OnEnable()
    {
        RefreshColors(Screen.fullScreen);
    }

    public void OffFullScreen()
    {
        SetFullScreen(false);
    }

    public void OnFullScreen()
    {
        SetFullScreen(true);
    }

    private void SetFullScreen(bool fullScreen)
    {
        PlayerPrefs.SetInt(FullScreenKey, fullScreen ? 1 : 0);
        ApplyScreenMode(fullScreen);
        RefreshColors(fullScreen);
    }

    private static void ApplyScreenMode(bool fullScreen)
    {
        Screen.fullScreenMode = fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }

    private void RefreshColors(bool fullScreen)
    {
        OnButtonColor.color = fullScreen ? selectColor : baseColor;
        offButtonColor.color = fullScreen ? baseColor : selectColor;
    }
}
