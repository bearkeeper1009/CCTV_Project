using System;
using System.Collections.Generic;
using System.Threading;
using ColbyO.VNTG.CRT;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;
using WorkFolder.PJH._00.Scripts.Camera;
using WorkFolder.PJH._00.Scripts.Gimmick;
using WorkFolder.PJH._00.Scripts.Monster;

namespace WorkFolder.PJH._00.Scripts.Manager
{
    public class CameraManager : MonoBehaviour
    {
        [Header("컴포넌트")]
        [SerializeField] private CameraMove _cameraMove;
        [SerializeField] private CameraEffect _cameraEffect;
        [SerializeField] private LightGimmick lightGimmick;
        
        
        [Header("CRT 세팅")]
        [SerializeField] private Volume crtVolume;
        
        private CRTSettings crtSettings;
        private Color originalColor;
        
        [Header("야간 모드 세팅")]
        [SerializeField] private Color nightVisionColor;
        [SerializeField] private Sprite nightVisionOnSprite;
        [SerializeField] private Sprite nightVisionOffSprite;
        [SerializeField] private Image nightIcon;
        [SerializeField] private float nightUseDuration;
        [SerializeField] private int nightUseAmount;
        
        [Header("슬픈 조니 세팅")]
        [SerializeField] private SadJonypattern sadJony;
        
        public bool IsNightVisionON {get; private set;}
        private CancellationTokenSource nightCts;
        
        [Header("빛 기믹")]
        [SerializeField] private Color lightVisionColor;
        [SerializeField, Range(0.1f, 8f)] private float lightVisionGain = 3f;
        
        

        private void Awake()
        {
            _cameraMove.OnSwichCamera += _cameraEffect.NoiseEffect;
            _cameraMove.OnSwichCamera += RefeshVisionEffect;
            lightGimmick.OnLightChanged += RefeshVisionEffect;
            if (crtVolume == null ||
                !crtVolume.profile.TryGet(out crtSettings))
            {
                return;
            }
            originalColor = crtSettings.ShadowTint.value;
        }



        public void NightVisionOnOff()
        {
            if (!GameManager.Instance.IsGamePlaying)
                return;
            
            if (IsNightVisionON)
            {
                TurnOffNightVision();
                return;
            }

            if (crtSettings == null ||
                !GameManager.Instance.ElectricalManager.CanUseElectrical())
                return;

            IsNightVisionON = true;
            nightIcon.sprite = nightVisionOnSprite;
            RefeshVisionEffect();

            nightCts = new CancellationTokenSource();
            NightVisionUseEle(nightCts.Token).Forget();
        }

        

        private void RefeshVisionEffect() //AI 사용했음
        {
            if(crtSettings == null) return;

            bool isCurrentCameraLit = lightGimmick != null 
                && lightGimmick.IsLightOn(_cameraMove.CurrentCameraIndex);
            Color tint = isCurrentCameraLit ? lightVisionColor : nightVisionColor;
            
            crtSettings.NightVisionTint.Override(tint);
            crtSettings.NightVisionGain.Override(isCurrentCameraLit ? lightVisionGain : 2f);
            crtSettings.EnableNightVision.Override(isCurrentCameraLit || IsNightVisionON);
        }

        private void TurnOffNightVision()
        {
            IsNightVisionON = false;
            nightIcon.sprite = nightVisionOffSprite;
                
            RefeshVisionEffect();
            CancelNightVisionTask();
        }
        
        public bool IsCameraLit(int cameraIndex)
        {
            return lightGimmick != null && lightGimmick.IsLightOn(cameraIndex);
        }


        private async UniTask NightVisionUseEle(CancellationToken token)
        {
            if (!GameManager.Instance.IsGamePlaying) return;
            
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token,
                this.GetCancellationTokenOnDestroy());
            var linkedToken = linkedCts.Token;
            
            var electrical = GameManager.Instance.ElectricalManager;

            while (!linkedToken.IsCancellationRequested)
            {
                await UniTask.Delay(
                    TimeSpan.FromSeconds(nightUseDuration),
                    cancellationToken: linkedToken);

                if (!GameManager.Instance.IsGamePlaying)
                    continue;
                
                // 기다리는 동안 다른 기능이 전력을 다 썼을 수 있음
                if (electrical.CanUseElectrical())
                    electrical.UseElectrical(nightUseAmount);

                // 이번 차감으로 0이 된 경우도 여기서 바로 처리
                if (!electrical.CanUseElectrical())
                {
                    TurnOffNightVision();
                    return;
                }
            }

           
        }


        private void CancelNightVisionTask()
        {
            if (nightCts != null)
            {
                nightCts.Cancel();
                nightCts.Dispose();
                nightCts = null;
            }
        }


        private void OnDestroy()
        {
            _cameraMove.OnSwichCamera -= _cameraEffect.NoiseEffect;
            _cameraMove.OnSwichCamera -= RefeshVisionEffect;
            lightGimmick.OnLightChanged -= RefeshVisionEffect;
            CancelNightVisionTask();
            
        }

        public void CutSceneNoise()
        {
            _cameraEffect.CutSceneEffect();
        }


      
        
        
    }
}