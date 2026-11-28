using UnityEngine;
using UnityEngine.UI;

public class KHG_FullScreenUI : MonoBehaviour
{
    private bool isWindowed = false;

    [Header("색깔")]
    [SerializeField] Color baseColor;
    [SerializeField] Color selectColor;

    [SerializeField] private Image OnButtonColor;
     [SerializeField]private Image offButtonColor;

    private void Start()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        OnFullScreen();
    }

    public void OffFullScreen()
    {
        isWindowed = !isWindowed;
        
        Screen.fullScreenMode = FullScreenMode.Windowed;
        offButtonColor.color = selectColor;

        OnButtonColor.color = baseColor;

        Debug.Log("창");
    }
    public void OnFullScreen()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        Debug.Log("전체");
        OnButtonColor.color = selectColor;
        offButtonColor.color = baseColor;

    }


}
