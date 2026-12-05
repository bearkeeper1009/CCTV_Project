using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace WorkFolder.PJH._00.Scripts.Gimmick
{
    public class LightGimmick : MonoBehaviour
    {
        [Header("빛 세팅")]
        [SerializeField] private float lightUseDuration;
        [SerializeField] private int lightUseAmount;
        
        public int LightUseAmount => lightUseAmount;
        
        private readonly Dictionary<int, CancellationTokenSource> lightTasks = new(); //AI 사용했음
        public event Action OnLightChanged;
        public bool IsLightOn(int cameraIndex) => lightTasks.ContainsKey(cameraIndex);
        
        
        
        private async UniTask LightVisionUseEle(int targetCameraIndex, CancellationToken token)
        {
            using var  linkedCts = CancellationTokenSource.CreateLinkedTokenSource(token, 
                this.GetCancellationTokenOnDestroy());
            
            var linkedToken = linkedCts.Token;
            var electrical = GameManager.Instance.ElectricalManager;

            try
            {
                while (!linkedToken.IsCancellationRequested)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(lightUseDuration), cancellationToken:linkedToken);
                    
                    if (!GameManager.Instance.IsGamePlaying)
                        continue;
                    
                    if(electrical.CanUseElectrical())
                        electrical.UseElectrical(lightUseAmount);

                    if (!electrical.CanUseElectrical())
                    {
                        TurnOffLight(targetCameraIndex);
                        return;
                    }
                    
                
                }
            }
            catch (OperationCanceledException) when  (linkedToken.IsCancellationRequested)
            {
            }
            
        }
        
        public void TurnOffAllLights()
        {
            var cameraIndices = new List<int>(lightTasks.Keys);

            foreach (int cameraIndex in cameraIndices)
            {
                TurnOffLight(cameraIndex);
            }
        }
        
        
        public void TurnOnOffLight(int targetCameraIndex) //AI 사용했음
        {
            if (!GameManager.Instance.IsGamePlaying)
                return;
            
            if (IsLightOn(targetCameraIndex))
            {
                TurnOffLight(targetCameraIndex);
                return;
            }

            if (!GameManager.Instance.ElectricalManager.CanUseElectrical())
                return;
            
            var cts = new  CancellationTokenSource();
            lightTasks.Add(targetCameraIndex, cts);
            
            LightVisionUseEle(targetCameraIndex, cts.Token).Forget();
            OnLightChanged?.Invoke();
        }

        private void TurnOffLight(int targetCameraIndex)
        {
            if (!lightTasks.TryGetValue(targetCameraIndex, out var cts))
                return;
            
            lightTasks.Remove(targetCameraIndex);
            cts.Cancel();
            cts.Dispose();
            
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