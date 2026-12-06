using TMPro;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

public class DailyBtn : MonoBehaviour
{
    public GameObject[] pages;
    public TextMeshProUGUI[] menuLabels;
    public TextMeshProUGUI pageCounter;

    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private GameObject xBtn;


    public Color activeColor = new Color(0.8f, 0.65f, 0.4f); //여기도 색깔때문에 AI
    public Color normalColor = new Color(0.5f, 0.5f, 0.5f);

    [SerializeField] private AudioClip clickSFX;


    private int currentPage = 0;

    void Start()
    {
        ShowPage(0);
        xBtn.SetActive(false);
    }

    public void Next()
    {
        if (currentPage < pages.Length - 1)
        {
            ShowPage(currentPage + 1);
            GameManager.Instance.SoundManager.PlaySfx(clickSFX);
        }
            
        
    }

    public void Back()
    {
        if (currentPage > 0)
        {
            ShowPage(currentPage - 1);
            GameManager.Instance.SoundManager.PlaySfx(clickSFX);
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

    public void CreateXBtn()
    {
        if (xBtn != null)
        {
            xBtn.SetActive(true);
        }
    }

    void ShowPage(int index) //이건 ai 사용함 텍스트 오류 떠서
    {
        if (pages == null || pages.Length == 0) return;

        currentPage = Mathf.Clamp(index, 0, pages.Length - 1);

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null)
                pages[i].SetActive(i == currentPage);
        }

        if (menuLabels != null)
        {
            for (int i = 0; i < menuLabels.Length; i++)
            {
                if (menuLabels[i] != null)
                    menuLabels[i].color = (i == currentPage) ? activeColor : normalColor;
            }
        }

        if (pageCounter != null)
            pageCounter.text = $"{currentPage + 1:00} / {pages.Length:00}";
    }
}