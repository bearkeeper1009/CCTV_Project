using DG.Tweening;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class DeadSceneController : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip buttonClip;
        
        
        [Header("MainMenu Button Setting")]
        [SerializeField] private RectTransform topPanel;
        [SerializeField] private RectTransform bottomPanel;
        [SerializeField] private float moveDuration;
        
        private Sequence _sequence;
        public void ContinueButton()
        {
            audioSource.PlayOneShot(buttonClip);
            Debug.Log("나가기");
            _sequence?.Kill();
            
            _sequence = DOTween.Sequence();

            _sequence.Append(topPanel.DOAnchorPosY(0f, moveDuration).SetEase(Ease.InQuad));
            _sequence.Join(bottomPanel.DOAnchorPosY(0f, moveDuration).SetEase(Ease.InQuad));
            _sequence.AppendCallback(() =>
            {
                Debug.Log("다시하기 가짐");
                // 메인게임 가는 씬
            });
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
                // 메인메뉴로 가는 씬
            });
        }
    }
}
