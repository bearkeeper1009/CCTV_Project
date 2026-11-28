using System;
using DG.Tweening;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;

public class KHG_SettingUI : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private float OnDuration, OffDuration;

    private Vector3 baseScale;
    [SerializeField] private Vector3 targetScale;


    private void Awake()
    {
        baseScale = gameObject.transform.localScale;
    }

    private Sequence _sequence;
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            _sequence = DOTween.Sequence();
            _sequence.Append(transform.DOScale(baseScale, OnDuration).SetEase(Ease.OutExpo));
            GameManager.Instance.StopGame();
        }
            
    }

    public void CloseSettings()
    {
        _sequence = DOTween.Sequence();
        _sequence.Append(transform.DOScale(targetScale, OffDuration).SetEase(Ease.InExpo));
        _sequence.AppendCallback(() => gameObject.SetActive(false));
        GameManager.Instance.ResumeGame();
    }
}