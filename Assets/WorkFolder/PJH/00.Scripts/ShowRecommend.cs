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


        private void Awake()
        {
            panelGroup.alpha = 1f;
        }

        private IEnumerator Start()
        {
            yield return new WaitUntil(() => SplashScreen.isFinished);
            ShowRecom();
        }


        private void ShowRecom()
        {
            _sequence = DOTween.Sequence().SetUpdate(true);
            _sequence.Append(iconAndTextGroup.DOFade(1f, duration).SetEase(Ease.OutQuad));
            _sequence.Join(transform.DOScale(targetScale, duration).SetEase(Ease.OutCubic));
            _sequence.Append(iconAndTextGroup.DOFade(0f, duration));
            _sequence.OnComplete(HideRecommendation);
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }

        private void HideRecommendation()
        {
            panelGroup.alpha = 0f;
            panelGroup.blocksRaycasts = false;
            panelGroup.interactable = false;
            iconAndTextGroup.blocksRaycasts = false;
            iconAndTextGroup.interactable = false;
        }
    }
}
