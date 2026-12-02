using UnityEngine;
using UnityEngine.UI;

public class DailyBtn : MonoBehaviour
{
    public GameObject[] pages;
    private int currentPage = 0;

    void Start()
    {
        ShowPage(0);
    }

    public void Next()
    {
        if (currentPage < pages.Length - 1)
            ShowPage(currentPage + 1);
    }

    public void Back()
    {
        if (currentPage > 0)
            ShowPage(currentPage - 1);
    }

    void ShowPage(int index)
    {
        currentPage = index;

        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == currentPage);
    }
}
