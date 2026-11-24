using NUnit.Framework;
using UnityEngine;

public class CameraGimmickMenu : MonoBehaviour
{
    [SerializeField] private GameObject gimmickPanel;
    private GameObject[] GimicPrefab;
    public void ToggleMenu()
    {
        if (gimmickPanel != null)
            gimmickPanel.SetActive(!gimmickPanel.activeSelf);
    }

    public void CloseMenu()
    {
        if (gimmickPanel != null)
            gimmickPanel.SetActive(false);
    }
}