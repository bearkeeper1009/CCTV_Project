using System;
using UnityEngine;
using DG.Tweening;

namespace WorkFolder.PJH._00.Scripts
{
    public class OnOffMapPanel : MonoBehaviour
    {
        [SerializeField] private AudioClip slideSound;
        
        private RectTransform mapPanelRT;
        [SerializeField] private RectTransform onoffButton;
        [SerializeField] private float moveX;
        private float originalX;

        [SerializeField] private float duration;
        [SerializeField] private Ease Easing;

        private bool isON;

        private Vector3 rotaion;
        
        private Sequence onOffSequence;

        private void Awake()
        {
            mapPanelRT = GetComponent<RectTransform>();
            originalX = mapPanelRT.anchoredPosition.x;
        }

        private void Start()
        {
        }


        public void OnOffPanel()
        {
            
            onOffSequence?.Kill();
            onOffSequence = DOTween.Sequence();
            isON = !isON;
            GameManager.Instance.SoundManager.PlaySfx(slideSound);

            if (isON)
            {
                onOffSequence.Append(mapPanelRT.DOAnchorPosX(moveX, duration).SetEase(Easing));
                onOffSequence.AppendCallback(() =>
                {
                    onoffButton.eulerAngles = Vector3.zero;
                });
            }
            else
            {
                onOffSequence.Append(mapPanelRT.DOAnchorPosX(originalX, duration).SetEase(Easing));
                onOffSequence.AppendCallback(() =>
                {
                    onoffButton.eulerAngles = new  Vector3(0, 0, 180);
                });
            }
        }

    }
}
