using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts
{
    public class LightGimmick : MonoBehaviour
    {
        [Header("빛 세팅")]
        [SerializeField] private float lightUseDuration;
        [SerializeField] private int lightUseAmount;
        
        private readonly Dictionary<int, CancellationTokenSource> lightTasks = new(); //AI 사용했음
        public event Action OnLightChanged;
        public bool IsLightOn(int cameraIndex) => lightTasks.ContainsKey(cameraIndex);
        [SerializeField] private TextMeshProUGUI gimmickText;
        
        
        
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
            
            if (IsLightOn(targetCameraIndex))
            {
                gimmickText.text = $"CAM {targetCameraIndex + 1} 조명 ON";
                Debug.Log("ON");
            }
            else
            {
                gimmickText.text = $"CAM {targetCameraIndex + 1} 조명 OFF";
                Debug.Log("OFF");
            }
            
            OnLightChanged?.Invoke();
        }

        private void OnDestroy()
        {
            foreach (var cts in lightTasks.Values)
            {
                cts.Cancel();
                cts.Dispose();
            }
            lightTasks.Clear();
        }
    }
}