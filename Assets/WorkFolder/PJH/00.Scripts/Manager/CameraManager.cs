using System;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class CameraManager : MonoBehaviour
    {
        [SerializeField] private CameraMove _cameraMove;
        [SerializeField] private CameraEffect _cameraEffect;
        

        private void Awake()
        {
            _cameraMove.OnSwichCamera += _cameraEffect.NoiseEffect;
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