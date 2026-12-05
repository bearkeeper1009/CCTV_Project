using System;
using ColbyO.VNTG.CRT;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

namespace WorkFolder.PJH._00.Scripts
{
    public class StartSceneController : MonoBehaviour
    {
        [SerializeField] private DaySaveController saveController;
        [SerializeField] private float fadeDuration;
        [SerializeField] private Volume crtVolume;
        private CRTSettings crtSettings;




        private Sequence _sequence;

        private void Awake()
        {
            _sequence = DOTween.Sequence();
            if (crtVolume != null)
                crtVolume.profile.TryGet(out crtSettings);
        }


        public void NewGameButton()
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            _sequence.Append(DOTween.To(() => crtSettings.ClampWhite.value,
                SetClampWhite,
                0f,
                fadeDuration).SetEase(Ease.InCubic));
            _sequence.AppendInterval(fadeDuration + 2f);
            _sequence.AppendCallback(() => saveController.OnClickNewGame());
        }

        public void ContinueGameButton()
        {
            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            _sequence.Append(DOTween.To(() => crtSettings.ClampWhite.value,
                SetClampWhite,
                0f,
                fadeDuration).SetEase(Ease.InCubic));
            _sequence.AppendInterval(fadeDuration + 2f);
            _sequence.AppendCallback(() => saveController.OnClickContinue());
        }
        
        
        
        public void SetClampWhite(float value)
        {
            if (crtSettings == null)
                return;

            crtSettings.EnableClampColor.Override(true);
            crtSettings.ClampWhite.Override(Mathf.Clamp01(value));
        }


        public void ExitButton()
        {
            Application.Quit();
        }
    }
}
