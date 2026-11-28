using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

namespace WorkFolder.PJH._00.Scripts
{
    public class ShowRecommend : MonoBehaviour
    {
        [SerializeField] private CanvasGroup iconAndTextGroup;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private float duration;

        private Sequence _sequence;

        [SerializeField] private Vector3 targetScale;


        private IEnumerator Start()
        {
            yield return new WaitUntil(() => SplashScreen.isFinished);
            ShowRecom();
        }


        private void ShowRecom()
        {
            _sequence?.Kill();
        
            _sequence = DOTween.Sequence();

            panelGroup.alpha = 1;
            _sequence.Append(iconAndTextGroup.DOFade(1, duration).SetEase(Ease.OutQuad));
            _sequence.Join(transform.DOScale(targetScale, duration).SetEase(Ease.OutCubic));
            _sequence.OnComplete(() =>
                {
                    iconAndTextGroup.DOFade(0, duration);
                    panelGroup.DOFade(0, duration);
                    FalseRayAndInteract();
                }
            );
        }
    
        private void FalseRayAndInteract()
        {
            panelGroup.blocksRaycasts = false;
            panelGroup.interactable = false;
            iconAndTextGroup.blocksRaycasts = false;
            iconAndTextGroup.interactable = false;
        
        }
    }
}
