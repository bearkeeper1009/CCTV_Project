using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts
{
    public class AllEnergyUI : MonoBehaviour
    {
        [SerializeField] private Image energyUI;
        [SerializeField] private float duration = 1f;
        [SerializeField] private Ease ease = Ease.OutCubic;
        private Tween _fillAmountTween;

        private void Start()
        {
            AllEnageCode.Instance.AllEnageChanged += HandleEnageChanged;
        }

        private void OnDestroy()
        {
            AllEnageCode.Instance.AllEnageChanged -= HandleEnageChanged;
        }

        [ContextMenu("Test")]
        public void Test()
        {
            AllEnageCode.Instance.GetAllEnage(20);
        }
        
        private void HandleEnageChanged(int enage)
        {
            FillAsync(enage).Forget();
        }

        private async UniTask FillAsync(int enage)
        {
            _fillAmountTween?.Kill();
            
            float targetFill = Mathf.Clamp01(enage / 100f);
            
            _fillAmountTween = energyUI.DOFillAmount(targetFill, duration).SetEase(ease);
            await _fillAmountTween.ToUniTask(TweenCancelBehaviour.Kill, this.GetCancellationTokenOnDestroy());
        }
    }
}
