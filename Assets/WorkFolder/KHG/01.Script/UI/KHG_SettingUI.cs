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
    [SerializeField] private AudioClip clickSound;
    
    [SerializeField] private AudioSource audioSource;

    private bool isOpen;

    private void Awake()
    {
        baseScale = gameObject.transform.localScale;
    }

    private Sequence _sequence;



    public void OnOffSetting()
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            OpenSettings();
        }

        else
        {
            CloseSettings();
        }
    }
    
    
    
    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            _sequence = DOTween.Sequence();
            PlayClickSound();
            _sequence.Append(transform.DOScale(baseScale, OnDuration).SetEase(Ease.OutExpo));

            if(GameManager.Instance != null)
                GameManager.Instance.StopGame();
        }
            
    }

    public void CloseSettings()
    {
        _sequence = DOTween.Sequence();
        _sequence.Append(transform.DOScale(targetScale, OffDuration).SetEase(Ease.InExpo));
        PlayClickSound();
        _sequence.AppendCallback(() =>
        {
            gameObject.SetActive(false);
            if(GameManager.Instance != null)
                GameManager.Instance.ResumeGame();
        });
        
    }

    private void PlayClickSound()
    {
        audioSource.PlayOneShot(clickSound);
    }
}