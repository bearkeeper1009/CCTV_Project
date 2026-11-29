using DG.Tweening;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class DeadSceneController : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip buttonClip;
        
        [Header("Continue Button Settings")]
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private float fadeDuration;
        
        
        [Header("MainMenu Button Setting")]
        [SerializeField] private RectTransform topPanel;
        [SerializeField] private RectTransform bottomPanel;
        [SerializeField] private float moveDuration;
        
        private Sequence _sequence;
        public void ContinueButton()
        {
            audioSource.PlayOneShot(buttonClip);
            panelGroup.blocksRaycasts = true;
            panelGroup.interactable = true;
            
            _sequence?.Kill();
            
            _sequence = DOTween.Sequence();
            
            _sequence.Append(panelGroup.DOFade(1, fadeDuration).SetEase(Ease.OutCubic));
            _sequence.AppendInterval(fadeDuration + 2);
            //메인 게임씬으로 넘어가기
            
            Debug.Log("다시하기");
            
            // 게임 이어서 하는 연출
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
