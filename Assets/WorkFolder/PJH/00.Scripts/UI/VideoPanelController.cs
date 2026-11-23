using System;
using UnityEngine;
using UnityEngine.Video;
using DG.Tweening;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts.UI
{
    public class VideoPanelController : MonoBehaviour
    {
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private CanvasGroup panelCanvas;

        [SerializeField] private VideoClip firstClip;

        [SerializeField] private float fadeDuration;
        [SerializeField] private RawImage videoImage;
        
        private Sequence cutSequence;

        private void Awake()
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.loopPointReached += OnVideoEnd;
            
        }

        private void Start()
        {
            ShowVideo(firstClip);
        }

        public void ShowVideo(VideoClip clip)
        {
            if (clip == null) return;

            cutSequence?.Kill();
            panelCanvas.DOKill();

            videoImage.enabled = false;
            videoPlayer.Stop();
            videoPlayer.clip = clip;

            panelCanvas.alpha = 0f;
            panelCanvas.blocksRaycasts = true;
            panelCanvas.interactable = true;

            cutSequence = DOTween.Sequence();

            cutSequence.Append(panelCanvas.DOFade(1f, fadeDuration));

            cutSequence.AppendCallback(() =>
                GameManager.Instance.CameraManager.CutSceneNoise());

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
            panelCanvas.DOFade(0f, fadeDuration);
            panelCanvas.blocksRaycasts = false;
            panelCanvas.interactable = false;
        }

        private void OnDestroy()
        {
            if(videoPlayer != null)
                videoPlayer.loopPointReached  -= OnVideoEnd;
        }
    }
}