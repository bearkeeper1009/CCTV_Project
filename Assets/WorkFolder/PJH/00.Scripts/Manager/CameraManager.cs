using System;
using System.Threading;
using ColbyO.VNTG.CRT;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using WorkFolder.PJH._00.Scripts.Camera;

namespace WorkFolder.PJH._00.Scripts.Manager
{
    public class CameraManager : MonoBehaviour
    {
        [Header("카메라 컴포넌트")]
        [SerializeField] private CameraMove _cameraMove;
        [SerializeField] private CameraEffect _cameraEffect;
        
        
        [Header("CRT 세팅")]
        [SerializeField] private Volume crtVolume;
        
        private CRTSettings crtSettings;
        private Color originalColor;
        
        [Header("야간 모드 세팅")]
        [SerializeField] private Color nightVisionColor;
        [SerializeField] private Sprite nightVisionOnSprite;
        [SerializeField] private Sprite nightVisionOffSprite;
        [SerializeField] private Image nightIcon;
        [SerializeField] private Color lightVisionColor;
        [SerializeField] private float useDuration;
        [SerializeField] private int useAmount;
        
        [Header("슬픈 조니 세팅")]
        [SerializeField] private SadJonypattern sadJony;
        private SpriteRenderer jonySprite;
        
        public bool IsNightVisionON{get; private set;}
        private CancellationTokenSource _cts;

        private void Awake()
        {
            _cameraMove.OnSwichCamera += _cameraEffect.NoiseEffect;

            if (crtVolume == null ||
                !crtVolume.profile.TryGet(out crtSettings))
            {
                return;
            }
            jonySprite = sadJony.GetComponent<SpriteRenderer>();
            originalColor = crtSettings.ShadowTint.value;
        }
        
        
        public void NightVisionOnOff()
        {
            if (crtSettings == null) return;

            IsNightVisionON = !IsNightVisionON;
            jonySprite.enabled = !sadJony.IsPatternAndHide || IsNightVisionON;

            if (IsNightVisionON)
            {
                nightIcon.sprite = nightVisionOnSprite;
                CancelNightVisionTask();
                _cts = new  CancellationTokenSource();
                NightVisionUseEle(_cts.Token).Forget();

            }
            else
            {
                nightIcon.sprite = nightVisionOffSprite;
                CancelNightVisionTask();

            }

            crtSettings.NightVisionTint.Override(nightVisionColor);
            crtSettings.NightVisionGain.Override(2f);
            crtSettings.EnableNightVision.Override(IsNightVisionON);
        }


        
        private async UniTask NightVisionUseEle(CancellationToken token)
        {
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token,
                this.GetCancellationTokenOnDestroy());
            
            var linkedToken = linkedCts.Token;

            while (!linkedToken.IsCancellationRequested)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(useDuration), cancellationToken:linkedToken);
                GameManager.Instance.ElectricalManager.UseElectrical(useAmount);
                Debug.Log("되는중");
            }

            
        }

        private void CancelNightVisionTask()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
        }


        private void OnDestroy()
        {
            _cameraMove.OnSwichCamera -= _cameraEffect.NoiseEffect;
            CancelNightVisionTask();
        }

        public void CutSceneNoise()
        {
            _cameraEffect.CutSceneEffect();
        }


      
        
        
    }
}