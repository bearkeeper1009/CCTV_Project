using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WorkFolder.PJH._00.Scripts
{
    public class DeadSceneController : MonoBehaviour
    {
        
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip buttonClip;

        [SerializeField] private TextMeshProUGUI retryDayText;
        [SerializeField] private TextMeshProUGUI buttonText;
        
        
        [Header("MainMenu Button Setting")]
        [SerializeField] private RectTransform topPanel;
        [SerializeField] private RectTransform bottomPanel;
        [SerializeField] private float moveDuration;
        
        private Sequence _sequence;

        private void Start()
        {
            int day = DaySaveController.LoadCheckPoint()?.day ?? 1;
            retryDayText.text = $"{day} 일차";
            buttonText.text = $"{day}일차 이어하기";

        }
        
        public void ContinueButton()
        {
            audioSource.PlayOneShot(buttonClip);
            Debug.Log("나가기");
            _sequence?.Kill();
            
            _sequence = DOTween.Sequence();

            _sequence.Append(topPanel.DOAnchorPosY(0f, moveDuration).SetEase(Ease.InQuad));
            _sequence.Join(bottomPanel.DOAnchorPosY(0f, moveDuration).SetEase(Ease.InQuad));
            _sequence.AppendInterval(1f);
            _sequence.AppendCallback(() => SceneManager.LoadScene("PJHScene"));
        }

        public void ExitButton()
        {
            audioSource.PlayOneShot(buttonClip);
            Debug.Log("나가기");
            _sequence?.Kill();
            
            _sequence = DOTween.Sequence();

            _sequence.Append(topPanel.DOAnchorPosY(0f, moveDuration).SetEase(Ease.InQuad));
            _sequence.Join(bottomPanel.DOAnchorPosY(0f, moveDuration).SetEase(Ease.InQuad));
            _sequence.AppendCallback(() =>
            {
                Debug.Log("메인 매뉴 가짐");
                SceneManager.LoadScene(0);  
                // 메인메뉴로 가는 씬
            });
        }
    }
}
