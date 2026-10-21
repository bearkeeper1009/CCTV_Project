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


        [SerializeField] private GameObject[] buttons;
    
        private void Start()
        {
        
            targetMaterial.SetFloat(propertyName, 0f);
        }

        public void NoiseEffect()
        {
            ShowEffect().Forget();
        }
        
        private async UniTask ShowEffect(CancellationToken ct = default)
        {
            targetMaterial.SetFloat(propertyName, intensityAmount);
            DisableUI();
            await UniTask.Delay(TimeSpan.FromSeconds(effectTime), cancellationToken:ct);
            targetMaterial.SetFloat(propertyName, 0f);
            EnableUI();
        }

        private void EnableUI()
        {
            buttons[0].SetActive(true);
            buttons[1].SetActive(true);
        }

        private void DisableUI()
        {
            buttons[0].SetActive(false);
            buttons[1].SetActive(false);
        }
    }
}