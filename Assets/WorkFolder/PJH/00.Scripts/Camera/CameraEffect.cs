using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraEffect : MonoBehaviour
    {
        [SerializeField] private float effectTime = 0.25f;
        [SerializeField] private float intensityAmount;
        
        [SerializeField] private Material targetMaterial;
        public readonly string propertyName = "_NoiseIntensity";
        [SerializeField] private GameObject[] EnabledObjects;
        
        [Header("Sound Effect")]
        [SerializeField] private AudioClip noiseSound;
        [SerializeField] private float noiseVolume;
        
        [Header("컷씬")]
        [SerializeField] private float noiseDuration;
    
        private void Start()
        {
            targetMaterial.SetFloat(propertyName, 0f);
        }

        public void NoiseEffect()
        {
            GameManager.Instance.SoundManager.PlayCameraNoise();
            ShowEffect().Forget();
        }

        public void CutSceneEffect()
        {
            GameManager.Instance.SoundManager.PlayCameraNoise();
            CutSceneNoise().Forget();
        }
        
        private async UniTask ShowEffect(CancellationToken ct = default)
        {
            targetMaterial.SetFloat(propertyName, intensityAmount);
            DisableUI();
            await UniTask.Delay(TimeSpan.FromSeconds(effectTime), cancellationToken:ct);
            targetMaterial.SetFloat(propertyName, 0f);
            EnableUI();
        }
        
        private async UniTask CutSceneNoise(CancellationToken ct = default)
        {
            targetMaterial.SetFloat(propertyName, intensityAmount);
            DisableUI();
            await UniTask.Delay(TimeSpan.FromSeconds(noiseDuration), cancellationToken:ct);
            targetMaterial.SetFloat(propertyName, 0f);
            EnableUI();
        }

        private void EnableUI()
        {
            foreach (var obj in EnabledObjects)
            {
                obj.SetActive(true);
            }
        }

        private void DisableUI()
        {
            foreach (var obj in EnabledObjects)
            {
                obj.SetActive(false);
            }
        }
    }
}