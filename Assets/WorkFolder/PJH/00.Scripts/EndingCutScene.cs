using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
{
    using DG.Tweening;
    using UnityEngine;
    using UnityEngine.UI;

    public class EndingCutScene : MonoBehaviour
    {
        [SerializeField] private Image[] cuts;
        [SerializeField, Min(0f)] private float holdTime = 2f;
        [SerializeField, Min(0f)] private float fadeTime = 0.8f;

        private Sequence sequence;

        private void Start()
        {
            if (cuts == null || cuts.Length == 0)
                return;

            for (int i = 0; i < cuts.Length; i++)
            {
                if (cuts[i] == null)
                {
                    return;
                }
            }

            for (int i = 0; i < cuts.Length; i++)
            {
                SetAlpha(cuts[i], i == 0 ? 1f : 0f);
            }

            if (cuts.Length == 1)
                return;

            sequence = DOTween.Sequence();

            for (int i = 1; i < cuts.Length; i++)
            {
                
                Image previousCut = cuts[i - 1];
                Image nextCut = cuts[i];

                sequence.AppendInterval(holdTime);
                
                

                sequence.Append(FadeCut(previousCut, 0f));
                sequence.Join(FadeCut(nextCut, 1f));
            }
        }

        private Tween FadeCut(Image image, float targetAlpha)
        {
            return DOTween.To(
                () => image.color.a,
                alpha => SetAlpha(image, alpha),
                targetAlpha,
                fadeTime
            ).SetEase(Ease.Linear);
        }

        private void SetAlpha(Image image, float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }

        private void OnDestroy()
        {
            sequence?.Kill();
        }
    }
}
    