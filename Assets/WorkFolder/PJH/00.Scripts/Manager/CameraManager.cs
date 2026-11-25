using System;
using ColbyO.VNTG.CRT;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraManager : MonoBehaviour
    {
        [SerializeField] private CameraMove _cameraMove;
        [SerializeField] private CameraEffect _cameraEffect;
        
        
        [Header("CRT 세팅")]
        [SerializeField] private Volume crtVolume;
        
        private CRTSettings crtSettings;
        private Color originalColor;
        
        [Header("야간 모드 세팅")]
        [SerializeField] private Color nightVisionColor;
        private bool isNightVisionON;
        [SerializeField] private Sprite nightVisionOnSprite;
        [SerializeField] private Sprite nightVisionOffSprite;
        [SerializeField] private Image nightIcon;
        
        [SerializeField] private Color lightVisionColor;

        private void Awake()
        {
            _cameraMove.OnSwichCamera += _cameraEffect.NoiseEffect;

            if (crtVolume == null ||
                !crtVolume.profile.TryGet(out crtSettings))
            {
                return;
            }

            originalColor = crtSettings.ShadowTint.value;
        }
        
        public void NightVisionOnOff()
        {
            if (crtSettings == null) return;

            isNightVisionON = !isNightVisionON;

            if (isNightVisionON)
            {
                nightIcon.sprite = nightVisionOnSprite;
            }
            else
            {
                nightIcon.sprite = nightVisionOffSprite;
            }

            crtSettings.NightVisionTint.Override(nightVisionColor);
            crtSettings.NightVisionGain.Override(2f);
            crtSettings.EnableNightVision.Override(isNightVisionON);
        }



        private void OnDestroy()
        {
            _cameraMove.OnSwichCamera -= _cameraEffect.NoiseEffect;
        }

        public void CutSceneNoise()
        {
            _cameraEffect.CutSceneEffect();
        }
        
        
    }
}