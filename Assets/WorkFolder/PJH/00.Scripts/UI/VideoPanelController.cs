using UnityEngine;
using UnityEngine.Video;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
using WorkFolder.PJH._00.Scripts.Manager;

namespace WorkFolder.PJH._00.Scripts.UI
{
    public class VideoPanelController : MonoBehaviour
    {
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private AudioSource videoAudioSource;
        [SerializeField] private CanvasGroup panelCanvas;


        [SerializeField] private float fadeDuration;
        [SerializeField] private RawImage videoImage;
        
        [Header("근무 시작 연출")]
        [SerializeField] private TextMeshProUGUI shiftStartText;
        [SerializeField] private AudioClip shiftStartSound;
        
        
        
        private Sequence cutSequence;

        private void Awake()
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.loopPointReached += OnVideoEnd;
            
        }


        public void ShowVideo(VideoClip clip)
        {
            if (clip == null) return;
            GameManager.Instance.StopGame();

            cutSequence?.Kill();
            panelCanvas.DOKill();

            if (shiftStartText != null)
                shiftStartText.gameObject.SetActive(false);

            videoImage.enabled = false;
            videoPlayer.Stop();
            videoPlayer.clip = clip;
            if (videoAudioSource != null && clip.audioTrackCount > 0)
                videoPlayer.SetTargetAudioSource(0, videoAudioSource);

            panelCanvas.alpha = 0f;
            panelCanvas.blocksRaycasts = true;
            panelCanvas.interactable = true;

            cutSequence = DOTween.Sequence();

            cutSequence.Append(panelCanvas.DOFade(1f, fadeDuration));
            cutSequence.AppendCallback(() =>
            {
                GameManager.Instance.CameraManager.CutSceneNoise();

            });

            cutSequence.AppendInterval(1f);

            cutSequence.AppendCallback(() =>
            {
                videoImage.enabled = true;
                videoPlayer.Play();
            });
        }


        private void OnVideoEnd(VideoPlayer player)
        {
            player.Stop();
            cutSequence?.Kill();
            cutSequence = DOTween.Sequence();

            if (shiftStartText != null)
            {
                videoImage.enabled = false;
                panelCanvas.alpha = 1f;

                shiftStartText.text = $"{TimeManager.CurrentDay}일차 근무 시작";
                var color = shiftStartText.color;
                color.a = 0f;
                shiftStartText.color = color;
                shiftStartText.rectTransform.localScale = Vector3.one * 1.08f;
                shiftStartText.gameObject.SetActive(true);

                cutSequence.AppendInterval(0.15f);
                cutSequence.AppendCallback(() =>
                    GameManager.Instance.SoundManager.PlaySfx(shiftStartSound));
                cutSequence.Append(shiftStartText.DOFade(1f, 0.35f));
                cutSequence.Join(shiftStartText.rectTransform.DOScale(1f, 0.35f).SetEase(Ease.OutCubic));
                cutSequence.AppendInterval(0.9f);
            }

            cutSequence.Append(panelCanvas.DOFade(0f, fadeDuration));
            cutSequence.OnComplete(() =>
            {
                if (shiftStartText != null)
                    shiftStartText.gameObject.SetActive(false);

                videoImage.enabled = false;
                panelCanvas.blocksRaycasts = false;
                panelCanvas.interactable = false;
                GameManager.Instance.DayManager.OnDayVideoFinished();
            });
        }

        private void OnDestroy()
        {
            cutSequence?.Kill();
            if(videoPlayer != null)
                videoPlayer.loopPointReached  -= OnVideoEnd;
        }
    }
}