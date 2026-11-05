using System;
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

        private void OnEnable()
        {
            AllEnageCode.Instance.AllEnageChanged += HandleEnageChanged;
        }
        private void OnDisable()
        {
            AllEnageCode.Instance.AllEnageChanged -= HandleEnageChanged;
        }

        [ContextMenu("Test")]
        public void Test()
        {
            AllEnageCode.Instance.GetAllEnage(5);
        }
        
        private void HandleEnageChanged(int enage)
        {
            _fillAmountTween?.Kill();
            _fillAmountTween = energyUI.DOFillAmount(Mathf.Clamp01(enage/100f), duration).SetEase(ease);
            
        }

    }
}
