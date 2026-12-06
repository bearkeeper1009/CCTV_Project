using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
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

        [Header("총성 이후 마지막 컷")]
        [SerializeField, Min(0f)] private float blackoutHoldTime = 0.8f;
        [SerializeField, Min(0f)] private float blackoutFadeDuration = 1f;
        [SerializeField, Min(0f)] private float revealZoomDuration = 4f;
        [SerializeField, Min(0f)] private float finalCutHoldTime = 1.5f;
        [SerializeField, Min(1f)] private float revealStartZoom = 3f;
        [Tooltip("마지막 이미지의 왼쪽 아래 (0, 0)부터 오른쪽 위 (1, 1)까지의 확대 중심입니다.")]
        [SerializeField] private Vector2 revealFocus = new Vector2(0.505f, 0.34f);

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

            sequence.AppendInterval(blackoutHoldTime);
            AppendFinalReveal();
            sequence.AppendInterval(finalCutHoldTime);
            sequence.Append(FadeCut(blackoutImage, 1f, blackoutFadeDuration));
            sequence.OnComplete(ReturnToStartScene);
        }

        private void ReturnToStartScene()
        {
            StartSceneController.MarkEndingViewed();
            SceneManager.LoadScene("StartScene");
        }

        private void AppendFinalReveal()
        {
            Image finalCut = cuts[3];
            RectTransform frame = finalCut.rectTransform;
            Vector3 finalScale = frame.localScale;
            Vector2 finalPosition = frame.anchoredPosition;

            Vector3 startScale = finalScale * revealStartZoom;
            Vector2 imageSize = Vector2.Scale(frame.rect.size, (Vector2)finalScale);
            Vector2 focusOffset = Vector2.Scale(imageSize, revealFocus - frame.pivot);
            Vector2 extraSize = imageSize * (revealStartZoom - 1f);
            Vector2 minOffset = -Vector2.Scale(extraSize, Vector2.one - frame.pivot);
            Vector2 maxOffset = Vector2.Scale(extraSize, frame.pivot);
            Vector2 startOffset = Vector2.Max(minOffset, Vector2.Min(maxOffset, -focusOffset * revealStartZoom));
            Vector2 startPosition = finalPosition + startOffset;

            sequence.AppendCallback(() =>
            {
                frame.localScale = startScale;
                frame.anchoredPosition = startPosition;
                SetAlpha(finalCut, 1f);
                SetAlpha(cuts[2], 0f);
            });

            sequence.Append(FadeCut(blackoutImage, 0f, blackoutFadeDuration));
            sequence.Join(DOTween.To(() => 0f, progress =>
            {
                frame.localScale = Vector3.LerpUnclamped(startScale, finalScale, progress);
                frame.anchoredPosition = Vector2.LerpUnclamped(startPosition, finalPosition, progress);
            }, 1f, revealZoomDuration).SetEase(Ease.Linear));
        }

        private void AppendCutTransition(Image previousCut, Image nextCut, AudioClip clip)
        {
            sequence.AppendCallback(() => PlaySfx(clip));
            sequence.Append(FadeCut(nextCut, 1f, fadeTime));
            sequence.AppendCallback(() => SetAlpha(previousCut, 0f));
        }

        private Tween FadeCut(Image image, float targetAlpha, float duration)
        {
            return DOTween.To(
                () => image.color.a,
                alpha => SetAlpha(image, alpha),
                targetAlpha,
                duration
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
