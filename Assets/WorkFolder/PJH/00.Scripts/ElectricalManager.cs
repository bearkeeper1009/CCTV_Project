using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace WorkFolder.PJH._00.Scripts
{
    public class ElectricalManager : MonoBehaviour
    {
        [Header("배터리 UI")]
        [SerializeField] private GameObject[] batteryUI;
        [SerializeField] private TextMeshProUGUI batteryText;

        public float CurrentEt { get; private set; } = 100;
        private float _currentEtLevel;


        private void Start()
        {
            Reset().Forget();
        }


        private void Update()
        {
            CurrentEt = Mathf.Clamp(CurrentEt, 0, 100);
            batteryText.text = $"{CurrentEt.ToString()}%";

            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                CurrentEt -= 10;
            }
            
            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                CurrentEt += 10;
            }

            var level = CurrentEt / 10;
            level = (int)level;
            Logging.Log(level);

            foreach (var battery in batteryUI)
            {
                ShowBattery(level);
            }
        }

        private void ShowBattery(float level)
        {
            _currentEtLevel = level;
            if (level <= 0) return;

            for (int i = 0; i < Mathf.Min(level, batteryUI.Length); i++)
            {
                batteryUI[i].SetActive(true);
            }
        }

        private void Clear()
        {
            foreach (var battery in batteryUI)
            {
                battery.SetActive(false);
            }
        }

        private async UniTaskVoid Reset(CancellationToken ct = default)
        {
            Clear();
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f), cancellationToken:ct);
            Reset(ct);

        }
    }
}
