using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
{
    public class EndingCutScene : MonoBehaviour
    {
        [Header("컷 장면")]
        [SerializeField] private Image[] cuts;
        [SerializeField] private Image blackoutImage;

        [Header("전환 시간")]
        [SerializeField, Min(0f)] private float holdTime = 2f;
        [SerializeField, Min(0f)] private float fadeTime = 0.8f;
        [SerializeField, Min(0f)] private float aimHoldTime = 0.6f;
        [SerializeField, Min(0f)] private float blackoutHoldTime = 0.8f;

        [Header("효과음")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip doorKickSfx;
        [SerializeField] private AudioClip footstepsSfx;
        [SerializeField] private AudioClip aimClickSfx;
        [SerializeField] private AudioClip shotSfx;

        private Sequence sequence;

        private void Start()
        {
            if (blackoutImage != null)
                SetAlpha(blackoutImage, 0f);

            if (cuts == null || cuts.Length != 4 || blackoutImage == null)
            {
                return;
            }

            for (int i = 0; i < cuts.Length; i++)
            {
                if (cuts[i] == null)
                {
                    return;
                }
            }

            for (int i = 0; i < cuts.Length; i++)
                SetAlpha(cuts[i], i == 0 ? 1f : 0f);

            sequence = DOTween.Sequence();

            PlaySfx(doorKickSfx);

            sequence.AppendInterval(holdTime);
            AppendCutTransition(cuts[0], cuts[1], footstepsSfx);

            sequence.AppendInterval(holdTime);
            AppendCutTransition(cuts[1], cuts[2], aimClickSfx);

            sequence.AppendInterval(aimHoldTime);
            sequence.AppendCallback(() =>
            {
                SetAlpha(blackoutImage, 1f);
                PlaySfx(shotSfx);
            });

            // 암전 중 마지막 컷을 준비한 뒤 검은 화면을 걷어냅니다.
            sequence.AppendInterval(blackoutHoldTime);
            sequence.AppendCallback(() =>
            {
                SetAlpha(cuts[3], 1f);
                SetAlpha(cuts[2], 0f);
            });
            sequence.Append(FadeCut(blackoutImage, 0f));
        }

        private void AppendCutTransition(Image previousCut, Image nextCut, AudioClip clip)
        {
            sequence.AppendCallback(() => PlaySfx(clip));
            sequence.Append(FadeCut(nextCut, 1f));
            sequence.AppendCallback(() => SetAlpha(previousCut, 0f));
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

        private void PlaySfx(AudioClip clip)
        {
            if (sfxSource != null && clip != null)
                sfxSource.PlayOneShot(clip);
        }

        private void OnDestroy()
        {
            sequence?.Kill();
        }
    }
}