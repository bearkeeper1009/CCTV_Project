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
        
        private async UniTaskVoid ShowEffect()
        {
            targetMaterial.SetFloat(propertyName, intensityAmount);
            buttons[0].SetActive(false);
            buttons[1].SetActive(false);
            await UniTask.Delay(TimeSpan.FromSeconds(effectTime),cancellationToken:destroyCancellationToken);
            targetMaterial.SetFloat(propertyName, 0f);
            buttons[0].SetActive(true);
            buttons[1].SetActive(true);
        }
        
    }
}