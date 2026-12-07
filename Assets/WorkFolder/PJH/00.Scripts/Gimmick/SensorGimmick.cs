using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using WorkFolder.BK._00_Script;

namespace WorkFolder.PJH._00.Scripts.Gimmick
{
    public class SensorGimmick : MonoBehaviour
    {
        [SerializeField] private Transform sensorCameraPoint;
        [SerializeField] private Image cameraButtonImage;
        [SerializeField] private int useDuration = 1;
        [SerializeField, Min(1)] private int useAmount = 1;

        private Sequence blink;
        private CancellationTokenSource powerCts;

        public int UseAmount => useAmount;
        public int UseDuration => useDuration;
        public bool IsSensorOn => powerCts != null;
        public event Action OnSensorChanged;

        private void OnEnable()
        {
            MonsterMoveV2.OnCameraEntered += BlinkIfDetected;
        }

        private void OnDisable()
        {
            MonsterMoveV2.OnCameraEntered -= BlinkIfDetected;
            TurnOffSensor();
        }

        public void ToggleSensor()
        {
            if (IsSensorOn)
            {
                TurnOffSensor();
                return;
            }

            var game = GameManager.Instance;
            if (game == null || !game.IsGamePlaying ||
                !game.ElectricalManager.CanUseElectrical())
                return;

            powerCts = new CancellationTokenSource();
            DrainPowerAsync(game, powerCts.Token).Forget();
            OnSensorChanged?.Invoke();
        }

        private async UniTask DrainPowerAsync(GameManager game, CancellationToken token)
        {
            var electrical = game.ElectricalManager;

            try
            {
                while (!token.IsCancellationRequested)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(useDuration), cancellationToken: token);

                    if (!electrical.CanUseElectrical())
                    {
                        TurnOffSensor();
                        return;
                    }

                    if (!game.IsGamePlaying)
                        continue;

                    int amount = Mathf.Min(useAmount, electrical.CurrentEt);
                    electrical.UseElectrical(amount);

                    if (!electrical.CanUseElectrical())
                    {
                        TurnOffSensor();
                        return;
                    }
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                // 센서등을 끄면 대기 중이던 작업을 종료합니다.
            }
        }

        public void TurnOffSensor()
        {
            var cts = powerCts;
            if (cts == null)
                return;

            powerCts = null;
            cts.Cancel();
            cts.Dispose();

            StopBlink();
            OnSensorChanged?.Invoke();
        }

        private void BlinkIfDetected(Transform cameraPoint)
        {
            if (!IsSensorOn || cameraPoint != sensorCameraPoint ||
                cameraButtonImage == null)
                return;

            StopBlink();

            blink = DOTween.Sequence()
                .Append(cameraButtonImage.DOColor(Color.green, 0.15f))
                .Append(cameraButtonImage.DOColor(Color.white, 0.15f))
                .SetLoops(3);
        }

        private void StopBlink()
        {
            blink?.Kill();
            blink = null;

            if (cameraButtonImage != null)
                cameraButtonImage.color = Color.white;
        }
    }
}