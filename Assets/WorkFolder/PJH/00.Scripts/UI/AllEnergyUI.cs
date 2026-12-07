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
        private Tween fillTween;

        [Header("Next day Sequence")]
        [SerializeField] private float waitTime = 0.25f;

        private void Start()
        {
            AllEnageCode.Instance.AllEnageChanged += HandleEnageChanged;
            AllEnageCode.Instance.FullMaxEnergy += HandleQuotaCompleted;
        }

        private void OnDestroy()
        {
            fillTween?.Kill();
            AllEnageCode.Instance.AllEnageChanged -= HandleEnageChanged;
            AllEnageCode.Instance.FullMaxEnergy -= HandleQuotaCompleted;
        }

        [ContextMenu("Test")]
        public void Test()
        {
            AllEnageCode.Instance.GetAllEnage(20);
        }
        
        private void HandleEnageChanged(int energy)
        {
            fillTween?.Kill();
            float target = Mathf.Clamp01(energy / (float)AllEnageCode.Instance.TodayEnergy);
            fillTween = energyUI.DOFillAmount(target, duration).SetEase(ease);
        }

        private void HandleQuotaCompleted()
        {
            fillTween?.Kill();
            fillTween = DOTween.Sequence()
                .Append(energyUI.DOFillAmount(1f, duration).SetEase(ease))
                .AppendInterval(waitTime)
                .Append(energyUI.DOFillAmount(0f, duration).SetEase(ease));
        }
    }
}
