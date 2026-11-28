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
        [SerializeField] private float nightUseDuration;
        [SerializeField] private int nightUseAmount;
        
        [Header("슬픈 조니 세팅")]
        [SerializeField] private SadJonypattern sadJony;
        private SpriteRenderer jonySprite;
        
        public bool IsNightVisionON {get; private set;}
        private CancellationTokenSource nightCts;
        
        [Header("빛 세팅")]
        [SerializeField] private Color lightVisionColor;

        private readonly Dictionary<int, CancellationTokenSource> lightTasks = new(); //AI 사용했음
        public bool IsLightVisionON => lightTasks.ContainsKey(_cameraMove.CurrentCameraIndex);
        [SerializeField] private float lightUseDuration;
        [SerializeField] private int lightUseAmount;
        [SerializeField, Range(0.1f, 8f)] private float lightVisionGain = 3f;
        
        
        
        

        private void Awake()
        {
            _cameraMove.OnSwichCamera += _cameraEffect.NoiseEffect;
            _cameraMove.OnSwichCamera += RefeshVisionEffect;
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

        public void TurnOnOffLight(int targetCameraIndex) //AI 사용했음
        {
            if (lightTasks.TryGetValue(targetCameraIndex, out var lightCts))
            {
                lightTasks.Remove(targetCameraIndex);
                lightCts.Cancel();
                lightCts.Dispose();
            }
            else
            {
                lightCts = new  CancellationTokenSource();
                lightTasks.Add(targetCameraIndex, lightCts);
                LightVisionUseEle(lightCts.Token).Forget();
            }
            
            RefeshVisionEffect();
        }

        private void RefeshVisionEffect() //AI 사용했음
        {
            if(crtSettings == null) return;

            bool isCurrentCameraLit = IsLightVisionON;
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

        private async UniTask LightVisionUseEle(CancellationToken token)
        {
            using var  linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, 
                this.GetCancellationTokenOnDestroy());
            
            var linkedToken = linkedCts.Token;

            while (!linkedToken.IsCancellationRequested)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(lightUseDuration), cancellationToken:linkedToken);
                GameManager.Instance.ElectricalManager.UseElectrical(lightUseAmount);
                Debug.Log("빛 되는중");
                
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
            CancelNightVisionTask();

            foreach (var cts in lightTasks.Values)
            {
                cts.Cancel();
                cts.Dispose();
            }
            lightTasks.Clear();
        }

        public void CutSceneNoise()
        {
            _cameraEffect.CutSceneEffect();
        }


      
        
        
    }
}