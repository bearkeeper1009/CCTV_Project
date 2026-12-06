using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using WorkFolder.PJH._00.Scripts;
using Sequence = DG.Tweening.Sequence;

public class KHG_SettingUI : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private float OnDuration, OffDuration;

    private Vector3 baseScale;
    [SerializeField] private Vector3 targetScale;
    [SerializeField] private AudioClip clickSound;
    
    [SerializeField] private AudioSource audioSource;


    [SerializeField] private GameObject introNotePanel;

    private bool isNoteOpen;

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

    public void BackTolobby()
    {
        GameManager.Instance.StopGame();
        SceneManager.LoadScene(0);

    }

    public void OnOffNote()
    {
        isNoteOpen = !isNoteOpen;

        if (isNoteOpen)
        {
            OnNote();
        }

        else
        {
            OffNote();
        }
    }
    

    public void OnNote()
    {
        introNotePanel.SetActive(true);
    }

    public void OffNote()
    {
        introNotePanel.SetActive(false);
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