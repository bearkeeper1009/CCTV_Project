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
        private SpriteRenderer jonySprite;
        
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
            jonySprite = sadJony.GetComponentInChildren<SpriteRenderer>();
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
                nightCts = new  CancellationTokenSource();
                NightVisionUseEle(nightCts.Token).Forget();

            }
            else
            {
                nightIcon.sprite = nightVisionOffSprite;
                CancelNightVisionTask();

            }

            RefeshVisionEffect();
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


        private async UniTask NightVisionUseEle(CancellationToken token)
        {
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token,
                this.GetCancellationTokenOnDestroy());
            
            var linkedToken = linkedCts.Token;

            while (!linkedToken.IsCancellationRequested)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(nightUseDuration), cancellationToken:linkedToken);
                GameManager.Instance.ElectricalManager.UseElectrical(nightUseAmount);
                Debug.Log("야간투시 되는중");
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